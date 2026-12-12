using DataHelper;
using Game;
using GuGuMod.UI.Panels;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;

namespace GuGuMod.Mods;

internal static class GameplayModules
{
    private static readonly Type[] components = typeof(BaseMod).Assembly.GetTypes()
        .Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(BaseMod)))
        .ToArray();

    private static HeroData heroData;
    private static HeroPanel heroPanel;
    private static GameObject root;

    internal static void Init()
    {
        foreach (var type in components)
            ClassInjector.RegisterTypeInIl2Cpp(type);

        GuGuCore.Harmony.PatchAll(typeof(GameplayModules).Assembly);
        GuGuCore.Log($"已应用玩法补丁，目标方法数 {GuGuCore.Harmony.GetPatchedMethods().Count()}");
    }

    internal static void AttachHeroPanel(HeroPanel panel)
    {
        heroPanel = panel;
        if (heroData != null)
            panel.RefreshAllHeroSection(heroData.m_HeroData);
    }

    [HarmonyPatch(typeof(MainManager), "Start")]
    private static class MainManagerStart
    {
        private static void Prefix()
        {
            heroData = HeroData.GetInstance();
            heroData.Init();
            if (!root)
            {
                root = new GameObject("GuGuMod.Gameplay");
                UnityEngine.Object.DontDestroyOnLoad(root);
                foreach (var type in components)
                    root.AddComponent(Il2CppType.From(type));
                GuGuCore.Log($"已加载 {components.Length} 个玩法组件");
            }
            heroPanel?.RefreshAllHeroSection(heroData.m_HeroData);
        }
    }
}
