namespace ModAtlas.Core.Models;

/// <summary>
/// 持久化的游戏实例记录
/// </summary>
/// <param name="Path">实例文件夹路径</param>
/// <param name="Name">用户自定义名称</param>
public sealed record StoredGameInstance(string Path, string Name);
