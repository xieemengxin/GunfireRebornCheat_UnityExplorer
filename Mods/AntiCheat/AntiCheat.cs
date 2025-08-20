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



        //[HarmonyPatch(typeof(SecurityManager), "InitNew")]
        //class SecurityInitEscape
        //{
        //    static void Postfix()
        //    {
        //        BepInPluginLoader.Log.LogWarning($"-----SecurityManager 关闭------");
               
        //    }
        //}

        //[HarmonyPatch(typeof(SecurityManager), "IsImmortal")]
        //class IsImmortalEscape
        //{
        //    static bool Prefix(ref bool __result)
        //    {
        //        BepInPluginLoader.Log.LogWarning($"-----SecurityManager 关闭------");
        //        __result = false;
        //        return false;
        //    }
        //}
        
        

        [HarmonyPatch(typeof(GameWorkNew), "Init")]
        class GameWorkNewEscape
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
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

    }
}
