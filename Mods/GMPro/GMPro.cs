using GuGuMod.UI;
using GuGuMod.UI.Panels;
using Il2CppSystem.Collections.Generic;


namespace GuGuMod.Mods.GMPro
{
    class GMPro:BaseMod
    {
        void FixedUpdate() {
            GMProPanel gMProPanel = UIManager.GetPanel<GMProPanel>(UIManager.Panels.GMPro);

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
