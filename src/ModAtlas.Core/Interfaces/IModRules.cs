using ModAtlas.Core.Models;
using System;
using System.Collections.Generic;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 表示一个用于定义 Mod 规则的接口
/// </summary>
public interface IModRules
{
    /// <summary>
    /// 获取被忽略的 Mod 集合
    /// </summary>
    IReadOnlySet<ModId> IgnoredMods { get; }

    /// <summary>
    /// 获取 Mod 替代组的集合
    /// </summary>
    IReadOnlyCollection<ISubstitutionSet> SubstitutionGroups { get; }

    /// <summary>
    /// 添加一个被忽略的 Mod
    /// </summary>
    /// <param name="modId">要被忽略的 Mod 的唯一标识符</param>
    /// <returns><see langword="true"/> 如果添加成功, <see langword="false"/> 如果该 Mod 已经被忽略</returns>
    bool AddIgnoredMod(ModId modId);

    /// <summary>
    /// 添加多个被忽略的 Mod
    /// </summary>
    /// <param name="modIds">要被忽略的 Mod 的唯一标识符集合</param>
    /// <returns>添加成功的 Mod 的数量</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="modIds"/> 为 <see langword="null"/> 时抛出</exception>
    int AddIgnoredMods(IEnumerable<ModId> modIds);

    /// <summary>
    /// 删除一个被忽略的 Mod
    /// </summary>
    /// <param name="modId">要被删除的被忽略的 Mod 的唯一标识符</param>
    /// <returns><see langword="true"/> 如果删除成功, <see langword="false"/> 如果该 Mod 没有被忽略</returns>
    bool RemoveIgnoredMod(ModId modId);

    /// <summary>
    /// 删除多个被忽略的 Mod
    /// </summary>
    /// <param name="modIds">要被删除的被忽略的 Mod 的 唯一标识符集合</param>
    /// <returns>删除成功的 Mod 的数量</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="modIds"/> 为 <see langword="null"/> 时抛出</exception>
    int RemoveIgnoredMods(IEnumerable<ModId> modIds);

    /// <summary>
    /// 清空所有被忽略的 Mod
    /// </summary>
    void ClearIgnoredMods();

    /// <summary>
    /// 创建一个新的 Mod 替代组并添加到 Mod 规则中
    /// </summary>
    /// <param name="name">替代组的名称</param>
    /// <returns>创建的 Mod 替代组</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="name"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="name"/> 为空字符串或仅包含空白字符的字符串时抛出</exception>
    ISubstitutionSet CreateSubstitutionGroup(string name);

    /// <summary>
    /// 删除一个 Mod 替代组
    /// </summary>
    /// <param name="id">要删除的 Mod 替代组的唯一标识符</param>
    /// <returns><see langword="true"/> 如果删除成功, <see langword="false"/> 如果没有找到指定的替代组</returns>
    bool RemoveSubstitutionGroup(Guid id);

    /// <summary>
    /// 删除多个 Mod 替代组
    /// </summary>
    /// <param name="ids">要删除的 Mod 替代组的唯一标识符集合</param>
    /// <returns>删除成功的替代组的数量</returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="ids"/> 为 <see langword="null"/> 时抛出</exception>
    int RemoveSubstitutionGroups(IEnumerable<Guid> ids);

    /// <summary>
    /// 清空所有 Mod 替代组
    /// </summary>
    void ClearSubstitutionGroups();
}
