using Avalonia;
using Avalonia.Logging;
using System;

namespace project_manager;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        // 启用控制台日志输出
        System.Diagnostics.Trace.Listeners.Add(new System.Diagnostics.ConsoleTraceListener());

        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace(LogEventLevel.Debug, LogArea.Control, LogArea.Layout, LogArea.Binding, LogArea.Property);
    }
}