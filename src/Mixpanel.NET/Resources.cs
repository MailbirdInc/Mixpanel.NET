namespace Mixpanel.NET {
    public static class Resources {
        public static string MixpanelAPIUrl { get { return "https://api.mixpanel.com"; } }
        public static string MixpanelWebUrl { get { return "https://mixpanel.com"; } }

        public static string Track(string proxy = null) {
            proxy = proxy ?? MixpanelAPIUrl;
            return proxy + "/track";
        }

        public static string Engage(string proxy = null) {
            proxy = proxy ?? MixpanelAPIUrl;
            return proxy + "/engage";
        }

        public static string Query(string method, string proxy = null)
        {
            proxy = proxy ?? MixpanelWebUrl;
            return proxy + "/api/query/" + method;
        }
    }
}