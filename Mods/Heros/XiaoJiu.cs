using DataHelper;
using GuGuMod.Mods.configs;
using GuGuMod.UI.Panels;
using HarmonyLib;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI;

namespace GuGuMod.Mods.Heros
{   /**
     小玖以及机器人增强
     */
    class XiaoJiu :BaseMod,IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 114;

        private static string CareerName = "小玖";
        public XiaoJiu() {
            HeroId = CareerID;
            HeroConfig.heroContentPanels.Add(HeroId, this);
        }
        public void ConstructHeroPanel() { 
            contentPanel = HeroPanel.heroContentPanels.GetValueOrDefault(HeroId);
            if (contentPanel == null)
                return;

            // 先清除现有内容
            foreach (Transform child in contentPanel.transform)
            {
                GameObject.Destroy(child.gameObject);
            }

            GameObject row1 = UIFactory.CreateUIObject("OptionsRow", contentPanel);
            UIFactory.SetLayoutElement(row1, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row1, false, false, true, true, 5, 2, 2, 2, 2);

            //导弹连发
            GameObject missleNoCdObj = UIFactory.CreateToggle(row1, "missleNoCdToggle", out Toggle missleNoCdToggle, out Text missleNoCdToggleText);
            UIFactory.SetLayoutElement(missleNoCdObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            missleNoCdToggleText.text = "导弹连发";
            missleNoCdToggle.isOn = HeroConfig.xiaoJiu_Missel_nocd.Value;
            missleNoCdToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.xiaoJiu_Missel_nocd.Value = val;
            });
            HeroConfig.xiaoJiu_Missel_nocd.OnValueChanged += (bool val) => missleNoCdToggle.isOn = val;
            


        }

        /**---------------------------------------------------------------------------------------------------------------------------------**/
        /**---------------------------------------------------------------------------------------------------------------------------------**/


        [HarmonyPatch(typeof(CArgBase), "GetSummonOwnerTalentLevel")]
        public class ServantTalentUp
        {
          
            public static bool Prefix(CSkillBase skill, int iTalent, ref int __result)
            {
                if (HeroConfig.xiaoJiu_Missel_nocd.Value)
                {
                    talentdataclass talentData = DataHelper.TalentData.GetInstance().GetTalentData(iTalent);
                    __result = talentData.UpLevel + 1;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(PCServantProp_logic), "CheckTalent")]
        public class ServantTalentUp1
        {
            public static bool Prefix(ref bool __result)
            {
                if (HeroConfig.xiaoJiu_Missel_nocd.Value)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(ASMissileThrow), "UpdateInfo")]
        public class ASMissileThrowUpdateInfo
        {
            public static bool Prefix(ref ASMissileThrow __instance)
            {
                if (HeroConfig.xiaoJiu_Missel_nocd.Value)
                {
                    __instance.minPerformCD = 0f;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(ASMissileThrow), "OnDown")]
        public class robotQUp
        {
           
            public static bool Prefix(ref ASMissileThrow __instance)
            {
                if (HeroConfig.xiaoJiu_Missel_nocd.Value)
                {
                    __instance.minPerformCD = 0f;
                    __instance.PerformCD = 0f;
                }
                return true;
            }
        }
    }
}
