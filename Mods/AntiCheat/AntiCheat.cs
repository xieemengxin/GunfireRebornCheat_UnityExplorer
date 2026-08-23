using BepInEx;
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
           
                return false;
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






        static int _seq;
        static string _outDir;
        static int _calls;
        static string OutDir
        {
            get
            {
                if (_outDir == null)
                    _outDir = Path.Combine(Paths.PluginPath, "gugu-dev-GuGuMod", "Hotfix");
                return _outDir;
            }
        }
        /// 每次写之前都建一遍，CreateDirectory 是幂等的，比依赖 Load() 里建一次可靠
        static string Dir(string sub)
        {
            string p = sub == null ? OutDir : Path.Combine(OutDir, sub);
            Directory.CreateDirectory(p);
            return p;
        }

        // 用 __args 拿参数，绕开 Il2CppSystem.String / string 的类型匹配问题
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameLogic.EngineLogicLink), nameof(GameLogic.EngineLogicLink.CallPyFunc))]
        static void Dump(object[] __args)
        {
            try
            {
                string func = __args != null && __args.Length > 0 ? __args[0]?.ToString() ?? "" : "";
                string packet = __args != null && __args.Length > 1 ? __args[1]?.ToString() ?? "" : "";

                // 前 20 次无条件打到控制台，先确认钩子到底有没有进来
                if (++_calls <= 20)
                    BepInPluginLoader.Log.LogInfo($"[CallPyFunc #{_calls}] {func}  len={packet.Length}");

                Handle(func, packet);
            }
            catch (System.Exception e)
            {
                BepInPluginLoader.Log.LogError("dump 失败: " + e);   // 把完整异常打出来，别只看一行
            }
        }
        static void Handle(string func, string packet)
        {
            // 先把每一次调用都记一笔，这样能看清到底有哪些通道在被用
            string stamp = System.DateTime.Now.ToString("HHmmss_fff");
            string line = $"[{stamp}] {func}  len={packet.Length}";
            File.AppendAllText(Path.Combine(OutDir, "calls.log"), line + "\n", Encoding.UTF8);

            // 只有代码下发通道才落盘，其余的调用量太大
            bool isByteCode = func.EndsWith("UpdateLogicScriptByteCode", System.StringComparison.Ordinal);
            bool isSource = func.EndsWith("UpdateLogicScript", System.StringComparison.Ordinal);
            bool isEncrypted = func.EndsWith("UpdateLogicEncryptScript", System.StringComparison.Ordinal);
            bool isPyExtend = func.IndexOf("pyextend", System.StringComparison.OrdinalIgnoreCase) >= 0;

            if (!isByteCode && !isSource && !isEncrypted && !isPyExtend) return;

            int n = ++_seq;
            BepInPluginLoader.Log.LogWarning($"抓到代码下发 #{n}: {func}  ({packet.Length} 字符)");

            // 原始 packet 一律留一份，解析逻辑万一有偏差还能回头看
            File.WriteAllText(
                Path.Combine(OutDir, "raw", $"{stamp}_{n}_{Safe(func)}.json"),
                packet, Encoding.UTF8);

            // packet 是 JsonConvert.SerializeObject(List<string>)，即 ["...","..."]
            var items = ExtractJsonStrings(packet);
            if (items.Count == 0)
            {
                BepInPluginLoader.Log.LogWarning("  packet 里没解出字符串，只留了 raw");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                string item = items[i];
                string tag = $"{stamp}_{n}_{i}";

                if (isSource)
                {
                    // 明文源码通道，直接就是 py
                    File.WriteAllText(Path.Combine(OutDir, "source", tag + ".py"), item, Encoding.UTF8);
                    BepInPluginLoader.Log.LogWarning("  -> source/" + tag + ".py");
                    continue;
                }

                byte[] blob;
                try { blob = System.Convert.FromBase64String(item.Trim()); }
                catch
                {
                    File.WriteAllText(Path.Combine(OutDir, "source", tag + ".txt"), item, Encoding.UTF8);
                    BepInPluginLoader.Log.LogWarning("  不是 base64，按文本存 source/" + tag + ".txt");
                    continue;
                }

                if (isEncrypted)
                {
                    // DES-CBC/PKCS5 密文，交给 tools/decode_hotfix.py
                    File.WriteAllBytes(Path.Combine(OutDir, "encrypted", tag + ".des"), blob);
                    BepInPluginLoader.Log.LogWarning("  -> encrypted/" + tag + ".des（用 decode_hotfix.py 解）");
                    continue;
                }

                // 字节码通道：blob 就是 marshal.dumps(code) 的结果，
                // 补 12 字节 Python 3.6 pyc 头（magic 3379 + mtime + size）就能喂给 pycdc
                byte[] pyc = new byte[12 + blob.Length];
                pyc[0] = 0x33; pyc[1] = 0x0D; pyc[2] = 0x0D; pyc[3] = 0x0A;
                System.Buffer.BlockCopy(blob, 0, pyc, 12, blob.Length);
                File.WriteAllBytes(Path.Combine(OutDir, "bytecode", tag + ".pyc"), pyc);
                BepInPluginLoader.Log.LogWarning($"  -> bytecode/{tag}.pyc（{blob.Length} 字节，marshal 首字节 0x{blob[0]:X2}）");
            }
        }

        /// 从 ["a","b"] 里抠出字符串。不引 Newtonsoft，手扫足够且不会因依赖问题挂掉。
        static List<string> ExtractJsonStrings(string s)
        {
            var outList = new List<string>();
            var sb = new StringBuilder();
            bool inStr = false, esc = false;
            foreach (char c in s)
            {
                if (!inStr)
                {
                    if (c == '"') { inStr = true; sb.Clear(); }
                    continue;
                }
                if (esc)
                {
                    switch (c)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        default: sb.Append(c); break;
                    }
                    esc = false;
                    continue;
                }
                if (c == '\\') { esc = true; continue; }
                if (c == '"') { inStr = false; outList.Add(sb.ToString()); continue; }
                sb.Append(c);
            }
            return outList;
        }

        static string Safe(string s)
        {
            var sb = new StringBuilder();
            foreach (char c in s) sb.Append(char.IsLetterOrDigit(c) ? c : '_');
            return sb.ToString();
        }
    }
}
