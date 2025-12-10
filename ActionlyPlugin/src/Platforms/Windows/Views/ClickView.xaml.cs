namespace Loupedeck.ActionlyPlugin.Platforms.Windows.Views
{

    using System;
    using System.Windows;
    using System.Windows.Controls;
    public partial class ClickView : UserControl
    {
        public event EventHandler ContinueRequested;

        public ClickView(string message = null)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(message))
                MessageTextBlock.Text = message;
        }

        private void ContinueButton_Click(object sender, RoutedEventArgs e)
        {
            ContinueRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}