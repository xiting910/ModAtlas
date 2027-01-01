using ModAtlas.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace ModAtlas.Core.Models;

/// <summary>
/// 表示一个游戏实例
/// </summary>
public sealed class GameInstance
{
    /// <summary>
    /// 获取游戏实例的路径
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// 获取游戏实例的名称
    /// </summary>
    public string Name { get; internal set; }

    /// <summary>
    /// 获取游戏实例的版本
    /// </summary>
    public string GameVersion { get; }

    /// <summary>
    /// 获取游戏实例的 Mod 加载器版本
    /// </summary>
    public string ModLoaderVersion { get; }

    /// <summary>
    /// 获取游戏实例的 Mod 加载器类型
    /// </summary>
    public ModLoaderType ModLoaderType { get; }

    /// <summary>
    /// 获取游戏实例的 Mod 列表
    /// </summary>
    public IReadOnlyList<ModEntry> Mods { get; }

    /// <summary>
    /// 初始化一个新的 <see cref="GameInstance"/> 实例
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    /// <param name="name">游戏实例的名称</param>
    /// <param name="gameVersion">游戏实例的版本</param>
    /// <param name="modLoaderVersion">游戏实例的 Mod 加载器版本</param>
    /// <param name="modLoaderType">游戏实例的 Mod 加载器类型</param>
    /// <param name="mods">游戏实例的 Mod 列表</param>
    /// <exception cref="ArgumentNullException">当 <paramref name="path"/>、<paramref name="name"/>、
    /// <paramref name="gameVersion"/>、<paramref name="modLoaderVersion"/> 或 <paramref name="mods"/> 为
    /// <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="path"/>、<paramref name="name"/>、
    /// <paramref name="gameVersion"/> 或 <paramref name="modLoaderVersion"/> 为空字符串时抛出</exception>
    public GameInstance(
        string path,
        string name,
        string gameVersion,
        string modLoaderVersion,
        ModLoaderType modLoaderType,
        IReadOnlyList<ModEntry> mods)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentException.ThrowIfNullOrWhiteSpace(gameVersion, nameof(gameVersion));
        ArgumentException.ThrowIfNullOrWhiteSpace(modLoaderVersion, nameof(modLoaderVersion));
        ArgumentNullException.ThrowIfNull(mods, nameof(mods));

        Path = path;
        Name = name;
        GameVersion = gameVersion;
        ModLoaderVersion = modLoaderVersion;
        ModLoaderType = modLoaderType;
        Mods = mods;
    }

    /// <summary>
    /// 查找指定的 Mod 在游戏实例中是否存在
    /// </summary>
    /// <param name="modId">要查找的 Mod 的唯一标识符</param>
    /// <param name="modEntry">如果查找成功, 则返回该 Mod 条目, 否则返回 <see langword="null"/></param>
    /// <returns><see langword="true"/> 表示该 Mod 存在, <see langword="false"/> 表示该 Mod 不存在</returns>
    public bool SearchMod(ModId modId, [NotNullWhen(true)] out ModEntry? modEntry)
    {
        foreach (var mod in Mods)
        {
            if (mod.Id == modId)
            {
                modEntry = mod;
                return true;
            }
        }

        modEntry = null;
        return false;
    }
}
