using ModAtlas.Core.Interfaces;
using ModAtlas.Core.Models.Enums;

namespace ModAtlas.Infrastructure.Services;

/// <summary>
/// 游戏实例检测器的实现类
/// </summary>
internal sealed class GameInstanceDetector : IGameInstanceDetector
{
    /// <inheritdoc/>
    public string? DetectGameVersion(string path)
    {
        throw new System.NotImplementedException();
    }

    /// <inheritdoc/>
    public ModLoaderType? DetectModLoaderType(string gameInstancePath)
    {
        throw new System.NotImplementedException();
    }
}
