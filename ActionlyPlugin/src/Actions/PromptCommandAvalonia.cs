namespace Loupedeck.ActionlyPlugin
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Loupedeck.ActionlyPlugin.Helpers;
    using Loupedeck.ActionlyPlugin.AvaloniaViews;

    public class PromptCommandAvalonia : PluginMultistateDynamicCommand
    {
        public PromptCommandAvalonia()
            : base(displayName: "Actionly", description: "Your AI Agent right in all MX-Master Mice!", groupName: "Commands")
        {
            this.AddState("Unleash the power of your MX Master with the seamless AI Agent!", "Initiate Prompt Session");
        }

        protected override Boolean OnLoad()
        {
            this.Plugin.PluginEvents.AddEvent("ringing", "Play Ringing Haptic", "Description");
            return true;
        }

        protected override void RunCommand(String actionParameter)
        {
            _ = Task.Run(() => RunCommandAsync());
        }

        private async Task RunCommandAsync()
        {
            try
            {
                var path = this.Plugin.GetPluginDataDirectory();

                // Show the dialog using Avalonia in-process
                var popup = AvaloniaPopupHost.ShowDialog(() =>
                {
                    var window = new PopUpWindow();
                    window.PluginPath = path;
                    window.SetState(PopUpState.Default, path);
                    return window;
                });

                // Check if user submitted text
                if (string.IsNullOrEmpty(popup.EnteredText))
                {
                    PluginLog.Info("User canceled or no input provided");
                    return;
                }

                var enteredText = popup.EnteredText;
                PluginLog.Info($"User entered: {enteredText}");

                // Update to loading state
                AvaloniaPopupHost.Invoke(() => popup.SetState(PopUpState.Loading, path));

                // Call AI service
                var aiClient = new GeminiClient();
                string apiKey = LoadApiKey(path);
                string model = LoadModel(path);

                var aiResponse = await aiClient.GenerateFromTextAndImageAsync(apiKey, enteredText, model);
                popup.AiResponse = aiResponse;

                // Show confirm state
                AvaloniaPopupHost.Invoke(() => popup.SetState(PopUpState.Confirm, path));

                // Wait for the window to close (user confirms or cancels)
                // The window is already shown in ShowDialog, so we wait for confirmation in the stored response

                if (popup.AiResponse != null)
                {
                    PluginLog.Info("User confirmed execution");

                    // Execute the commands
                    CommandExecutor executor = new CommandExecutor(this.Plugin.ClientApplication, popup.AiResponse);
                    executor.ExecuteCombination();
                    this.Plugin.PluginEvents.RaiseEvent("ringing");
                }
                else
                {
                    PluginLog.Info("User canceled execution");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Error in RunCommandAsync: {ex.Message}");
            }
        }

        private string LoadApiKey(string pluginPath)
        {
            try
            {
                var keyFile = Path.Combine(pluginPath, "apikey.txt");
                if (File.Exists(keyFile))
                {
                    return File.ReadAllText(keyFile);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Error loading API key: {ex.Message}");
            }
            return string.Empty;
        }

        private string LoadModel(string pluginPath)
        {
            try
            {
                var modelFile = Path.Combine(pluginPath, "model.txt");
                if (File.Exists(modelFile))
                {
                    return File.ReadAllText(modelFile);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Error loading model: {ex.Message}");
            }
            return "gemini-2.5-flash";
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            $"Prompt Button!";
    }
}
