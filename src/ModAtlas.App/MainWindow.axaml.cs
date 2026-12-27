using Avalonia.Controls;
using ModAtlas.App.Views;

namespace ModAtlas.App;

/// <summary>
/// 桌面端主窗口, 承载 <see cref="MainView"/>
/// </summary>
public sealed partial class MainWindow : Window
{
    /// <summary>
    /// 初始化 <see cref="MainWindow"/> 实例
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }
}
