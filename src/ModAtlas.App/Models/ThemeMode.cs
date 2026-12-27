using System.ComponentModel;

namespace ModAtlas.App.Models;

/// <summary>
/// 主题模式枚举
/// </summary>
public enum ThemeMode
{
    /// <summary>
    /// 跟随系统
    /// </summary>
    [Description("跟随系统")]
    System,

    /// <summary>
    /// 浅色模式
    /// </summary>
    [Description("浅色模式")]
    Light,

    /// <summary>
    /// 深色模式
    /// </summary>
    [Description("深色模式")]
    Dark
}
