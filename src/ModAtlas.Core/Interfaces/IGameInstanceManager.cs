using ModAtlas.Core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 表示游戏实例管理器的接口
/// </summary>
public interface IGameInstanceManager
{
    /// <summary>
    /// 获取已加载的游戏实例集合
    /// </summary>
    ICollection<GameInstance> GameInstances { get; }

    /// <summary>
    /// 异步加载已存储的游戏实例列表
    /// </summary>
    /// <param name="onError">加载过程中发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns>加载失败的游戏实例列表</returns>
    /// <exception cref="OperationCanceledException">当操作被取消时抛出</exception>
    Task<IReadOnlyList<StoredGameInstance>> LoadGameInstancesAsync(Action<Exception>? onError = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步扫描指定路径下的所有游戏实例, 自动加载识别到的游戏实例
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    /// <param name="onError">当扫描游戏实例时发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns>扫描结果</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="path"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="path"/> 为空字符串时抛出</exception>
    /// <exception cref="DirectoryNotFoundException">当指定的路径不存在时抛出</exception>
    /// <exception cref="OperationCanceledException">当操作被取消时抛出</exception>
    Task<GameInstanceScanResult> ScanGameInstancesAsync(
        string path,
        Action<Exception>? onError = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 查找指定的 Mod 在指定的游戏实例中是否存在或存在同类替代
    /// </summary>
    /// <param name="modId">要查找的 Mod 的唯一标识符</param>
    /// <param name="gameInstancePath">要查找的游戏实例的路径</param>
    /// <param name="modEntry">如果查找成功, 则返回查找到的 Mod 条目, 否则返回 <see langword="null"/></param>
    /// <returns><see langword="true"/> 表示该 Mod 存在, <see langword="false"/> 表示该 Mod 不存在</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstancePath"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="InvalidOperationException">当指定的游戏实例不存在时抛出</exception>
    bool SearchMod(ModId modId, string gameInstancePath, [NotNullWhen(true)] out ModEntry? modEntry);

    /// <summary>
    /// 设置指定路径的游戏实例的名称
    /// </summary>
    /// <param name="gameInstancePath">游戏实例的路径</param>
    /// <param name="name">要设置的游戏实例名称</param>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstancePath"/> 或
    /// <paramref name="name"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="name"/> 为空字符串时抛出</exception>
    /// <exception cref="InvalidOperationException">当指定的游戏实例不存在时抛出</exception>
    void SetGameInstanceName(string gameInstancePath, string name);

    /// <summary>
    /// 移除指定的游戏实例
    /// </summary>
    /// <param name="gameInstancePath">要移除的游戏实例的路径</param>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstancePath"/> 为 <see langword="null"/> 时抛出</exception>
    void RemoveGameInstance(string gameInstancePath);

    /// <summary>
    /// 清空所有已加载的游戏实例
    /// </summary>
    void ClearGameInstances();
}
