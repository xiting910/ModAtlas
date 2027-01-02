using ModAtlas.Core.Interfaces;
using ModAtlas.Core.Models;
using System;
using System.Collections;
using System.Collections.Generic;

namespace ModAtlas.Infrastructure.Services;

/// <summary>
/// 替代组的实现类, 其中的 Mod 之间是互相替代的关系
/// </summary>
internal sealed class SubstitutionSet : ISubstitutionSet
{
    /// <inheritdoc/>
    public Guid Id => throw new NotImplementedException();

    /// <inheritdoc/>
    public string Name
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int Count => throw new NotImplementedException();

    /// <inheritdoc/>
    public bool Add(ModId modId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int AddRange(IEnumerable<ModId> modIds)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool Remove(ModId modId)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public int RemoveRange(IEnumerable<ModId> modIds)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public void Clear()
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool Contains(ModId item)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public IEnumerator<ModId> GetEnumerator()
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool IsProperSubsetOf(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool IsProperSupersetOf(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool IsSubsetOf(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool IsSupersetOf(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool Overlaps(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public bool SetEquals(IEnumerable<ModId> other)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
