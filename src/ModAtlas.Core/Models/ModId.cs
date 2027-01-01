using System;

namespace ModAtlas.Core.Models;

/// <summary>
/// 表示一个 Mod 的唯一标识符
/// </summary>
public readonly record struct ModId
{
    /// <summary>
    /// 获取 Mod 的唯一标识符的值
    /// </summary>
    public string Value { get; } = string.Empty;

    /// <summary>
    /// 初始化一个新的 <see cref="ModId"/> 实例
    /// </summary>
    /// <param name="value">Mod 的唯一标识符的值</param>
    /// <exception cref="ArgumentNullException">如果 <paramref name="value"/> 为 <see langword="null"/></exception>
    /// <exception cref="ArgumentException">如果 <paramref name="value"/> 为空或仅包含空白字符</exception>
    public ModId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(value));
        Value = value.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// 重写 <see cref="object.ToString"/> 方法以返回 Mod 的唯一标识符的值
    /// </summary>
    /// <returns>Mod 的唯一标识符的值</returns>
    public override string ToString()
    {
        return Value;
    }
}
