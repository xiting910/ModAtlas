using System.Collections.Generic;

namespace ModAtlas.Core.Models;

/// <summary>
/// 表示游戏实例扫描结果
/// </summary>
/// <param name="LoadedCount">加载的游戏实例数量</param>
/// <param name="UnsupportedInstances">不支持的游戏实例路径列表</param>
public sealed record GameInstanceScanResult(int LoadedCount, IReadOnlyCollection<string> UnsupportedInstances);
