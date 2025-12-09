using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ActionlyUI.Models;

namespace ActionlyUI.Views
{
    public partial class ConfirmView : UserControl
    {
        private readonly AIResponse? _response;
        private readonly PopUpWindow _parentWindow;

        public ConfirmView(AIResponse? response, PopUpWindow parentWindow)
        {
            InitializeComponent();
            _response = response;
            _parentWindow = parentWindow;

            if (_response != null)
            {
                ExplanationText.Text = _response.Explanation ?? "No explanation provided.";
                if (_response.Combinations != null)
                {
                    CombinationsList.ItemsSource = _response.Combinations;
                }
            }

            Console.WriteLine($"[ConfirmView] Initialized with response: {_response?.Explanation}");
        }

        private void Confirm_Click(object? sender, RoutedEventArgs e)
        {
            Console.WriteLine("[ConfirmView] Confirm clicked");

            // Send confirmation response back to plugin
            _parentWindow.SendResponse(new UIResponse
            {
                Success = true,
                AiResponse = _response
            });

            _parentWindow.Close();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            Console.WriteLine("[ConfirmView] Cancel clicked");

            // Send cancellation response back to plugin
            _parentWindow.SendResponse(new UIResponse
            {
                Success = false
            });

            _parentWindow.Close();
        }
    }
}
