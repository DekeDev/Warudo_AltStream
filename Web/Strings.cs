using System.Collections.Generic;

namespace DEKE.AltStream {
    /// <summary>
    /// Collection of important strings used throughout the plugin.
    /// </summary>
    public static class Strings {
        public static Dictionary<SSEStatus, string> SSEStatusStrings = new() {
            {SSEStatus.Disconnected, "Disconnected from AltStream"},
            {SSEStatus.Error, "Error while connecting to AltStream!"},
            {SSEStatus.Connecting, "Connecting..."},
            {SSEStatus.Connected, "Connected to AltStream!"},
        };
        
        public const string PlaceholderChannelName = "[channel_name]";
        
        public const string PluginInfo = "Plugin with useful nodes to interact with the AltStream API";
        public const string PluginHelp = "Make sure to use the correct capitalization for your user name and be careful about not showing your bot token on stream!";

        public const string TokenHelp = "You can create a new bot token at https://altstream.online/[channel_name]/settings?tab=bot";
    }
}