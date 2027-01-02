using Microsoft.Extensions.Logging;
using ModAtlas.Core.Interfaces;
using ModAtlas.Core.Models;
using ModAtlas.Core.Models.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ModAtlas.Infrastructure.Services;

/// <summary>
/// 游戏实例管理器的实现类
/// </summary>
internal sealed partial class GameInstanceManager : IGameInstanceManager
{
    /// <summary>
    /// 用于存储游戏实例列表的 JSON 文件路径
    /// </summary>
    private static readonly string GameInstancesFilePath = Path.Combine(
        FileSystem.Datas.FullName, $"{nameof(GameInstances)}{FileSystem.JsonFileSuffix}"
    );

    /// <summary>
    /// 用于忽略的目录名称集合, 这些目录不会被扫描为游戏实例
    /// </summary>
    private static readonly HashSet<string> IgnoredDirectories = [ with(FileSystem.Comparer),
        ".git", ".config", "node_modules", "assets", "libraries", "logs", "Code"
    ];

    /// <summary>
    /// 用于记录日志的 <see cref="ILogger{GameInstanceManager}"/> 实例
    /// </summary>
    private readonly ILogger<GameInstanceManager> _logger;

    /// <summary>
    /// 用于检测游戏信息的 <see cref="IGameInstanceDetector"/> 实例
    /// </summary>
    private readonly IGameInstanceDetector _gameInstanceDetector;

    /// <summary>
    /// 用于存储不同类型的 Mod 加载器的字典, 键为 Mod 加载器类型, 值为对应的 Mod 加载器实例
    /// </summary>
    private readonly Dictionary<ModLoaderType, IModLoader> _modLoaders;

    /// <summary>
    /// 游戏实例字典, 键为游戏实例的路径, 值为对应的 <see cref="GameInstance"/> 实例
    /// </summary>
    private readonly ConcurrentDictionary<string, GameInstance> _gameInstances;

    /// <inheritdoc/>
    public ICollection<GameInstance> GameInstances => _gameInstances.Values;

    /// <summary>
    /// 用于处理 Mod 规则的 <see cref="IModRules"/> 实例
    /// </summary>
    public IModRules ModRules { get; }

    /// <summary>
    /// 初始化 <see cref="GameInstanceManager"/> 类的新实例
    /// </summary>
    /// <param name="logger">用于记录日志的 <see cref="ILogger{GameInstanceManager}"/> 实例</param>
    /// <param name="gameInstanceDetector">用于检测游戏信息的 <see cref="IGameInstanceDetector"/> 实例</param>
    /// <param name="modLoaders">用于存储不同类型的 Mod 加载器的集合</param>
    /// <param name="modRules">用于处理 Mod 规则的 <see cref="IModRules"/> 实例</param>
    public GameInstanceManager(
        ILogger<GameInstanceManager> logger,
        IGameInstanceDetector gameInstanceDetector,
        IEnumerable<IModLoader> modLoaders,
        IModRules modRules)
    {
        _logger = logger;
        _gameInstanceDetector = gameInstanceDetector;
        _modLoaders = [];
        foreach (var modLoader in modLoaders)
        {
            _modLoaders[modLoader.Type] = modLoader;
        }
        _gameInstances = [with(FileSystem.Comparer)];
        ModRules = modRules;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<StoredGameInstance>> LoadGameInstancesAsync(Action<Exception>? onError = null, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(GameInstancesFilePath))
        {
            return [];
        }

        List<StoredGameInstance> failedInstances = [];
        try
        {
            await using var reader = GameInstancesFilePath.OpenRead();
            var storedInstances = JsonSerializer.DeserializeAsyncEnumerable<StoredGameInstance>(
                reader, FileSystem.JsonSerializerOptions, cancellationToken
            );

            await foreach (var s in storedInstances.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (s is not null)
                {
                    var gameVersion = _gameInstanceDetector.DetectGameVersion(s.Path);
                    if (gameVersion is not null)
                    {
                        var modLoaderType = _gameInstanceDetector.DetectModLoaderType(s.Path);
                        if (modLoaderType.HasValue)
                        {
                            var isLoaded = await LoadGameInstanceAsync(
                                s.Path, s.Name, gameVersion, modLoaderType.Value, onError, cancellationToken
                            ).ConfigureAwait(false);

                            if (isLoaded)
                            {
                                continue;
                            }
                        }
                    }

                    failedInstances.Add(s);
                }
            }

            LogLoadGameInstancesFileCompleted(failedInstances.Count);
            return failedInstances;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            onError?.Invoke(ex);
            LogLoadGameInstancesFileFailed(ex);
            return failedInstances;
        }
    }

