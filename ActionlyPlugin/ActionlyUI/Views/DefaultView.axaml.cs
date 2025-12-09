using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ActionlyUI.Models;

namespace ActionlyUI.Views
{
    public partial class DefaultView : UserControl
    {
        private readonly PopUpWindow _parentWindow;
        private readonly string? _pluginPath;

        public DefaultView(PopUpWindow parentWindow, string? pluginPath)
        {
            InitializeComponent();
            _parentWindow = parentWindow;
            _pluginPath = pluginPath;

            // Focus the input textbox when loaded
            InputTextBox.AttachedToVisualTree += (s, e) => InputTextBox.Focus();

            // Handle Enter key to submit
            InputTextBox.KeyDown += InputTextBox_KeyDown;
        }

        private void InputTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (e.KeyModifiers & KeyModifiers.Shift) == 0)
            {
                e.Handled = true;
                HandleSubmit();
            }
        }

        private void SendButton_Click(object? sender, RoutedEventArgs e)
        {
            HandleSubmit();
        }

        private void HandleSubmit()
        {
            var text = InputTextBox.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(text))
                return;

            _parentWindow.SetEnteredText(text);

            // Switch to loading state
            _parentWindow.SetState(PopUpState.Loading, _pluginPath);

            // Send the text back to the plugin
            _parentWindow.SendResponse(new UIResponse
            {
                Success = true,
                EnteredText = text
            });
        }

        private void SettingsButton_Click(object? sender, RoutedEventArgs e)
        {
            _parentWindow.SetState(PopUpState.Settings, _pluginPath);
        }

        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            _parentWindow.SendResponse(new UIResponse
            {
                Success = false
            });
            _parentWindow.Close();
        }
    }
}
