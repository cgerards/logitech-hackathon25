using System;

namespace ActionlyUI.Models
{
    public enum MessageType
    {
        ShowPopup,
        UpdateState,
        Close,
        Response
    }

    public enum PopUpState
    {
        Default,
        Confirm,
        Loading,
        Settings
    }

    public class UIMessage
    {
        public MessageType Type { get; set; }
        public PopUpState? State { get; set; }
        public string? Data { get; set; }
        public AIResponse? AiResponse { get; set; }
        public string? PluginPath { get; set; }
        public double? MouseX { get; set; }
        public double? MouseY { get; set; }
    }

    public class AIResponse
    {
        public string? Explanation { get; set; }
        public string[]? Combinations { get; set; }
    }

    public class UIResponse
    {
        public bool Success { get; set; }
        public string? EnteredText { get; set; }
        public AIResponse? AiResponse { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
