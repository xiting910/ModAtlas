namespace ModAtlas.Core.Models;

/// <summary>
/// 表示一个 Mod 条目
/// </summary>
/// <param name="Id">Mod 的唯一标识符</param>
/// <param name="Name">Mod 的名称</param>
public sealed record ModEntry(ModId Id, string Name);
