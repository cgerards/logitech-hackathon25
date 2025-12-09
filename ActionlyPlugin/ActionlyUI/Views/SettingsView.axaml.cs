using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ActionlyUI.Models;

namespace ActionlyUI.Views
{
    public partial class SettingsView : UserControl
    {
        private readonly string? _pluginPath;
        private readonly PopUpWindow _parentWindow;
        private const string ModelFile = "model.txt";
        private const string ApiKeyFile = "apikey.txt";

        public SettingsView(string? pluginPath, PopUpWindow parentWindow)
        {
            InitializeComponent();
            _pluginPath = pluginPath;
            _parentWindow = parentWindow;
            LoadSettings();
        }

        private void LoadSettings()
        {
            if (string.IsNullOrEmpty(_pluginPath))
                return;

            try
            {
                Console.WriteLine($"[SettingsView] Loading settings from: {_pluginPath}");

                var modelFilePath = Path.Combine(_pluginPath, ModelFile);
                var apiKeyFilePath = Path.Combine(_pluginPath, ApiKeyFile);

                // Load model selection
                if (File.Exists(modelFilePath))
                {
                    string model = File.ReadAllText(modelFilePath);
                    foreach (var item in ModelComboBox.Items)
                    {
                        if (item is ComboBoxItem comboItem && comboItem.Tag?.ToString() == model)
                        {
                            ModelComboBox.SelectedItem = comboItem;
                            break;
                        }
                    }
                }
                else
                {
                    // Default to first item
                    if (ModelComboBox.Items.Count > 0)
                        ModelComboBox.SelectedIndex = 0;
                }

                // Load API key
                if (File.Exists(apiKeyFilePath))
                {
                    ApiKeyTextBox.Text = File.ReadAllText(apiKeyFilePath);
                }

                Console.WriteLine("[SettingsView] Settings loaded successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SettingsView] Error loading settings: {ex.Message}");
            }
        }

        private void SaveButton_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_pluginPath))
                return;

            try
            {
                Console.WriteLine("[SettingsView] Saving settings...");

                var selectedModel = (ModelComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
                var apiKey = ApiKeyTextBox.Text ?? "";

                var modelFilePath = Path.Combine(_pluginPath, ModelFile);
                var apiKeyFilePath = Path.Combine(_pluginPath, ApiKeyFile);

                File.WriteAllText(modelFilePath, selectedModel);
                File.WriteAllText(apiKeyFilePath, apiKey);

                Console.WriteLine("[SettingsView] Settings saved successfully");

                // Return to default view
                _parentWindow.SetState(PopUpState.Default, _pluginPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SettingsView] Error saving settings: {ex.Message}");
            }
        }

        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            // Return to default view without saving
            _parentWindow.SetState(PopUpState.Default, _pluginPath);
        }
    }
}
