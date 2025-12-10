namespace Loupedeck.ActionlyPlugin.Helpers.Windows
{
    using System;
    using System.Windows;
    using Loupedeck.ActionlyPlugin.Platforms.Windows;

    public class WindowsUI
    {

        public static void ShowUi(String pluginPath)
        {

            WpfPopupHost.ShowDialogAndReturn(() =>
            {

                var popup = new PopUpWindow(pluginPath);

                // Place popup near mouse as a reasonable default
                var mousePos = Control.MousePosition;

                popup.WindowStartupLocation = WindowStartupLocation.Manual;
                popup.Left = mousePos.X;
                popup.Top = mousePos.Y;

                popup.ShowActivated = true;
                popup.Topmost = true;

                return popup;
            });

        }
    }
}
