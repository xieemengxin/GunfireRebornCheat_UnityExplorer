#if BIE
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using GuGuMod.Config;
using GuGuMod.Loader.BIE;
using BepInEx.Unity.IL2CPP;

#if CPP
#if BIPUNITY
using BepInEx.Unity.IL2CPP;
#else
using BepInEx.IL2CPP;
#endif
#endif
#if MONO
#if BIPUNITY
using BepInEx.Unity.Mono;
#endif
#endif

namespace GuGuMod
{
    [BepInEx.BepInPlugin(GuGuCore.GUID, "GuGuMod", GuGuCore.VERSION)]

    public class BepInPluginLoader :
#if MONO
        BaseUnityPlugin
#else
        BasePlugin
#endif
        , IExplorerLoader
    {
        public static BepInPluginLoader Instance;

        public ManualLogSource LogSource
#if MONO
            => Logger;
#else
            => Log;
#endif
        const string IL2CPP_LIBS_FOLDER =
#if UNHOLLOWER
            "unhollowed"
#else
            "interop"
#endif
            ;
        public string UnhollowedModulesFolder => Path.Combine(Paths.BepInExRootPath, IL2CPP_LIBS_FOLDER);

        public ConfigHandler ConfigHandler => _configHandler;
        private BepInExConfigHandler _configHandler;

        public Harmony HarmonyInstance => s_harmony;
        private static readonly Harmony s_harmony = new(GuGuCore.GUID);
        
        public string ExplorerFolderName => GuGuCore.DEFAULT_EXPLORER_FOLDER_NAME;
        public string ExplorerFolderDestination => Paths.PluginPath;
        public static new BepInEx.Logging.ManualLogSource Log { get; } = BepInEx.Logging.Logger.CreateLogSource("GunfireReborn");
        public Action<object> OnLogMessage => LogSource.LogMessage;
        public Action<object> OnLogWarning => LogSource.LogWarning;
        public Action<object> OnLogError => LogSource.LogError;

        private void Init()
        {
            Instance = this;
            _configHandler = new BepInExConfigHandler();
            GuGuCore.Init(this);
        }

#if MONO // Mono
        internal void Awake()
        {
            Init();
        }

#else   // Il2Cpp
        public override void Load()
        {
            Init();
        }
#endif
    }
}
#endif