using System.ComponentModel;

namespace ModAtlas.App.Models;

/// <summary>
/// <see cref="Toast"/> 的位置枚举
/// </summary>
public enum ToastPosition
{
    /// <summary>
    /// 左上角
    /// </summary>
    [Description("左上角")]
    TopLeft,

    /// <summary>
    /// 顶部居中
    /// </summary>
    [Description("顶部居中")]
    TopCenter,

    /// <summary>
    /// 右上角
    /// </summary>
    [Description("右上角")]
    TopRight,

    /// <summary>
    /// 左下角
    /// </summary>
    [Description("左下角")]
    BottomLeft,

    /// <summary>
    /// 底部居中
    /// </summary>
    [Description("底部居中")]
    BottomCenter,

    /// <summary>
    /// 右下角
    /// </summary>
    [Description("右下角")]
    BottomRight
}
