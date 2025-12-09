using Avalonia;
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Loupedeck.ActionlyPlugin.Helpers.Models;

namespace Loupedeck.ActionlyPlugin.AvaloniaViews
{
    public enum PopUpState
    {
        Default,
        Confirm,
        Loading,
        Settings
    }

    public class PopUpWindow : Window
    {
        private readonly ContentControl _contentHost;

        public string EnteredText { get; private set; }
        public AIResponse AiResponse { get; set; }
        public PopUpState CurrentState { get; private set; } = PopUpState.Default;
        public string PluginPath { get; set; }

        public PopUpWindow()
        {
            Title = "Actionly";
            Width = 400;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            SystemDecorations = SystemDecorations.None;
            TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            CanResize = false;

            var border = new Border
            {
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Color.Parse("#232423")),
                BoxShadow = new BoxShadows(new BoxShadow
                {
                    OffsetY = 2,
                    Blur = 12,
                    Spread = 2,
                    Color = Color.Parse("#40000000")
                })
            };

            _contentHost = new ContentControl();
            border.Child = _contentHost;
            Content = border;
        }

        public void SetState(PopUpState state, string pluginPath = null)
        {
            CurrentState = state;
            PluginPath = pluginPath ?? PluginPath;

            Control view = state switch
            {
                PopUpState.Default => new DefaultView(this),
                PopUpState.Loading => new LoadingView(),
                PopUpState.Confirm => new ConfirmView(AiResponse, this),
                PopUpState.Settings => new SettingsView(PluginPath, this),
                _ => new DefaultView(this)
            };

            _contentHost.Content = view;

            // Adjust window size
            if (view.DesiredSize.Width > 0)
            {
                Width = Math.Max(240, view.DesiredSize.Width + 20);
                Height = Math.Max(90, view.DesiredSize.Height + 30);
            }
        }

        public void SetEnteredText(string text)
        {
            EnteredText = text;
        }
    }
}
