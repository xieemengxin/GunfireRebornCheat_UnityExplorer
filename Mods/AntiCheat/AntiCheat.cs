using DataHelper;
using DYPublic.Duonet;
using DYPublic.DYNet;
using DYPublic.ZMPush;
using Game;
using GameWorkDllNS;
using HarmonyLib;
using Il2CppSystem;
using NetFunc;
using Newtonsoft.Json;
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

        [HarmonyPatch(typeof(SecurityManager), "EPStableCB")]
        class EPStableCBEscape
        {
            static bool Prefix(int _code, string _msg)
            {
                BepInPluginLoader.Log.LogWarning($" code {_code} -- message {_msg}");
                return false;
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
            static bool Prefix(Il2CppSystem.Action<int, string> _EPAction, Il2CppSystem.Action<string, int, int> _SCAction)
            {

                return false;
            }
        }

        [HarmonyPatch(typeof(GameWorkNew), "Init")]
        class GameWorkNewInit
        {
            static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "Update")]
        class GameWorkNewUpdate
        {
            static bool Prefix()
            {
              //  BepInPluginLoader.Log.LogWarning($"----- GameWorkNew  Update 截断------");
                return false;
            }
        }

        [HarmonyPatch(typeof(GameWorkNew), "OnEPStableCB")]
        class GameWorkNewOnEPStableCB
        {
            static bool Prefix(int _code, string _msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- GameWorkNew  OnEPStableCB{_code} {_msg} 截断------");
                return false;
            }
        }

        [HarmonyPatch(typeof(lsopenui), "LS2CFixedPythonCode")]
        class lsopenuiFixPython
        {
            static bool Prefix(lsopenui_LS2CFixedPythonCodeClass data)
            {
                BepInPluginLoader.Log.LogWarning($"----- GameWorkNew  LS2CFixedPythonCode{JsonConvert.SerializeObject(data.lstCode)}  截断------");
                return false;
            }
        }
        [HarmonyPatch(typeof(lsopenui), "LS2CFixedPythonEncryptCode")]
        class lsopenuiLS2CFixedPythonEncryptCode
        {
            static bool Prefix(lsopenui_LS2CFixedPythonEncryptCodeClass data)
            {
                BepInPluginLoader.Log.LogWarning($"----- GameWorkNew  LS2CFixedPythonEncryptCode{JsonConvert.SerializeObject(data.lstCode)}  截断------");
                return false;
            }
        }


        [HarmonyPatch(typeof(GameWorkNew), "OnScannerCB")]
        class GameWorkNewOnScannerCB
        {
            static bool Prefix(string msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- GameWorkNew  OnScannerCB {msg} 截断------");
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
            static bool Prefix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"----- InFuncTime 截断------");
                __result = false;
                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "EPFuncCB")]
        class SFLoginManagerEscapeEPFuncCB
        {
            static bool Prefix(int _code, string _msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- EPFuncCB 截断 {_code}, {_msg}------");
                return false;
            }
        }



        [HarmonyPatch(typeof(SFLoginManager), "IsFunc")]
        class SFLoginManagerEscapeIsFunc
        {
            static bool Prefix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"----- IsFunc 截断------");
                __result = false;
                return false;
            }
        }




        [HarmonyPatch(typeof(SFLoginManager), "LSFunc")]
        class SFLoginManagerEscapeLSFunc
        {
            static bool Prefix(Il2CppSystem.Object sData)
            {
                BepInPluginLoader.Log.LogWarning($"----- LSFunc 截断 {GameObjectExpand.ToJson(sData)}------");
                return false;
            }
        }

        [HarmonyPatch(typeof(lscheat), "LS2CAddRule")]
        class lscheatEscapeLS2CAddRule
        {
            static bool Prefix(lscheat_LS2CAddRuleClass data)
            {
                BepInPluginLoader.Log.LogWarning($"----- LS2CAddRule 截断 {GameObjectExpand.ToJson(data)}------");
                return false;
            }
        }


        [HarmonyPatch(typeof(SFLoginManager), "ServerFunc")]
        class SFLoginManagerEscapeServerFunc
        {
            static bool Prefix(string reason, int punishTime, int startTime)
            {
                BepInPluginLoader.Log.LogWarning($"----- 作弊同步 截断 {reason} {punishTime}  {startTime}------");
                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "ClientFunc")]
        class SFLoginManagerEscapeClientFunc
        {
            static bool Prefix(string _courseName)
            {
                BepInPluginLoader.Log.LogWarning($"----- ClientFunc 截断 {_courseName} ------");
                return false;
            }
        }
        [HarmonyPatch(typeof(SFLoginManager), "ReportFunc")]
        class SFLoginManagerEscapeReportFunc
        {
            static bool Prefix(string _report)
            {
                BepInPluginLoader.Log.LogWarning($"----- ReportFunc 截断 {_report} ------");
                return false;
            }
        }
        [HarmonyPatch(typeof(ZMInfoPush), "PushCheatInfo")]
        class ZMInfoPushPushCheatInfo
        {
            static bool Prefix(string _msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- PushCheatInfo 截断 {_msg} ------");
                return false;
            }
        }


        // 导致卡顿的傻逼代码 
        [HarmonyPatch(typeof(CodeShield), "SetCodeShieldActive")]
        class LS2CCodeShieldHiJack
        {
            static bool Prefix(CodeShieldType codeShieldType, bool IsShield)
            {
                if (codeShieldType == CodeShieldType.GreyCtrl)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        //[HarmonyPatch(typeof(Duonet), "GetReceiveProtoInfo")]
        //class GetReceiveProtoInfoHiJack
        //{
        //    static bool Prefix(uint protoNos, string linkname, ref DuonetData.ProtoInfo __result)
        //    {
        //        if (protoNos == 167)
        //        {
        //            return false;
        //        }
        //        else
        //        {
        //            return true;
        //        }
        //    }
        //}


        //[HarmonyPatch]
        //class DuoNetHiJack
        //{
        //    // 手动指定目标方法
        //    static MethodBase TargetMethod()
        //    {
        //        // 获取泛型方法定义
        //        var duonetType = typeof(DYPublic.Duonet.Duonet);
        //        var genericMethod = duonetType.GetMethod("Receive",
        //            BindingFlags.Public | BindingFlags.Static,
        //            null,
        //            new System.Type[] { typeof(int), typeof(string), System.Type.MakeGenericMethodParameter(0) },
        //            null);

        //        // 构造具体的泛型实例 Receive<basenet>
        //        return genericMethod.MakeGenericMethod(typeof(basenet));
        //    }

        //    public static void Postfix(int cmd, string linkname, basenet netobj)
        //    {
        //        BepInPluginLoader.Log.LogWarning("[清除大便]");
        //        GameManager.Instance.startgame = false;
               
        //    }
        //}


        [HarmonyPatch(typeof(ZMInfoPush), "Initinfo")]
        class ZMPushHijack
        {
            public static bool Prefix(string _msg)
            {
                if (_msg != null && _msg.Contains("busy"))
                {
                    BepInPluginLoader.Log.LogWarning("【拒绝上报】");
                    return false;
                }

                return true;
            }
        }

        [HarmonyPatch(typeof(GameManager), "Update")]
        class Fuck
        {
            public static bool Prefix(ref GameManager __instance)
            {
                __instance.startgame = false;

                return true;
            }
        }

    }
}
