using GuGuMod.UI;
using GuGuMod.UI.Panels;
using HeroCameraName;
using Il2CppSystem.Collections.Generic;
using StandaloneWorks;
using SteamHome;
using UniverseLib.UI;


namespace GuGuMod.Mods.GMPro
{
    class GMPro:BaseMod
    {
        void FixedUpdate() {

            ulong SteamIDForPid = SteamHomeTeamManager.Instance.GetSteamIDForPid(NewPlayerManager.GetPlayerIDByHero(HeroCameraManager.HeroID));
            bool isCap = SteamHomeTeamManager.Instance.WarMaster == SteamIDForPid;
   
           // BepInPluginLoader.Log.LogWarning($" 是否队长：{isCap}");

            GMProPanel gMProPanel = UIManager.GetPanel<GMProPanel>(UIManager.Panels.GMPro);

            gMProPanel.isMaster = isCap;
            gMProPanel.masterLabel.text = isCap ? "你是队长" : "你不是队长";
            gMProPanel.masterLabel.color = isCap ? UnityEngine.Color.green : UnityEngine.Color.red;

            System.Collections.Generic.List<UserEnrty> userEnrties = new System.Collections.Generic.List<UserEnrty>();
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerTeamerDict)
            {
                userEnrties.Add(new UserEnrty { ID = keyValuePair.Value.playerProp.ObjectID.ToString(), Name = keyValuePair.Value.playerProp.Name });
            }


            gMProPanel.ClearAllEntries();
            gMProPanel.AddEntryList(userEnrties);
            gMProPanel.RefreshUI();
        }
    }
}
