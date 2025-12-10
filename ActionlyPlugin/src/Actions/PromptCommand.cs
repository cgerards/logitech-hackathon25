namespace Loupedeck.ActionlyPlugin
{
    using System;
    using Loupedeck.ActionlyPlugin.Helpers;
    using Loupedeck.ActionlyPlugin.Helpers.Windows;
    using Loupedeck.ActionlyPlugin.Helpers.Models;

    public class PromptCommand : PluginMultistateDynamicCommand
    {

        public PromptCommand()
            : base(displayName: "Actionly", description: "Your AI Agent right in all MX-Master Mice!", groupName: "Commands") => this.AddState("Unleash the power of your MX Master with the seamless AI Agent!", "Initiate Prompt Session");

        protected override Boolean OnLoad()
        {
            this.Plugin.PluginEvents.AddEvent("ringing", "Play Ringing Haptic", "Description");
            return true;
        }

        protected override void RunCommand(String actionParameter)
        {

            if (OperatingSystem.IsWindows())
            {
                var pluginPath = this.Plugin.GetPluginDataDirectory();
                WindowsUI.ShowUi(pluginPath);
            }
            else if(OperatingSystem.IsMacOS())
            {
                PluginLog.Error("Mac Support not implemented yet");
            }

            AIResponse response = AIResponseStore.Instance.Get();
            if (response != null)
            {
                var executor = new CommandExecutor(this.Plugin.ClientApplication, response);
                PluginLog.Info("Reponse: " + response);
                executor.ExecuteCombination();
                this.Plugin.PluginEvents.RaiseEvent("ringing");
            }
            AIResponseStore.Instance.Set(null);
        }

        // This method is called when Loupedeck needs to show the command on the console or the UI.
        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            $"Prompt Button!";
    }
}
