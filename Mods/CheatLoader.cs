using Game;
using GuGuMod.Mods.common;
using GuGuMod.Mods.configs;
using GuGuMod.Mods.Utils;
using GuGuMod.UI;
using GuGuMod.UI.Panels;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Ludiq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Il2CppSystem.TimeZoneInfo;

namespace GuGuMod.Mods
{
    class CheatLoader
    {
        // 是否已经初始化
        public static bool Inited = false;


        /**
         *  初始化所有的作弊模块
         */
        internal static void Init()
        {

            // 获取当前程序集（或指定 DLL）
            Assembly assembly = Assembly.GetExecutingAssembly(); // 或 Assembly.LoadFrom("YourMod.dll")

            // 获取所有继承自 BaseMod 的类型
            var modTypes = assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(BaseMod)) && !t.IsAbstract)
                .ToList();

            // 遍历并创建 GameObject 和组件
            foreach (Type modType in modTypes)
            {


                // 2. 动态添加组件
                ClassInjector.RegisterTypeInIl2Cpp(modType);

               
            }

            GuGuCore.Harmony.PatchAll();

        }


        //注入脚本
        [HarmonyPatch(typeof(MainManager), "Start")]
        class ModuleLoader
        {
            static void Prefix()
            {

                // 自动注入GM
                GMProPanel gMProPanel = UIManager.GetPanel<GMProPanel>(UIManager.Panels.GMPro);

                bool isSteam = GMPro.GMPro.CheckSteamManagerExists();

                if (!isSteam) {
                    gMProPanel.GMProInjected = true;
                    gMProPanel.injectedStatus.text = "只支持Steam";
                    gMProPanel.injectedStatus.color = Color.green;
                    GuGuCore.LogWarning("GMPro  只支持Steam");
                }

                //注入GMPro
                if (isSteam && GMProLoader.LoadGMPro(isSteam))
                {
                    gMProPanel.GMProInjected = true;
                    gMProPanel.injectedStatus.text = "已注入";
                    gMProPanel.injectedStatus.color = Color.green;
                    GuGuCore.LogWarning("GMPro注入成功");
                }



                DataHelper.HeroData.GetInstance().Init();
                BepInPluginLoader.Log.LogWarning($"------初始化Hero界面-----{DataHelper.HeroData.GetInstance().m_HeroData.count}");
               
                HeroPanel heroPanel =  UIManager.GetPanel<HeroPanel>(UIManager.Panels.Heros);
                heroPanel.RefreshAllHeroSection(DataHelper.HeroData.GetInstance().m_HeroData);

                SecurityManager.Instance.ClearImmortal();
                SecurityManager.Instance.ClearLSCheckTag();
                SecurityManager.Instance.ClearReportSource();

                SFLoginManager.Instance.CurClearNum = 0;
                SFLoginManager.Instance.ClearFunc();
                SFLoginManager.Instance.ClearLSFuncTag();
                SFLoginManager.Instance.ClearReportFunc();
                SFLoginManager.Instance.CurClearNum = 0;

                BepInPluginLoader.Log.LogWarning("------初始化作弊模块-----");

                // 获取当前程序集（或指定 DLL）
                Assembly assembly = Assembly.GetExecutingAssembly(); // 或 Assembly.LoadFrom("YourMod.dll")

                // 获取所有继承自 BaseMod 的类型
                var modTypes = assembly.GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(BaseMod)) && !t.IsAbstract)
                    .ToList();
                BepInPluginLoader.Log.LogWarning($"------找到 {modTypes.Count} 个模块-----");
                // 遍历并创建 GameObject 和组件
                foreach (Type modType in modTypes)
                {
                    
                    // 1. 创建 GameObject（名称取类名）
                    GameObject modObj = new GameObject(modType.Name);

                    // 2. 动态添加组件
                    Il2CppSystem.Type il2cppType = Il2CppType.From(modType);
                    modObj.AddComponent(il2cppType);

                    // 3. 防止销毁
                    UnityEngine.Object.DontDestroyOnLoad(modObj);

                    BepInPluginLoader.Log.LogWarning($"------初始化模块 {modType.Name} 成功-----");
                }


                // 清除作弊信息
                SecurityManager.Instance.ClearImmortal();
                BepInPluginLoader.Log.LogWarning($"------清除作弊记录-----");
                    
            }
        }
    }
}
