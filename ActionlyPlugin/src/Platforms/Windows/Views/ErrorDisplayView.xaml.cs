namespace Loupedeck.ActionlyPlugin.Platforms.Windows.Views
{
    using System;
    using System.Windows;
    using System.Windows.Controls;

    public partial class ErrorDisplayView : UserControl
    {
        public event EventHandler CloseRequested;

        public ErrorDisplayView(string errorMessage)
        {
            this.InitializeComponent();
            ErrorMessageTextBlock.Text = errorMessage;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
