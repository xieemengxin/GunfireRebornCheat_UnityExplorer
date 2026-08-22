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

      
    
    }
}
