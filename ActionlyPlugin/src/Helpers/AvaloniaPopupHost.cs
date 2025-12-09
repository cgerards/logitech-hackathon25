using System;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

namespace Loupedeck.ActionlyPlugin.Helpers
{
    internal static class AvaloniaPopupHost
    {
        private static readonly object Sync = new object();
        private static Thread _uiThread;
        private static bool _isInitialized = false;

        private static void EnsureStarted()
        {
            if (_isInitialized)
                return;

            lock (Sync)
            {
                if (_isInitialized)
                    return;

                var started = new ManualResetEventSlim(false);

                _uiThread = new Thread(() =>
                {
                    try
                    {
                        // Build and start Avalonia application
                        AppBuilder.Configure<AvaloniaApp>()
                            .UsePlatformDetect()
                            .LogToTrace()
                            .StartWithClassicDesktopLifetime(new string[] { });
                    }
                    catch (Exception ex)
                    {
                        PluginLog.Error($"[AvaloniaPopupHost] Error starting Avalonia: {ex.Message}");
                    }
                })
                {
                    IsBackground = true,
                    Name = "AvaloniaUIThread"
                };

                _uiThread.SetApartmentState(ApartmentState.STA);
                _uiThread.Start();

                // Wait a bit for Avalonia to initialize
                Thread.Sleep(1000);
                _isInitialized = true;

                PluginLog.Info("[AvaloniaPopupHost] Avalonia UI thread started");
            }
        }

        public static T ShowDialog<T>(Func<T> createWindow) where T : Window
        {
            EnsureStarted();

            T window = null;
            var completed = new ManualResetEventSlim(false);

            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    window = createWindow();
                    window.ShowDialog(null);
                }
                catch (Exception ex)
                {
                    PluginLog.Error($"[AvaloniaPopupHost] Error showing dialog: {ex.Message}");
                }
                finally
                {
                    completed.Set();
                }
            });

            completed.Wait();
            return window;
        }

        public static void Invoke(Action action)
        {
            EnsureStarted();
            Dispatcher.UIThread.Post(action);
        }
    }

    // Minimal Avalonia Application
    internal class AvaloniaApp : Application
    {
        public override void Initialize()
        {
            Styles.Add(new Avalonia.Themes.Fluent.FluentTheme());
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                // Don't set MainWindow - we'll create windows on demand
                desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
