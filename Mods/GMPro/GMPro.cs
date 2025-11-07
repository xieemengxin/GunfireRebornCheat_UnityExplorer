using System;
using System.Linq;
using GuGuMod.UI;
using GuGuMod.UI.Panels;
using HeroCameraName;
using Il2CppSystem.Collections.Generic;
using StandaloneWorks;
using SteamHome;
using UniverseLib.UI;

namespace GuGuMod.Mods.GMPro
{
    class GMPro : BaseMod
    {
        private static bool isSteam = true;
        private static bool isChecked = false;

        void FixedUpdate()
        {
            try
            {
                if (!isSteam)
                    return;

                // 只检查一次
                if (!isChecked)
                {
                    isChecked = true; 
                    if (!CheckSteamManagerExists())
                    {
                        BepInPluginLoader.Log.LogWarning("SteamHomeTeamManager 类不存在，跳过队长检查");
                        isSteam = false;
                        return;
                    }
                }

                // 调用包含 SteamHomeTeamManager 的独立方法
                UpdateTeamInfo();
            }
            catch (TypeLoadException)
            {
                BepInPluginLoader.Log.LogWarning("SteamHomeTeamManager 加载失败，可能是单机版");
                isSteam = false;
            }
            catch (Exception e)
            {
                BepInPluginLoader.Log.LogError($"队长检查出错：{e.Message}\n{e.StackTrace}");
            }
        }

        // 检查类型是否存在
        public static bool CheckSteamManagerExists()
        {
            try
            {
                // 方法1：通过完整类型名检查
                Type type = Type.GetType("SteamHome.SteamHomeTeamManager");
                if (type != null) return true;

                // 方法2：遍历已加载的程序集查找（更可靠）
                return AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(a =>
                    {
                        try { return a.GetTypes(); }
                        catch { return new Type[0]; }
                    })
                    .Any(t => t.Name == "SteamHomeTeamManager");
            }
            catch
            {
                return false;
            }
        }

        // 将直接使用 SteamHomeTeamManager 的代码放到单独的方法
        private void UpdateTeamInfo()
        {
            ulong SteamIDForPid = SteamHomeTeamManager.Instance.GetSteamIDForPid(
                NewPlayerManager.GetPlayerIDByHero(HeroCameraManager.HeroID));
            bool isCap = SteamHomeTeamManager.Instance.WarMaster == SteamIDForPid;

            GMProPanel gMProPanel = UIManager.GetPanel<GMProPanel>(UIManager.Panels.GMPro);
            gMProPanel.isMaster = isCap;
            gMProPanel.masterLabel.text = isCap ? "你是队长" : "你不是队长";
            gMProPanel.masterLabel.color = isCap ? UnityEngine.Color.green : UnityEngine.Color.red;

            System.Collections.Generic.List<UserEnrty> userEnrties = new System.Collections.Generic.List<UserEnrty>();
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerTeamerDict)
            {
                userEnrties.Add(new UserEnrty
                {
                    ID = keyValuePair.Value.playerProp.ObjectID.ToString(),
                    Name = keyValuePair.Value.playerProp.Name
                });
            }
            gMProPanel.ClearAllEntries();
            gMProPanel.AddEntryList(userEnrties);
            gMProPanel.RefreshUI();
        }
    }
}