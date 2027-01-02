using ModAtlas.Core.Models.Enums;
using System;

namespace ModAtlas.Core.Interfaces;

/// <summary>
/// 游戏实例检测器的接口
/// </summary>
public interface IGameInstanceDetector
{
    /// <summary>
    /// 检测指定路径下的游戏实例的版本
    /// </summary>
    /// <param name="path">要检测的路径</param>
    /// <returns>检测到的游戏版本, 如果该路径不是游戏实例或者无法检测到则返回 <see langword="null"/></returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="path"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="path"/> 为空字符串时抛出</exception>
    string? DetectGameVersion(string path);

    /// <summary>
    /// 检测指定游戏实例的 Mod 加载器类型
    /// </summary>
    /// <param name="gameInstancePath">游戏实例的路径</param>
    /// <returns>检测到的 Mod 加载器类型, 如果无法检测到则返回 <see langword="null"/></returns>
    /// <exception cref="ArgumentNullException">当 <paramref name="gameInstancePath"/> 为 <see langword="null"/> 时抛出</exception>
    /// <exception cref="ArgumentException">当 <paramref name="gameInstancePath"/> 为空字符串时抛出</exception>
    ModLoaderType? DetectModLoaderType(string gameInstancePath);
}
