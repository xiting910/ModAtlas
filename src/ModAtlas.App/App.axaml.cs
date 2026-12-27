using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using ModAtlas.App.Models;
using ModAtlas.App.ViewModels;
using ModAtlas.Infrastructure;
using System;
using System.Threading.Tasks;

namespace ModAtlas.App;

/// <summary>
/// 应用程序类
/// </summary>
public sealed partial class App : Application
{
    /// <summary>
    /// 服务容器字段
    /// </summary>
    private static IServiceProvider? _serviceProvider;

    /// <summary>
    /// 获取服务容器
    /// </summary>
    /// <exception cref="InvalidOperationException">服务容器未初始化</exception>
    public static IServiceProvider ServiceProvider => _serviceProvider ??
        throw new InvalidOperationException($"{nameof(_serviceProvider)} is not initialized. ");

    /// <summary>
    /// 注入服务容器
    /// </summary>
    /// <param name="serviceProvider">服务容器</param>
    public static void InjectServiceProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider ??= serviceProvider;
    }

    /// <summary>
    /// 应用指定的主题模式
    /// </summary>
    /// <param name="themeMode">主题模式</param>
    public static void ApplyTheme(ThemeMode themeMode)
    {
        Current?.RequestedThemeVariant = themeMode switch
        {
            ThemeMode.Light => ThemeVariant.Light,
            ThemeMode.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default
        };
    }

    /// <summary>
    /// 框架初始化完成时调用的方法
    /// </summary>
    /// <exception cref="InvalidOperationException">服务容器未初始化</exception>
    /// <exception cref="NotSupportedException">不支持的应用程序生命周期</exception>
    public override void OnFrameworkInitializationCompleted()
    {
        base.OnFrameworkInitializationCompleted();

        if (_serviceProvider is not IServiceProvider serviceProvider)
        {
            throw new InvalidOperationException($"{nameof(_serviceProvider)} is not initialized. ");
        }

        var toastViewModel = serviceProvider.GetRequiredService<ToastViewModel>();
        Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            var ex = e.Exception;
            UnhandledExceptionHelper.HandleException(false, ex);
            toastViewModel.Show(
                $"发生未处理的 UI 线程异常: {ex.Message}, 阅读 " +
                UnhandledExceptionHelper.UnhandledExceptionLogFilePath +
                " 以查看详细信息"
            );
            e.Handled = true;
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            var ex = e.Exception;
            UnhandledExceptionHelper.HandleException(false, ex);
            Avalonia.Threading.Dispatcher.UIThread.Post(() => toastViewModel.Show(
                $"发生未处理的后台线程异常: {ex.Message}, 阅读 " +
                UnhandledExceptionHelper.UnhandledExceptionLogFilePath +
                " 以查看详细信息"
            ));
            e.SetObserved();
        };

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>()
            };

            ApplyTheme(serviceProvider.GetRequiredService<AppOptions>().ThemeMode);
        }
        else
        {
            throw new NotSupportedException("Not supported application lifetime.");
        }
    }
}
