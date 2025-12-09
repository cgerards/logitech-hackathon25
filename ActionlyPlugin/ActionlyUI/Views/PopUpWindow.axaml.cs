using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using ActionlyUI.Models;
using ActionlyUI.Services;

namespace ActionlyUI.Views
{
    public partial class PopUpWindow : Window
    {
        private readonly IPCServer _ipcServer;
        public string? EnteredText { get; private set; }
        public PopUpState CurrentState { get; private set; } = PopUpState.Default;

        public PopUpWindow()
        {
            InitializeComponent();
            _ipcServer = new IPCServer();
            _ipcServer.MessageReceived += OnMessageReceived;

            Closing += (s, e) =>
            {
                _ipcServer.Stop();
            };
        }

        public IPCServer GetIPCServer() => _ipcServer;

        private void OnMessageReceived(object? sender, UIMessage message)
        {
            Dispatcher.UIThread.Post(() =>
            {
                HandleMessage(message);
            });
        }

        private void HandleMessage(UIMessage message)
        {
            switch (message.Type)
            {
                case MessageType.ShowPopup:
                    if (message.MouseX.HasValue && message.MouseY.HasValue)
                    {
                        Position = new PixelPoint((int)message.MouseX.Value, (int)message.MouseY.Value);
                    }
                    SetState(message.State ?? PopUpState.Default, message.PluginPath, message.AiResponse);
                    Show();
                    Activate();
                    break;

                case MessageType.UpdateState:
                    SetState(message.State ?? PopUpState.Default, message.PluginPath, message.AiResponse);
                    break;

                case MessageType.Close:
                    Close();
                    break;
            }
        }

        public void SetState(PopUpState state, string? pluginPath = null, AIResponse? aiResponse = null)
        {
            CurrentState = state;

            Control? view = state switch
            {
                PopUpState.Default => new DefaultView(this, pluginPath),
                PopUpState.Loading => new LoadingView(),
                PopUpState.Confirm => new ConfirmView(aiResponse, this),
                PopUpState.Settings => new SettingsView(pluginPath, this),
                _ => new DefaultView(this, pluginPath)
            };

            ContentHost.Content = view;

            // Adjust window size based on content
            Dispatcher.UIThread.Post(() =>
            {
                if (view is Control control)
                {
                    Width = Math.Max(240, control.DesiredSize.Width + 20);
                    Height = Math.Max(90, control.DesiredSize.Height + 30);
                }
            }, DispatcherPriority.Loaded);
        }

        public async void SendResponse(UIResponse response)
        {
            await _ipcServer.SendResponseAsync(response);
        }

        public void SetEnteredText(string text)
        {
            EnteredText = text;
        }
    }
}
