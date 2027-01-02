using ModAtlas.Core.Interfaces;
using ModAtlas.Core.Models;
using ModAtlas.Core.Models.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModAtlas.Infrastructure.Services.Loaders;

/// <summary>
/// <see cref="ModLoaderType.NeoForge"/> 加载器的实现
/// </summary>
internal sealed class NeoForgeModLoader : IModLoader
{
    /// <inheritdoc/>
    public ModLoaderType Type => ModLoaderType.NeoForge;

    /// <inheritdoc/>
    public string? DetectModLoaderVersion(string gameInstancePath)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<ModId, ModEntry>> LoadModsAsync(string path, Action<Exception>? onError = null, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
