namespace Loupedeck.ActionlyPlugin.Platforms.Windows.Views
{
    using System;
    using System.Windows;
    using System.Windows.Controls;
    using Loupedeck.ActionlyPlugin.Helpers;
    using Loupedeck.ActionlyPlugin.Helpers.Models;

    public partial class ConfirmView : UserControl
    {

        public AIResponse Response { get; set; }
        public event EventHandler CloseRequested;
        public event EventHandler ConfirmRequested;
        public bool HasCombinations = false; 

        public ConfirmView(AIResponse response)
        {
            this.InitializeComponent();
            this.Response = response;
            this.DataContext = this;
            this.HasCombinations = this.Response?.Combinations != null && this.Response.Combinations.Length > 0;
            PluginLog.Info("ConfirmView initialized with response." + response.Explanation + " comb: " + this.HasCombinations);
        }


        private void CloseButton_Click(object sender, RoutedEventArgs e) =>
            // Event auslösen
            CloseRequested?.Invoke(this, EventArgs.Empty);


        private void Confirm_Click(Object sender, RoutedEventArgs e)
        {
            this.ConfirmRequested?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }

        private void Cancel_Click(Object sender, RoutedEventArgs e)
        {
            PluginLog.Info("Cancel_Click triggered in ConfirmView.");
            var win = Window.GetWindow(this);

            if (win != null)
            {
                AIResponseStore.Instance.Set(null);
                win.DialogResult = false;
                win.Close();
            }
        }
    }
}