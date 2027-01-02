using ModAtlas.Core.Models;
using ModAtlas.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 表示一个 Mod 加载器的接口
/// </summary>
public interface IModLoader
{
    /// <summary>
    /// 获取 Mod 加载器的类型
    /// </summary>
    ModLoaderType Type { get; }

    /// <summary>
    /// 检测指定游戏实例的 Mod 加载器版本
    /// </summary>
    /// <param name="gameInstancePath">游戏实例的路径</param>
    /// <returns>检测到的 Mod 加载器版本, 如果无法检测到则返回 <see langword="null"/></returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstancePath"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="gameInstancePath"/> 为空字符串时抛出</exception>
    string? DetectModLoaderVersion(string gameInstancePath);

    /// <summary>
    /// 异步加载指定路径下的所有 Mod
    /// </summary>
    /// <param name="path">Mod 的路径</param>
    /// <param name="onError">当加载 Mod 时发生异常时的回调</param>
    /// <param name="cancellationToken">用于取消操作的 <see cref="CancellationToken"/></param>
    /// <returns>加载到的 Mod 字典, 键为 <see cref="ModId"/> 对象, 值为 <see cref="ModEntry"/> 对象</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="path"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="path"/> 为空字符串时抛出</exception>
    /// <exception cref="OperationCanceledException">当操作被取消时抛出</exception>
    Task<IReadOnlyDictionary<ModId, ModEntry>> LoadModsAsync(
        string path,
        Action<Exception>? onError = null,
        CancellationToken cancellationToken = default
    );
}
