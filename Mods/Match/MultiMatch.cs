using DataHelper;
using DYPublic.Steamworks;
using Game;
using GameWorkDllNS;
using GM;
using HarmonyLib;

using MatchTogether;
using SteamMatchTogether;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.Match
{
    class MultiMatch : BaseMod

    {


        //// ========== 可选：监控 Lobby 进入 ==========
        //[HarmonyPatch(typeof(MainManager), "Update")]
        //public static class OnLobbyEnterPatch
        //{
          
        //    static bool Prefix()
        //    {
        //      //  CommonCanChangeData.Instance.UseVirtualCtrl = true;

        //        return true;
        //    }
        //}

        //[HarmonyPatch(typeof(MainManager), "HaveGMLimit")]
        //public static class HaveGMLimit
        //{

        //    static bool Prefix(ref bool __result )
        //    {
        //        __result = true;

        //        return false;
        //    }
        //}

        //[HarmonyPatch(typeof(LimitManager), "HaveGMLimit")]
        //public static class HaveGMLimitLimitManager
        //{

        //    static bool Prefix(ref bool __result)
        //    {
        //        __result = true;

        //        return false;
        //    }
        //}

        //[HarmonyPatch(typeof(LimitManager), "HaveLimit")]
        //public static class HaveLimitLimitManager
        //{

        //    static bool Prefix(string str,ref bool __result)
        //    {
                
        //        __result = true;

        //        return false;
        //    }
        //}


        //[HarmonyPatch(typeof(GMManager), "DestoryGMBtn")]
        //public static class DestoryGMBtn
        //{

        //    static bool Prefix()
        //    {

        //        return false;
        //    }
        //}
    }
}
