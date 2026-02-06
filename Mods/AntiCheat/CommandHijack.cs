using DYPublic.Duonet;
using DYPublic.XLog;
using GuGuMod.Mods.configs;
using HarmonyLib;
using NetFunc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.AntiCheat
{
    class CommandHijack : BaseMod
    {

        [HarmonyPatch(typeof(DebugDY), "LogHelper")]
        class LogHelperHiJack
        {
            static void Prefix(LogType type, string logInfo, DebugType debugType, DebugColor debugColor)
            {


                if (AttributeConfig.debugSwitch.Value) {
                    BepInPluginLoader.Log.LogWarning($"----DebugDY: {logInfo}------");
                }
            

            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveLogConsoleLimit")]
        class HaveLogConsoleLimitHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false; // 跳过原方法                                                                                      
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveGMLimit")]
        class HaveGMLimitHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveDecryptLimit")]
        class HaveDecryptLimitHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveServerLimit")]
        class HaveServerLimitHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveTestEntranceLimit2")]
        class HaveTestEntranceLimit2Hook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "CanLogOnNoEditor")]
        class CanLogOnNoEditorHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HasZMOutTestLimit")]
        class HasZMOutTestLimitHook
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(LimitManager), "HaveLimit")]
        class HaveLimitHook
        {
            static bool Prefix(string str, ref bool __result)
            {
                // 可选：记录检查了哪些限制                                                                                      
                if (AttributeConfig.debugSwitch.Value)
                {
                    BepInPluginLoader.Log.LogWarning($"----LimitManager.HaveLimit: {str}------");
                }
                __result = true;
                return false;
            }
        }



                                                                              

        //[HarmonyPatch(typeof(DYPublic.UI.ScrollView), "UpdateItems")]
        //class ScrollViewUpdateItemsHook
        //{
        //    static bool Prefix(ref bool __result, Bounds viewBounds, Bounds contentBounds)
        //    {
        //        __result = true;
        //        return false;
        //    }
        //}

    
    }
}
