using Avalonia;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System.IO;

namespace Loupedeck.ActionlyPlugin.AvaloniaViews
{
    public class DefaultView : UserControl
    {
        private readonly PopUpWindow _parentWindow;
        private readonly TextBox _inputTextBox;

        public DefaultView(PopUpWindow parentWindow)
        {
            _parentWindow = parentWindow;

            Width = 400;
            Height = 150;

            var mainStack = new StackPanel
            {
                Margin = new Thickness(5),
                Background = Brushes.Transparent
            };

            // Header Grid
            var headerGrid = new Grid
            {
                Margin = new Thickness(0, 0, 0, 2),
                ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto")
            };

            // Logo
            try
            {
                var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AvaloniaViews", "actionly-logo.png");
                if (File.Exists(logoPath))
                {
                    var logo = new Image
                    {
                        Width = 50,
                        Height = 50,
                        Margin = new Thickness(0, 0, 8, 0),
                        VerticalAlignment = VerticalAlignment.Top,
                        Stretch = Stretch.Uniform,
                        Source = new Bitmap(logoPath)
                    };
                    Grid.SetColumn(logo, 0);
                    headerGrid.Children.Add(logo);
                }
            }
            catch { /* Logo optional */ }

            // Text Stack
            var textStack = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center
            };
            textStack.Children.Add(new TextBlock
            {
                Text = "Welcome!",
                Foreground = Brushes.White,
                FontWeight = FontWeight.Bold,
                FontSize = 22
            });
            textStack.Children.Add(new TextBlock
            {
                Text = "Tell the Agent the task he should handle",
                Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")),
                FontSize = 16,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 0)
            });
            Grid.SetColumn(textStack, 1);
            headerGrid.Children.Add(textStack);

            // Settings Button
            var settingsButton = new Button
            {
                Width = 28,
                Height = 22,
                Margin = new Thickness(8, 0, 0, 0),
                Padding = new Thickness(0),
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Content = new TextBlock { Text = "⚙", Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")), FontSize = 16 }
            };
            settingsButton.Click += (s, e) => _parentWindow.SetState(PopUpState.Settings);
            Grid.SetColumn(settingsButton, 2);
            headerGrid.Children.Add(settingsButton);

            // Close Button
            var closeButton = new Button
            {
                Width = 28,
                Height = 22,
                Padding = new Thickness(0),
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Content = new TextBlock { Text = "✕", Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")), FontSize = 15 }
            };
            closeButton.Click += (s, e) => _parentWindow.Close();
            Grid.SetColumn(closeButton, 3);
            headerGrid.Children.Add(closeButton);

            mainStack.Children.Add(headerGrid);

            // Input Grid
            var inputGrid = new Grid
            {
                Margin = new Thickness(5, 2, 5, 0),
                ColumnDefinitions = new ColumnDefinitions("*,36")
            };

            // TextBox
            _inputTextBox = new TextBox
            {
                MinWidth = 180,
                MinHeight = 60,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Background = new SolidColorBrush(Color.Parse("#FF1E1E1E")),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.Parse("#FF3E3E42")),
                Padding = new Thickness(6),
                VerticalContentAlignment = VerticalAlignment.Top,
                Watermark = "Type your request here... (Enter to send)"
            };
            _inputTextBox.KeyDown += InputTextBox_KeyDown;
            Grid.SetColumn(_inputTextBox, 0);
            inputGrid.Children.Add(_inputTextBox);

            // Send Button
            var sendButton = new Button
            {
                Width = 32,
                Height = 28,
                Margin = new Thickness(6, 0, 0, 0),
                Background = new SolidColorBrush(Color.Parse("#FF2A8BF2")),
                Foreground = Brushes.White,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Content = new TextBlock { Text = "➤", FontSize = 16 }
            };
            sendButton.Click += (s, e) => HandleSubmit();
            Grid.SetColumn(sendButton, 1);
            inputGrid.Children.Add(sendButton);

            mainStack.Children.Add(inputGrid);

            Content = mainStack;

            // Focus input when loaded
            AttachedToVisualTree += (s, e) => _inputTextBox.Focus();
        }

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (e.KeyModifiers & KeyModifiers.Shift) == 0)
            {
                e.Handled = true;
                HandleSubmit();
            }
        }

        private void HandleSubmit()
        {
            var text = _inputTextBox.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text))
                return;

            _parentWindow.SetEnteredText(text);
            _parentWindow.SetState(PopUpState.Loading);
        }
    }
}
