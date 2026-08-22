using GuGuMod.Config;

namespace GuGuMod.Mods.configs
{
    class FSClientConfig
    {
        /// <summary>是否启用自定义 FS 连接（拦截 StartLogicLink / StartPeerLink）</summary>
        public static ConfigElement<bool> Enabled;

        /// <summary>自定义 FS 服务器地址</summary>
        public static ConfigElement<string> ServerHost;

        /// <summary>自定义 FS 服务器端口</summary>
        public static ConfigElement<int> ServerPort;

        /// <summary>连接超时（秒）</summary>
        public static ConfigElement<int> ConnectTimeout;

        /// <summary>是否显示调试日志</summary>
        public static ConfigElement<bool> DebugLog;

        internal static void CreateConfigElements()
        {
            Enabled = new ConfigElement<bool>(
                "自定义FS", "Enable Custom Fight Server", true);
            ServerHost = new ConfigElement<string>(
                "FS地址", "Custom FS Server Host", "172.20.31.197");
            ServerPort = new ConfigElement<int>(
                "FS端口", "Custom FS Server Port", 12345);
            ConnectTimeout = new ConfigElement<int>(
                "连接超时", "Connect Timeout (seconds)", 10);
            DebugLog = new ConfigElement<bool>(
                "FS调试日志", "Enable FS debug logging", true);
        }
    }
}
