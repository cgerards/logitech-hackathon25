namespace Loupedeck.ActionlyPlugin.Helpers
{
    using System;
    using System.Globalization;
    using System.Runtime.InteropServices;

    public class KeyboardHelper
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint idThread);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static CultureInfo GetCurrentKeyboardLayout()
        {
            try
            {
                // Das Layout des aktuell fokussierten Fensters abfragen
                IntPtr foregroundWindow = GetForegroundWindow();
                uint threadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);

                // Die untere 16-Bit-Hälfte des Rückgabewerts ist die Language ID (LCID)
                IntPtr layoutId = GetKeyboardLayout(threadId);
                int lcid = (int)layoutId & 0xFFFF;

                return new CultureInfo(lcid);
            }
            catch
            {
                return CultureInfo.CurrentCulture;
            }
        }
    }
}
