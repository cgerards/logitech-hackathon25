using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ActionlyUI.Views;
using System;
using System.Threading.Tasks;

namespace ActionlyUI;

public partial class App : Application
{
    private PopUpWindow? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _mainWindow = new PopUpWindow();
            desktop.MainWindow = _mainWindow;

            // Start IPC server
            _ = Task.Run(async () =>
            {
                try
                {
                    await _mainWindow.GetIPCServer().StartAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[App] IPC Server error: {ex.Message}");
                }
            });

            // Don't show window initially - wait for IPC message
            desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnExplicitShutdown;
        }

        base.OnFrameworkInitializationCompleted();
    }
}