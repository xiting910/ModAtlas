using Avalonia.Controls;
using Avalonia.Input;
using ModAtlas.App.Models;
using ModAtlas.App.ViewModels;

namespace ModAtlas.App.Views;

/// <summary>
/// 提示条目视图
/// </summary>
public sealed partial class ToastView : UserControl
{
    /// <summary>
    /// 构造函数, 初始化组件
    /// </summary>
    public ToastView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 鼠标进入提示条目时暂停该条目的倒计时
    /// </summary>
    /// <param name="sender">提示条目</param>
    /// <param name="e">指针事件参数</param>
    private void OnToastPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Border { DataContext: Toast toast })
        {
            toast.IsPaused = true;
        }
    }

    /// <summary>
    /// 鼠标离开提示条目时恢复该条目的倒计时
    /// </summary>
    /// <param name="sender">提示条目</param>
    /// <param name="e">指针事件参数</param>
    private void OnToastPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Border { DataContext: Toast toast })
        {
            toast.IsPaused = false;
        }
    }

    /// <summary>
    /// 点击提示条目时立即关闭该条目并执行其点击回调
    /// </summary>
    /// <param name="sender">提示条目</param>
    /// <param name="e">点击事件参数</param>
    private void OnToastTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Border { DataContext: Toast toast } && DataContext is ToastViewModel viewModel)
        {
            viewModel.InvokeClick(toast);
        }
    }
}
