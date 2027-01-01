using ModAtlas.Core.Models;

namespace ModAtlas.Core.Tests;

/// <summary>
/// <see cref="ModId"/> 的单元测试
/// </summary>
public sealed class ModIdTests
{
    /// <summary>
    /// 构造时去除首尾空白并转为小写, 且规范化后的值相等
    /// </summary>
    [Fact]
    public void Constructor_MixedCaseWithWhitespace_NormalizesValueAndEquality()
    {
        var modId = new ModId("  Fabric-Api  ");
        var normalized = new ModId("fabric-api");

        Assert.Equal("fabric-api", modId.Value);
        Assert.Equal(normalized, modId);
        Assert.Equal(normalized.GetHashCode(), modId.GetHashCode());
    }

    /// <summary>
    /// 不同大小写的 mod id 规范化后相等
    /// </summary>
    [Fact]
    public void Constructor_DifferentCasing_NormalizesToSameValue()
    {
        var upper = new ModId("SODIUM");
        var lower = new ModId("sodium");

        Assert.Equal("sodium", upper.Value);
        Assert.Equal(lower, upper);
    }

    /// <summary>
    /// <see cref="ModId.ToString"/> 返回规范化后的值
    /// </summary>
    [Fact]
    public void ToString_NormalizedModId_ReturnsValue()
    {
        var modId = new ModId(" Fabric-Api ");

        Assert.Equal("fabric-api", modId.ToString());
    }

    /// <summary>
    /// <see langword="null"/> 值抛出 <see cref="ArgumentNullException"/>
    /// </summary>
    [Fact]
    public void Constructor_NullValue_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(static () => new ModId(null!));

        Assert.Equal("value", exception.ParamName);
    }

    /// <summary>
    /// 空字符串或仅空白字符串抛出 <see cref="ArgumentException"/>
    /// </summary>
    /// <param name="value">无效的 mod id 值</param>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespaceValue_ThrowsArgumentException(string value)
    {
        var exception = Assert.Throws<ArgumentException>(() => new ModId(value));

        Assert.Equal("value", exception.ParamName);
    }
}
