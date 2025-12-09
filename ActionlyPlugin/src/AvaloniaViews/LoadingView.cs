using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Loupedeck.ActionlyPlugin.AvaloniaViews
{
    public class LoadingView : UserControl
    {
        public LoadingView()
        {
            Width = 400;
            Height = 150;

            var stack = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            stack.Children.Add(new TextBlock
            {
                Text = "AGENT RUNNING",
                Foreground = Brushes.White,
                FontWeight = FontWeight.Bold,
                FontSize = 22,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            stack.Children.Add(new TextBlock
            {
                Text = "Please wait while the operation completes.",
                Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")),
                FontSize = 16,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            });

            stack.Children.Add(new TextBlock
            {
                Text = "⏳",
                FontSize = 40,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 16, 0, 0)
            });

            Content = stack;
        }
    }
}