    /// <inheritdoc/>
    public async Task<GameInstanceScanResult> ScanGameInstancesAsync(string path, Action<Exception>? onError = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));

        var directoryInfo = new DirectoryInfo(path);
        if (!directoryInfo.Exists)
        {
            throw new DirectoryNotFoundException($"The directory '{path}' does not exist.");
        }

        var scanResult = await ScanGameInstancesAsync(directoryInfo, onError, cancellationToken).ConfigureAwait(false);
        LogScanGameInstancesCompleted(path, scanResult.LoadedCount, scanResult.UnsupportedInstances.Count);
        if (scanResult.LoadedCount > 0)
        {
            SaveGameInstancesToFile();
        }
        return scanResult;
    }

    /// <inheritdoc/>
    public bool SearchMod(ModId modId, string gameInstancePath, [NotNullWhen(true)] out ModEntry? modEntry)
    {
        ArgumentNullException.ThrowIfNull(gameInstancePath, nameof(gameInstancePath));
        Debug.Assert(!ModRules.IgnoredMods.Contains(modId), $"The mod '{modId}' is ignored by the mod rules.");

        if (!_gameInstances.TryGetValue(gameInstancePath, out var gameInstance))
        {
            throw new InvalidOperationException($"The game instance '{gameInstancePath}' does not exist.");
        }

        if (gameInstance.Mods.TryGetValue(modId, out var foundModEntry))
        {
            modEntry = foundModEntry;
            return true;
        }

        var substituteMods = ModRules.SubstitutionGroups
            .Where(group => group.Contains(modId))
            .SelectMany(group => group)
            .Where(substituteModId => substituteModId != modId);

        foreach (var substituteModId in substituteMods)
        {
            if (gameInstance.Mods.TryGetValue(substituteModId, out var substituteModEntry))
            {
                modEntry = substituteModEntry;
                return true;
            }
        }

        modEntry = null;
        return false;
    }

    /// <inheritdoc/>
    public void SetGameInstanceName(string gameInstancePath, string name)
    {
        ArgumentNullException.ThrowIfNull(gameInstancePath, nameof(gameInstancePath));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        _ = _gameInstances.AddOrUpdate(
            gameInstancePath,
            path => throw new InvalidOperationException($"The game instance '{path}' does not exist."),
            (_, existingGameInstance) => existingGameInstance with { Name = name }
        );
        SaveGameInstancesToFile();
    }

    /// <inheritdoc/>
    public void RemoveGameInstance(string gameInstancePath)
    {
        ArgumentNullException.ThrowIfNull(gameInstancePath, nameof(gameInstancePath));
        if (_gameInstances.TryRemove(gameInstancePath, out var removedInstance))
        {
            SaveGameInstancesToFile();
            LogRemoveGameInstanceSucceeded(gameInstancePath, removedInstance.Name);
        }
    }

    /// <inheritdoc/>
    public void ClearGameInstances()
    {
        _gameInstances.Clear();
        SaveGameInstancesToFile();
        LogClearGameInstances();
    }

    /// <summary>
    /// 扫描指定目录下的所有子目录, 检测并加载其中的游戏实例
    /// </summary>
    /// <param name="directory">要扫描的目录信息</param>
    /// <param name="onError">加载过程中发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns>扫描结果</returns>
    private async Task<GameInstanceScanResult> ScanGameInstancesAsync(
        DirectoryInfo directory,
        Action<Exception>? onError = null,
        CancellationToken cancellationToken = default)
    {
        var loadedCount = 0;
        ConcurrentBag<string> unsupportedInstances = [];

        try
        {
            var gameVersion = _gameInstanceDetector.DetectGameVersion(directory.FullName);
            if (gameVersion is not null)
            {
                var modLoaderType = _gameInstanceDetector.DetectModLoaderType(directory.FullName);
                if (modLoaderType is not null)
                {
                    var isLoaded = await LoadGameInstanceAsync(
                        directory.FullName,
                        directory.Name,
                        gameVersion,
                        modLoaderType.Value,
                        onError,
                        cancellationToken
                    ).ConfigureAwait(false);

                    if (isLoaded)
                    {
                        loadedCount++;
                    }
                }
                else
                {
                    unsupportedInstances.Add(directory.FullName);
                }
            }
            else
            {
                await Parallel.ForEachAsync(
                    directory.EnumerateDirectories().Where(s => !IgnoredDirectories.Contains(s.Name)),
                    cancellationToken,
                    async (subDirectory, ct) =>
                    {
                        var result = await ScanGameInstancesAsync(subDirectory, onError, ct).ConfigureAwait(false);
                        _ = Interlocked.Add(ref loadedCount, result.LoadedCount);
                        foreach (var unsupportedInstance in result.UnsupportedInstances)
                        {
                            unsupportedInstances.Add(unsupportedInstance);
                        }
                    }
                );
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            onError?.Invoke(ex);
            LogScanGameInstancesFailed(directory.FullName, ex);
        }

        return new(loadedCount, unsupportedInstances);
    }

    /// <summary>
    /// 加载指定路径下的游戏实例并将其添加到游戏实例列表中
    /// </summary>
    /// <remarks>
    /// 如果指定路径下的游戏实例已经存在于列表中, 则更新除 <see cref="GameInstance.Name"/> 外的其他属性
    /// </remarks>
    /// <param name="path">要加载的游戏实例的路径</param>
    /// <param name="name">游戏实例的名称</param>
    /// <param name="gameVersion">游戏实例的游戏版本</param>
    /// <param name="modLoaderType">游戏实例的 Mod 加载器类型</param>
    /// <param name="onError">加载过程中发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns><see langword="true"/> 表示加载成功, <see langword="false"/> 表示加载失败</returns>
    /// <exception cref="OperationCanceledException">当操作被取消时抛出</exception>
    private async Task<bool> LoadGameInstanceAsync(
        string path,
        string name,
        string gameVersion,
        ModLoaderType modLoaderType,
        Action<Exception>? onError = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!_modLoaders.TryGetValue(modLoaderType, out var modLoader))
            {
                throw new InvalidOperationException($"The loader for type '{modLoaderType}' is not found.");
            }

            var modLoaderVersion = modLoader.DetectModLoaderVersion(path) ??
                throw new InvalidOperationException($"Failed to detect mod loader version for '{path}'.");

            var mods = await modLoader.LoadModsAsync(path, onError, cancellationToken).ConfigureAwait(false);
            _ = _gameInstances.AddOrUpdate(
                path,
                gamePath => new(gamePath, name, gameVersion, modLoaderVersion, modLoaderType, mods),
                (_, existingGameInstance) => existingGameInstance with
                {
                    GameVersion = gameVersion,
                    ModLoaderVersion = modLoaderVersion,
                    ModLoaderType = modLoaderType,
                    Mods = mods
                }
            );

            LogLoadGameInstanceSucceeded(path);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            onError?.Invoke(ex);
            LogLoadGameInstanceFailed(path, ex);
            return false;
        }
    }

    /// <summary>
    /// 将当前游戏实例列表保存到 JSON 文件中
    /// </summary>
    private void SaveGameInstancesToFile()
    {
        var storedGameInstances = _gameInstances.Values.Select(static gameInstance =>
            new StoredGameInstance(gameInstance.Path, gameInstance.Name)
        );
        var content = JsonSerializer.Serialize(storedGameInstances, FileSystem.JsonSerializerOptions);

        try
        {
            if (!FileSystem.Datas.Exists)
            {
                FileSystem.Datas.Create();
            }

            File.WriteAllText(GameInstancesFilePath, content);
            LogSaveGameInstancesFileSucceeded();
        }
        catch (Exception ex)
        {
            LogSaveGameInstancesFileFailed(ex);
        }
    }
}
