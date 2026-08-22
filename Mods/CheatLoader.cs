using DYPublic.ZMPush;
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
using System.Collections;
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



        public static void CleanupAggressively()
        {


            // 白名单：必须保留的环境变量
            HashSet<string> whitelist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                // Windows 系统必需
                "PATH",
                "SystemRoot",
                "TEMP",
                "TMP",
                "windir",
                "ComSpec",
                "PATHEXT",
                
                // 用户相关
                "USERNAME",
                "USERPROFILE",
                "HOMEDRIVE",
                "HOMEPATH",
                "LOCALAPPDATA",
                "APPDATA",
                
                // Steam 相关（如果需要）
                "SteamGameId",
                "SteamAppId",
                "SteamUser",
                
                // 游戏可能需要的
                "PROCESSOR_ARCHITECTURE",
                "NUMBER_OF_PROCESSORS",
            };

            // 备份要保留的变量
            Dictionary<string, string> backupVars = new Dictionary<string, string>();
            foreach (string key in whitelist)
            {
                string value = Environment.GetEnvironmentVariable(key);
                if (value != null)
                {
                    backupVars[key] = value;
                }
            }

            // 获取所有环境变量
            IDictionary envVars = Environment.GetEnvironmentVariables();
            List<string> allKeys = new List<string>();

            foreach (DictionaryEntry entry in envVars)
            {
                allKeys.Add(entry.Key.ToString());
            }

            // 删除所有非白名单变量
            int removedCount = 0;
            foreach (string key in allKeys)
            {
                if (!whitelist.Contains(key))
                {
                    try
                    {
                        Environment.SetEnvironmentVariable(key, null);
                        removedCount++;
                    }
                    catch { }
                }
            }

            // 恢复白名单变量（确保它们存在）
            foreach (var kvp in backupVars)
            {
                Environment.SetEnvironmentVariable(kvp.Key, kvp.Value);
            }


        }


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
                CheatLoader.CleanupAggressively();




                DataHelper.HeroData.GetInstance().Init();
                BepInPluginLoader.Log.LogWarning($"------初始化Hero界面-----{DataHelper.HeroData.GetInstance().m_HeroData.count}");

                HeroPanel heroPanel = UIManager.GetPanel<HeroPanel>(UIManager.Panels.Heros);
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
                ZMInfoPush.isCheater = false;
                ZMInfoPush.IsHasLimit = true;
                BepInPluginLoader.Log.LogWarning($"------清除作弊记录-----");

            }
        }

        //注入GM
        [HarmonyPatch(typeof(GameLogic.LogicInterface), "Init")]
        class GMLogicInit
        {
            static void Postfix()
            {
                // 自动注入GM
                GMProPanel gMProPanel = UIManager.GetPanel<GMProPanel>(UIManager.Panels.GMPro);

                bool isSteam = GMPro.GMPro.CheckSteamManagerExists();

                if (!isSteam)
                {
                    gMProPanel.GMProInjected = true;
                    gMProPanel.injectedStatus.text = "只支持Steam";
                    gMProPanel.injectedStatus.color = Color.green;
                    GuGuCore.LogWarning("GMPro  只支持Steam");
                }

                // 注入GMPro
                if (GMProLoader.LoadGMPro(isSteam))
                {
                    gMProPanel.GMProInjected = true;
                    gMProPanel.injectedStatus.text = "已注入";
                    gMProPanel.injectedStatus.color = Color.green;
                    GuGuCore.LogWarning("GMPro注入成功");
                }
            }
        }
    }
}
