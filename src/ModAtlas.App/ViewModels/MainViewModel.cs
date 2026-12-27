namespace ModAtlas.App.ViewModels;

/// <summary>
/// 主窗口视图模型
/// </summary>
/// <param name="toast">全局提示视图模型</param>
public sealed partial class MainViewModel(ToastViewModel toast)
{
    /// <summary>
    /// 全局提示视图模型
    /// </summary>
    public ToastViewModel Toast { get; } = toast;
}
