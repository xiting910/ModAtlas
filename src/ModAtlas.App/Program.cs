using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModAtlas.Core;
using ModAtlas.Infrastructure;
using System;

namespace ModAtlas.App;

/// <summary>
/// 程序入口类
/// </summary>
file static class Program
{
    /// <summary>
    /// 未知异常类
    /// </summary>
    /// <param name="message">异常消息</param>
    private sealed class UnknownException(string? message) : Exception(message);

    /// <summary>
    /// 应用程序入口点
    /// </summary>
    /// <param name="args">命令行参数</param>
    /// <returns>应用程序退出码</returns>
    [STAThread]
    private static int Main(string[] args)
    {
        AppDomain.CurrentDomain.UnhandledException += static (_, e) =>
        {
            var ex = e.ExceptionObject as Exception ?? new UnknownException(e.ExceptionObject.ToString());
            UnhandledExceptionHelper.HandleException(e.IsTerminating, ex);
        };

        var configBuilder = new ConfigurationBuilder();
        foreach (var file in FileSystem.Settings.EnumerateFiles(FileSystem.JsonFileSuffix))
        {
            _ = configBuilder.AddJsonFile(file.FullName);
        }

        var serviceCollection = new ServiceCollection()
            .AddSingleton<IConfiguration>(configBuilder.Build())
            .AddLogging(static builder => builder.AddFileLogger())
            .AddCore()
            .AddInfrastructure()
            .AddApp();

        using var serviceProvider = serviceCollection.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        App.InjectServiceProvider(serviceProvider);
        var appBuilder = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

        return appBuilder.StartWithClassicDesktopLifetime(args);
    }
}
