using ModAtlas.Core.Models;
using System;
using System.Collections.Generic;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 表示一个替代组的接口, 其中的 Mod 之间是互相替代的关系
/// </summary>
public interface ISubstitutionSet : IReadOnlySet<ModId>
{
    /// <summary>
    /// 获取替代组的唯一标识符
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// 获取或设置替代组的名称
    /// </summary>
    /// <exception cref="ArgumentNullException">当尝试设置为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当尝试设置为空字符串或仅包含空白字符的字符串时抛出</exception>
    string Name { get; set; }

    /// <summary>
    /// 添加指定的 Mod 到替代组中
    /// </summary>
    /// <param name="modId">要添加的 Mod 的唯一标识符</param>
    /// <returns><see langword="true"/> 如果添加成功, <see langword="false"/> 如果该 Mod 已经在替代组中</returns>
    bool Add(ModId modId);

    /// <summary>
    /// 添加多个 Mod 到替代组中
    /// </summary>
    /// <param name="modIds">要添加的 Mod 的唯一标识符集合</param>
    /// <returns>添加成功的 Mod 的数量</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="modIds"/> 为 <see langword="null"/> 时抛出</exception>
    int AddRange(IEnumerable<ModId> modIds);

    /// <summary>
    /// 从替代组中移除指定的 Mod
    /// </summary>
    /// <param name="modId">要移除的 Mod 的唯一标识符</param>
    /// <returns><see langword="true"/> 如果移除成功, <see langword="false"/> 如果该 Mod 不在替代组中</returns>
    bool Remove(ModId modId);

    /// <summary>
    /// 从替代组中移除多个 Mod
    /// </summary>
    /// <param name="modIds">要移除的 Mod 的唯一标识符集合</param>
    /// <returns>移除成功的 Mod 的数量</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="modIds"/> 为 <see langword="null"/> 时抛出</exception>
    int RemoveRange(IEnumerable<ModId> modIds);

    /// <summary>
    /// 清空替代组中的所有 Mod
    /// </summary>
    void Clear();
}
