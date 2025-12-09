using Avalonia;
using System;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Loupedeck.ActionlyPlugin.Helpers.Models;

namespace Loupedeck.ActionlyPlugin.AvaloniaViews
{
    public class ConfirmView : UserControl
    {
        private readonly AIResponse _response;
        private readonly PopUpWindow _parentWindow;

        public ConfirmView(AIResponse response, PopUpWindow parentWindow)
        {
            _response = response;
            _parentWindow = parentWindow;

            Width = 330;
            Height = 450;

            var border = new Border
            {
                Background = Brushes.Transparent,
                BorderBrush = new SolidColorBrush(Color.Parse("#FF404040")),
                BorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(16)
            };

            var mainGrid = new Grid
            {
                RowDefinitions = new RowDefinitions("Auto,Auto,*,Auto")
            };

            // Header
            var header = new TextBlock
            {
                Text = "CONFIRM ACTION",
                Foreground = Brushes.White,
                FontWeight = FontWeight.Bold,
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            Grid.SetRow(header, 0);
            mainGrid.Children.Add(header);

            // Explanation
            var explanation = new TextBlock
            {
                Text = _response?.Explanation ?? "No explanation provided.",
                Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20,
                Margin = new Thickness(0, 0, 0, 12)
            };
            Grid.SetRow(explanation, 1);
            mainGrid.Children.Add(explanation);

            // Combinations List
            var listBox = new ListBox
            {
                Background = new SolidColorBrush(Color.Parse("#FF0D0D0D")),
                BorderBrush = new SolidColorBrush(Color.Parse("#FF2A2A2A")),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(6),
                Margin = new Thickness(0, 0, 0, 16)
            };
            if (_response?.Combinations != null)
            {
                foreach (var combo in _response.Combinations)
                {
                    listBox.Items.Add(new TextBlock
                    {
                        Text = combo,
                        Foreground = new SolidColorBrush(Color.Parse("#FFE8E8E8")),
                        Padding = new Thickness(10, 8),
                        Margin = new Thickness(2)
                    });
                }
            }
            Grid.SetRow(listBox, 2);
            mainGrid.Children.Add(listBox);

            // Buttons
            var buttonStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var cancelButton = new Button
            {
                Content = "Cancel",
                Width = 130,
                Margin = new Thickness(0, 0, 8, 0),
                Background = new SolidColorBrush(Color.Parse("#FF2D2D2D")),
                Foreground = Brushes.White
            };
            cancelButton.Click += (s, e) =>
            {
                _parentWindow.AiResponse = null;
                _parentWindow.Close();
            };
            buttonStack.Children.Add(cancelButton);

            var confirmButton = new Button
            {
                Content = "Execute",
                Width = 130,
                Background = new SolidColorBrush(Color.Parse("#FF0078D4")),
                Foreground = Brushes.White
            };
            confirmButton.Click += (s, e) =>
            {
                _parentWindow.AiResponse = _response;
                _parentWindow.Close();
            };
            buttonStack.Children.Add(confirmButton);

            Grid.SetRow(buttonStack, 3);
            mainGrid.Children.Add(buttonStack);

            border.Child = mainGrid;
            Content = border;
        }
    }
}
