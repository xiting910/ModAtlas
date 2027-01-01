using ModAtlas.Core.Models;
using ModAtlas.Core.Models.Enums;

namespace ModAtlas.Core.Tests;

/// <summary>
/// <see cref="GameInstance"/> 的单元测试
/// </summary>
public sealed class GameInstanceTests
{
    /// <summary>
    /// 合法参数构造后保留所有属性
    /// </summary>
    /// <param name="modLoaderType">要验证的模组加载器类型</param>
    [Theory]
    [InlineData(ModLoaderType.Fabric)]
    [InlineData(ModLoaderType.NeoForge)]
    public void Constructor_ValidValues_PreservesProperties(ModLoaderType modLoaderType)
    {
        var mods = new[] { new ModEntry(new("Fabric-Api"), "Fabric API") };

        var instance = new GameInstance("instance-path", "Test Instance", "1.21.1", "0.20.1", modLoaderType, mods);

        Assert.Equal("instance-path", instance.Path);
        Assert.Equal("Test Instance", instance.Name);
        Assert.Equal("1.21.1", instance.GameVersion);
        Assert.Equal("0.20.1", instance.ModLoaderVersion);
        Assert.Equal(modLoaderType, instance.ModLoaderType);
        Assert.Equal(mods[0], Assert.Single(instance.Mods));
    }

    /// <summary>
    /// 字符串参数为 null 时抛出 <see cref="ArgumentNullException"/>
    /// </summary>
    /// <param name="parameterName">要置空的构造参数名</param>
    [Theory]
    [InlineData("path")]
    [InlineData("name")]
    [InlineData("gameVersion")]
    [InlineData("modLoaderVersion")]
    public void Constructor_NullStringArgument_ThrowsArgumentNullException(string parameterName)
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => CreateInstanceWithArgument(parameterName, null)
        );

        Assert.Equal(parameterName, exception.ParamName);
    }

    /// <summary>
    /// 字符串参数为空或仅空白时抛出 <see cref="ArgumentException"/>
    /// </summary>
    /// <param name="parameterName">要置为无效值的构造参数名</param>
    /// <param name="value">无效的字符串参数值</param>
    [Theory]
    [InlineData("path", "")]
    [InlineData("path", "   ")]
    [InlineData("name", "")]
    [InlineData("name", "   ")]
    [InlineData("gameVersion", "")]
    [InlineData("gameVersion", "   ")]
    [InlineData("modLoaderVersion", "")]
    [InlineData("modLoaderVersion", "   ")]
    public void Constructor_EmptyOrWhitespaceStringArgument_ThrowsArgumentException(
        string parameterName,
        string value)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => CreateInstanceWithArgument(parameterName, value)
        );

        Assert.Equal(parameterName, exception.ParamName);
    }

    /// <summary>
    /// Mod 列表为 null 时抛出 <see cref="ArgumentNullException"/>
    /// </summary>
    [Fact]
    public void Constructor_NullMods_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            static () => new GameInstance("instance-path", "Test Instance", "1.21.1", "0.20.1", ModLoaderType.Fabric, null!)
        );

        Assert.Equal("mods", exception.ParamName);
    }

    /// <summary>
    /// 查询已存在的 mod 时返回 true 并返回对应条目, 大小写和首尾空白不影响匹配
    /// </summary>
    [Fact]
    public void SearchMod_ExistingMod_ReturnsEntry()
    {
        var expected = new ModEntry(new("Fabric-Api"), "Fabric API");
        var mods = new[] { expected, new ModEntry(new("sodium"), "Sodium") };
        var instance = CreateValidInstance(mods: mods);

        var found = instance.SearchMod(new(" FABRIC-API "), out var modEntry);

        Assert.True(found);
        Assert.Same(expected, modEntry);
    }

    /// <summary>
    /// 查询不存在的 mod 时返回 false 且输出参数为 null
    /// </summary>
    [Fact]
    public void SearchMod_MissingMod_ReturnsFalseAndNull()
    {
        var instance = CreateValidInstance();

        var found = instance.SearchMod(new("missing-mod"), out var modEntry);

        Assert.False(found);
        Assert.Null(modEntry);
    }

    /// <summary>
    /// 创建使用默认加载器和默认模组列表的合法实例
    /// </summary>
    /// <param name="modLoaderType">模组加载器类型</param>
    /// <param name="mods">模组列表, 为 null 时使用空列表</param>
    /// <returns>新建的游戏实例</returns>
    private static GameInstance CreateValidInstance(
        ModLoaderType modLoaderType = ModLoaderType.Fabric,
        IReadOnlyList<ModEntry>? mods = null)
    {
        return new(
            "instance-path",
            "Test Instance",
            "1.21.1",
            "0.20.1",
            modLoaderType,
            mods ?? []
        );
    }

    /// <summary>
    /// 按参数名创建指定字符串参数取值的实例, 用于验证构造参数校验
    /// </summary>
    /// <param name="parameterName">要替换的构造参数名</param>
    /// <param name="value">字符串参数值</param>
    /// <returns>构造得到的实例; 参数无效时构造函数抛出异常</returns>
    /// <exception cref="ArgumentOutOfRangeException">当 <paramref name="parameterName"/> 不受支持时抛出</exception>
    private static GameInstance CreateInstanceWithArgument(string parameterName, string? value)
    {
        return parameterName switch
        {
            "path" => new GameInstance(value!, "Test Instance", "1.21.1", "0.20.1", ModLoaderType.Fabric, []),
            "name" => new GameInstance("instance-path", value!, "1.21.1", "0.20.1", ModLoaderType.Fabric, []),
            "gameVersion" => new GameInstance("instance-path", "Test Instance", value!, "0.20.1", ModLoaderType.Fabric, []),
            "modLoaderVersion" => new GameInstance("instance-path", "Test Instance", "1.21.1", value!, ModLoaderType.Fabric, []),
            _ => throw new ArgumentOutOfRangeException(nameof(parameterName)),
        };
    }
}
