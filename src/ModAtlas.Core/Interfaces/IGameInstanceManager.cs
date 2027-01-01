using ModAtlas.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 表示游戏实例管理器的接口
/// </summary>
public interface IGameInstanceManager
{
    /// <summary>
    /// 获取已加载的游戏实例列表
    /// </summary>
    IReadOnlyList<GameInstance> GameInstances { get; }

    /// <summary>
    /// 异步扫描指定路径下的所有游戏实例
    /// </summary>
    /// <param name="path">游戏实例的路径</param>
    /// <param name="onError">当扫描游戏实例时发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns>扫描结果</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="path"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="path"/> 为空字符串或仅包含空白字符的字符串时抛出</exception>
    /// <exception cref="OperationCanceledException">当操作被取消时抛出</exception>
    Task<GameInstanceScanResult> ScanGameInstancesAsync(
        string path,
        Action<Exception>? onError = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 设置游戏实例的名称
    /// </summary>
    /// <param name="gameInstance">要设置名称的游戏实例</param>
    /// <param name="name">要设置的名称</param>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstance"/> 或
    /// <paramref name="name"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="name"/> 为空字符串或仅包含空白字符的字符串时抛出</exception>
    void SetGameInstanceName(GameInstance gameInstance, string name);

    /// <summary>
    /// 移除指定的游戏实例
    /// </summary>
    /// <param name="gameInstance">要移除的游戏实例</param>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstance"/> 为 <see langword="null"/> 时抛出</exception>
    void RemoveGameInstance(GameInstance gameInstance);

    /// <summary>
    /// 清空所有已加载的游戏实例
    /// </summary>
    void ClearGameInstances();
}
