using DataHelper;
using Game;
using GameWorkDllNS;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.AntiCheat
{
    class AntiCheat : BaseMod
    {



        [HarmonyPatch(typeof(SecurityManager), "InitNew")]
        class SecurityInitEscape
        {
            static void Postfix()
            {
                BepInPluginLoader.Log.LogWarning($"-----SecurityManager 关闭------");

            }
        }

        [HarmonyPatch(typeof(SecurityManager), "IsImmortal")]
        class SecurityInitEscape1
        {
            static void Postfix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"-----IsImmortal 截断------");
                __result = false;
            }
        }


        [HarmonyPatch(typeof(ScanruleData), "GetAllScanrule")]
        class ScanruleDataEscape
        {
            static void Postfix(ref Il2CppSystem.Collections.Generic.List<scanruleclass> __result)
            {
                if (__result != null) {
                    __result.Clear();
                }
                BepInPluginLoader.Log.LogWarning($"-----SecurityManager 关闭------");
            }
        }

        [HarmonyPatch(typeof(s2cnetwar), "C2GSImmortalFunc")]
        class C2GSImmortalFuncEscape
        {
            static bool Prefix(int iImmortal)
            {
                BepInPluginLoader.Log.LogWarning($"-----C2GSImmortalFunc 上报作弊，已截断------");
                iImmortal = 0;
                return true;
            }
        }

        [HarmonyPatch(typeof(SecurityManager), "ClientRecord")]
        class ClientRecordEscape
        {
            static bool Prefix( string log)
            {
                BepInPluginLoader.Log.LogWarning($"-----ClientRecord 记录作弊，{log} 已截断------");
                return true;
            }
        }



        [HarmonyPatch(typeof(GameWorkNew), "SetCheckCallback")]
        class GameWorkNewEscape
        {
            static bool Prefix(Action<int, string> _EPAction, Action<string, int, int> _SCAction)
            {

                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "InitFunc")]
        class SFLoginManagerEscape
        {
            static bool Prefix()
            {
                return false;
            }
        }
        [HarmonyPatch(typeof(SFLoginManager), "InFuncTime")]
        class SFLoginManagerEscapeInFuncTime
        {
            static void Postfix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"----- InFuncTime 截断------");
                __result = false;
            }
        }
    }
}
