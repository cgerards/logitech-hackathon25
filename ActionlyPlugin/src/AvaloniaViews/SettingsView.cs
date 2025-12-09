using Avalonia;
using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Loupedeck.ActionlyPlugin.Helpers;

namespace Loupedeck.ActionlyPlugin.AvaloniaViews
{
    public class SettingsView : UserControl
    {
        private readonly string _pluginPath;
        private readonly PopUpWindow _parentWindow;
        private const string ModelFile = "model.txt";
        private const string ApiKeyFile = "apikey.txt";

        private readonly ComboBox _modelComboBox;
        private readonly TextBox _apiKeyTextBox;

        public SettingsView(string pluginPath, PopUpWindow parentWindow)
        {
            _pluginPath = pluginPath;
            _parentWindow = parentWindow;

            Width = 400;
            Height = 200;

            var mainStack = new StackPanel
            {
                Margin = new Thickness(12)
            };

            // Close Button Grid
            var closeGrid = new Grid
            {
                Margin = new Thickness(0, 0, 0, 8)
            };
            var closeButton = new Button
            {
                Width = 28,
                Height = 22,
                HorizontalAlignment = HorizontalAlignment.Right,
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                Content = new TextBlock { Text = "✕", Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")), FontSize = 15 }
            };
            closeButton.Click += (s, e) => _parentWindow.SetState(PopUpState.Default);
            closeGrid.Children.Add(closeButton);
            mainStack.Children.Add(closeGrid);

            // Model Selection Grid
            var modelGrid = new Grid
            {
                Margin = new Thickness(5, 8, 5, 0),
                ColumnDefinitions = new ColumnDefinitions("Auto,*")
            };
            var modelLabel = new TextBlock
            {
                Text = "Model",
                Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")),
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            Grid.SetColumn(modelLabel, 0);
            modelGrid.Children.Add(modelLabel);

            _modelComboBox = new ComboBox
            {
                Height = 30,
                Background = new SolidColorBrush(Color.Parse("#2d2d30")),
                Foreground = new SolidColorBrush(Color.Parse("#e0e0e0"))
            };
            _modelComboBox.Items.Add(new ComboBoxItem { Content = "Gemini 2.5 Flash", Tag = "gemini-2.5-flash" });
            _modelComboBox.Items.Add(new ComboBoxItem { Content = "Gemini 2.5 Pro", Tag = "gemini-2.5-pro" });
            _modelComboBox.Items.Add(new ComboBoxItem { Content = "Gemini 2.5 Flash Lite", Tag = "gemini-2.5-flash-lite" });
            _modelComboBox.Items.Add(new ComboBoxItem { Content = "Mock", Tag = "mock" });
            Grid.SetColumn(_modelComboBox, 1);
            modelGrid.Children.Add(_modelComboBox);
            mainStack.Children.Add(modelGrid);

            // API Key Grid
            var apiKeyGrid = new Grid
            {
                Margin = new Thickness(5, 12, 5, 0),
                ColumnDefinitions = new ColumnDefinitions("Auto,*")
            };
            var apiKeyLabel = new TextBlock
            {
                Text = "API Key:",
                Foreground = new SolidColorBrush(Color.Parse("#FFD0D0D0")),
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            Grid.SetColumn(apiKeyLabel, 0);
            apiKeyGrid.Children.Add(apiKeyLabel);

            _apiKeyTextBox = new TextBox
            {
                Background = new SolidColorBrush(Color.Parse("#FF1E1E1E")),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.Parse("#FF3E3E42")),
                Padding = new Thickness(6),
                Watermark = "Enter your API key here"
            };
            Grid.SetColumn(_apiKeyTextBox, 1);
            apiKeyGrid.Children.Add(_apiKeyTextBox);
            mainStack.Children.Add(apiKeyGrid);

            // Save Button
            var saveButton = new Button
            {
                Content = "Save",
                Width = 140,
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = new SolidColorBrush(Color.Parse("#FF2A8BF2")),
                Foreground = Brushes.White
            };
            saveButton.Click += SaveButton_Click;
            mainStack.Children.Add(saveButton);

            Content = mainStack;

            LoadSettings();
        }

        private void LoadSettings()
        {
            if (string.IsNullOrEmpty(_pluginPath))
                return;

            try
            {
                var modelFilePath = Path.Combine(_pluginPath, ModelFile);
                var apiKeyFilePath = Path.Combine(_pluginPath, ApiKeyFile);

                // Load model selection
                if (File.Exists(modelFilePath))
                {
                    string model = File.ReadAllText(modelFilePath);
                    foreach (var item in _modelComboBox.Items)
                    {
                        if (item is ComboBoxItem comboItem && comboItem.Tag?.ToString() == model)
                        {
                            _modelComboBox.SelectedItem = comboItem;
                            break;
                        }
                    }
                }
                else
                {
                    // Default to first item
                    if (_modelComboBox.Items.Count > 0)
                        _modelComboBox.SelectedIndex = 0;
                }

                // Load API key
                if (File.Exists(apiKeyFilePath))
                {
                    _apiKeyTextBox.Text = File.ReadAllText(apiKeyFilePath);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Error loading settings: {ex.Message}");
            }
        }

        private void SaveButton_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_pluginPath))
                return;

            try
            {
                var selectedModel = (_modelComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
                var apiKey = _apiKeyTextBox.Text ?? "";

                var modelFilePath = Path.Combine(_pluginPath, ModelFile);
                var apiKeyFilePath = Path.Combine(_pluginPath, ApiKeyFile);

                File.WriteAllText(modelFilePath, selectedModel);
                File.WriteAllText(apiKeyFilePath, apiKey);

                PluginLog.Info("Settings saved successfully");

                // Return to default view
                _parentWindow.SetState(PopUpState.Default);
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Error saving settings: {ex.Message}");
            }
        }
    }
}
