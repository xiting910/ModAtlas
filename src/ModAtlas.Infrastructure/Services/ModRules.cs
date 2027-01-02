using ModAtlas.Core.Interfaces;
using ModAtlas.Core.Models;
using System;
using System.Collections.Generic;

namespace ModAtlas.Infrastructure.Services;

/// <summary>
/// Mod 规则的实现类
/// </summary>
internal sealed class ModRules : IModRules
{
    /// <inheritdoc/>
    public IReadOnlySet<ModId> IgnoredMods => throw new NotImplementedException();

    /// <inheritdoc/>
    public IReadOnlyCollection<ISubstitutionSet> SubstitutionGroups => throw new NotImplementedException();

    /// <inheritdoc/>
    public bool AddIgnoredMod(ModId modId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int AddIgnoredMods(IEnumerable<ModId> modIds)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool RemoveIgnoredMod(ModId modId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int RemoveIgnoredMods(IEnumerable<ModId> modIds)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public void ClearIgnoredMods()
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public ISubstitutionSet CreateSubstitutionGroup(string name)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool RemoveSubstitutionGroup(Guid id)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int RemoveSubstitutionGroups(IEnumerable<Guid> ids)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public void ClearSubstitutionGroups()
    {
        throw new NotImplementedException();
    }
}
