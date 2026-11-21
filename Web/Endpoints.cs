namespace DEKE.AltStream {
    /// <summary>
    /// Static class holding urls to all relevant AltStream endpoints
    /// </summary>
    public static class Endpoints {
        public const string DashboardURL = "https://altstream.online/" + Strings.PlaceholderChannelName + "/settings?tab=bot";
        public const string Stream = "https://altstream.online/api/v2/chat/stream?channel=";
        public const string Rewards = "https://altstream.online/api/v1/channels/" + Strings.PlaceholderChannelName + "/rewards";
    }
}