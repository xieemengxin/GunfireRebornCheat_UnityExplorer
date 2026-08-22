using DataHelper;
using DYPublic;
using DYPublic.Duonet;
using DYPublic.DYNet;
using DYPublic.Supportmgr;
using DYPublic.ZMPush;
using EPUnity64Lib;
using Game;
using GameWorkDllNS;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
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




        [HarmonyPatch(typeof(s2cnetwar), "C2GSImmortalFunc")]
        class C2GSImmortalFuncEscape
        {
            public static bool Prefix(ref int iImmortal)
            {
                BepInPluginLoader.Log.LogWarning($"-----C2GSImmortalFunc 上报作弊，已截断------");
                iImmortal = 0;
                return true;
            }
        }
        [HarmonyPatch(typeof(s2cnetwar), "GS2CConfirmFunc")]
        class GS2CConfirmFuncEscape
        {
            public static bool Prefix(s2cnetwar_GS2CConfirmFuncClass data)
            {
                BepInPluginLoader.Log.LogWarning($"-----GS2CConfirmFunc 上报作弊，已截断------");
           
                return true;
            }
        }
        [HarmonyPatch(typeof(SecurityManager), "ClientRecord")]
        class ClientRecordEscape
        {
            public static bool Prefix(string log)
            {
                BepInPluginLoader.Log.LogWarning($"-----ClientRecord 记录作弊，{log} 已截断------");
                return false;
            }
        }
        [HarmonyPatch(typeof(SFLoginManager), "ClientFuncRecord")]
        class SFLoginManagerEscapeClientFuncRecord
        {
            public static bool Prefix(string log)
            {
                BepInPluginLoader.Log.LogWarning($"----- ClientFuncRecord    {log} 截断------");

                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "ClientFunc")]
        class SFLoginManagerEscapeClientFunc
        {
            public static bool Prefix(string _courseName)
            {
                BepInPluginLoader.Log.LogWarning($"----- ClientFunc    {_courseName} 截断------");
                
                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "EPFuncCB")]
        class SFLoginManagerEscapeEPFuncCB
        {
            public static bool Prefix(int _code, string _msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- EPFuncCB    {_msg} 截断------");

                return false;
            }
        }
        [HarmonyPatch(typeof(SFLoginManager), "FSFunc")]
        class SFLoginManagerEscapeFSFunc
        {
            public static bool Prefix()
            {
                BepInPluginLoader.Log.LogWarning($"----- FSFunc    截断------");

                return false;
            }
        }
        [HarmonyPatch(typeof(SFLoginManager), "ClientRecordFunc")]
        class SFLoginManagerEscapeClientRecordFunc
        {
            public static bool Prefix(string _log)
            {
                BepInPluginLoader.Log.LogWarning($"----- ClientRecordFunc    {_log} 截断------");

                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "RecordToFileFunc")]
        class SFLoginManagerEscapeRecordToFileFunc
        {
            public static bool Prefix(IniFile fileData, string SectionName)
            {
                BepInPluginLoader.Log.LogWarning($"----- RecordToFileFunc    {SectionName} 截断------");

                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "ReportFunc")]
        class SFLoginManagerEscapeReportFunc
        {
            public static bool Prefix(string _report)
            {
                BepInPluginLoader.Log.LogWarning($"----- 收到举报    {_report} 截断------");

                return false;
            }
        }


        [HarmonyPatch(typeof(SFLoginManager), "InFuncTime")]
        class SFLoginManagerEscapeInFuncTime
        {
            public static bool Prefix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"----- InFuncTime 截断------");
                __result = false;
                return false;
            }
        }

  


        [HarmonyPatch(typeof(SFLoginManager), "IsFunc")]
        class SFLoginManagerEscapeIsFunc
        {
            public static bool Prefix(ref bool __result)
            {
                BepInPluginLoader.Log.LogWarning($"----- IsFunc 截断------");
                __result = false;
                return false;
            }
        }

        [HarmonyPatch(typeof(SFLoginManager), "LSFunc")]
        class SFLoginManagerEscapeLSFunc
        {
            public static bool Prefix(Il2CppSystem.Object sData)
            {
                string info = GameObjectExpand.ToJson(sData);
                BepInPluginLoader.Log.LogWarning($"----- LSFunc 截断:{info}------");
             
                return false;
            }
        }

        [HarmonyPatch(typeof(SecurityManager), "LSCheat")]
        class SecurityManagerEscapeLSFunc
        {
            public static bool Prefix(Il2CppSystem.Object sData)
            {
                BepInPluginLoader.Log.LogWarning($"----- LSCheat 截断------");

                return false;
            }
        }

        [HarmonyPatch(typeof(EPStableManager), "Init")]
        class EPStableManagerEscapeInit
        {
            public static bool Prefix(EPStableManager.EPStableCB _ep, EPStableManager.SCannerCB _sc)
            {
                BepInPluginLoader.Log.LogWarning($"----- EPStableManager Init 截断------");
                return false;
            }
        }

        [HarmonyPatch(typeof(ZMInfoPush), "PushCheatInfo")]
        class ZMInfoPushPushCheatInfo
        {
            public static bool Prefix(string _msg)
            {
                BepInPluginLoader.Log.LogWarning($"----- PushCheatInfo 截断 {_msg} ------");
                return false;
            }
        }


        [HarmonyPatch(typeof(ZMInfoPush), "SetCheaterSign")]
        class ZMInfoPushPushSetCheaterSign
        {
            public static bool Prefix()
            {
        
                BepInPluginLoader.Log.LogWarning($"-----SetCheaterSign 截断------");
                return false;
            }
        }

        [HarmonyPatch(typeof(lsnetclient), "OnServerCommand")]
        class lsnetClientOnServerCommand
        {
            public static bool Prefix(int cmd)
            {
                if (cmd == 167) {
                    BepInPluginLoader.Log.LogWarning($"----- [卡顿答辩协议] 截断------");
                    return false;
                }
                return true;
              
            }
        }

        [HarmonyPatch(typeof(SecurityManager), "InImmortalTime")]
        class SecurityManagerInImmortalTime
        {
            public static bool Prefix(IniFile fileData, string SectionName,ref bool __result)
            {
                __result = false;


                BepInPluginLoader.Log.LogWarning($"----- [immortal检测] 截断------");
                return false;
               

            }
        }
        [HarmonyPatch(typeof(SecurityManager), "RecordToFile")]
        class SecurityManagerRecordToFile
        {
            public static bool Prefix(IniFile fileData, string SectionName)
            {
           


                BepInPluginLoader.Log.LogWarning($"----- [RecordToFile检测] 截断------");
                return false;


            }
        }
        [HarmonyPatch(typeof(EPStableManager), "Init")]
        class EPStableManagerInit
        {
            public static bool Prefix(EPStableManager.EPStableCB _ep, EPStableManager.SCannerCB _sc)
            {



                BepInPluginLoader.Log.LogWarning($"----- [EPStableManager 初始化] 截断------");
                return false;


            }
        }
        [HarmonyPatch(typeof(EPStableManager), "AddConfig")]
        class EPStableManagerAddConfig
        {
            public static bool Prefix(string _config)
            {



                BepInPluginLoader.Log.LogWarning($"----- [EPStableManager AddConfig] 截断 {_config}------");
                return false;


            }
        }
        [HarmonyPatch(typeof(EPStableManager), "AddScanRule")]
        class EPStableManagerAddScanRule
        {
            public static bool Prefix(string _rulename, string _condition)
            {

                BepInPluginLoader.Log.LogWarning($"----- [EPStableManager 添加规则] 截断{_rulename} : {_condition}------");
                return false;


            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "Init")]
        class GameWorkNewInit
        {
            public static bool Prefix(ref bool __result)
            {

                __result = true;


                BepInPluginLoader.Log.LogWarning($"----- [GameWorkNew__Init 初始化] 截断------");
                return false;


            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "Update")]
        class GameWorkNewUpdate
        {
            public static bool Prefix()
            {
                return false;


            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "OnEPStableCB")]
        class GameWorkNewOnEPStableCB
        {
            public static bool Prefix(int _code, string _msg)
            {
                return false;


            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "OnScannerCB")]
        class GameWorkNewOnScannerCB
        {
            public static bool Prefix(string msg)
            {
                return false;


            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "UpdateRuleToDict")]
        class GameWorkNewUpdateRuleToDict
        {
            public static bool Prefix(string _rulename, string _condition, int _punish, int _push, int _source)
            {
                return false;
            }
        }
        [HarmonyPatch(typeof(GameWorkNew), "AddOneScanRule")]
        class GameWorkNewAddOneScanRule
        {
            public static bool Prefix(string _rulename, string _condition, int _punish, int _push, int _source)
            {
                return false;
            }
        }
        [HarmonyPatch(typeof(EPStableLib), "SetCallback")]
        class EPStableLibSetCallback
        {
            public static bool Prefix(Il2CppSystem.IntPtr pfcallback)
            {
                return false;
            }
        }
        [HarmonyPatch(typeof(EPStableLib), "SetEPCallback")]
        class EPStableLibAddOneScanRule
        {
            public static bool Prefix(EPStableLib.CmdNodeCB _cmdcb)
            {
                return false;
            }
        }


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
            {  // 这个傻逼函数会导致卡顿，不知道哪里下发的
               // BepInPluginLoader.Log.LogWarning("GameManager");
                if (__instance != null)
                    __instance.startgame = false;

                return true;
            }
        }


        // ---------- ① 取日志：独立函数，直接截断 ----------
        [HarmonyPrefix]
        [HarmonyPatch(typeof(LSManagerNS.netlsconnect), "S2CSendAppointLogFileNew")]
        static bool BlockLogUpload()
        {
            BepInPluginLoader.Log.LogWarning("拦下 S2CSendAppointLogFileNew（服务器索要本地日志）");
            return false;                      // 跳过原方法
        }
        // ① 偷看子命令，拦 2(杀进程) / 9(取日志)，其余原样放行
        // 原型：static void LS2CSystem(NetFunc.basenet netobj)   ← 静态，参数名 netobj
        [HarmonyPrefix]
        [HarmonyPatch(typeof(LSManagerNS.netlsconnect), nameof(LSManagerNS.netlsconnect.LS2CSystem))]
        static bool FilterLS2CSystem(NetFunc.basenet netobj)
        {
            if (netobj == null) return true;

            Il2CppStructArray<byte> raw = netobj.GetPacketData();
            if (raw == null) return true;               // 拿不到包就别动游标

            int cmd = netobj.UnpackInt(1);
            netobj.SetPacketDataForUnpack(raw, 0, 0);   // 游标归零，原方法照常从头读

            switch (cmd)
            {
                case 2:
                    BepInPluginLoader.Log.LogWarning("拦下 LS2CSystem cmd=2 (KILLGAMECHECKWORD)");
                    return false;
                case 9:
                    BepInPluginLoader.Log.LogWarning("拦下 LS2CSystem cmd=9 (远程调取本地日志)");
                    return false;
                default:
                    return true;
            }
        }

        // ② 惩罚触发器 —— 字段在 NetFunc.lsnetclient 上，不是 netlsconnect
        [HarmonyPostfix]
        [HarmonyPatch(typeof(NetFunc.lsnetclient), MethodType.Constructor)]
        static void DisablePunishTrigger(NetFunc.lsnetclient __instance)
        {
            __instance.MainProtoNo = -1;   // cmd 永不等于它 → 直接跳到正常分发，167 的 lsfight 不受影响
            BepInPluginLoader.Log.LogInfo("已禁用 OnMainProtoNo 触发器");
        }
    }
}
