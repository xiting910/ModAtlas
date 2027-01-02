using ModAtlas.Core.Models.Enums;
using System.Collections.Generic;

namespace ModAtlas.Core.Models;

/// <summary>
/// 表示一个游戏实例
/// </summary>
/// <param name="Path">游戏实例的路径</param>
/// <param name="Name">游戏实例的名称</param>
/// <param name="GameVersion">游戏实例的版本</param>
/// <param name="ModLoaderVersion">游戏实例的 Mod 加载器版本</param>
/// <param name="ModLoaderType">游戏实例的 Mod 加载器类型</param>
/// <param name="Mods">游戏实例的 Mod 字典</param>
public sealed record GameInstance(
    string Path,
    string Name,
    string GameVersion,
    string ModLoaderVersion,
    ModLoaderType ModLoaderType,
    IReadOnlyDictionary<ModId, ModEntry> Mods
);
