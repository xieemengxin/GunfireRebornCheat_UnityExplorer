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
{
    class Li : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 112;

        private static string CareerName = "璃";



        public Li()
        {
            HeroId = CareerID;
            HeroConfig.heroContentPanels.Add(HeroId, this);
        }
        public void ConstructHeroPanel()
        {
            contentPanel = HeroPanel.heroContentPanels.GetValueOrDefault(HeroId);
            if (contentPanel == null)
                return;

            // 先清除现有内容
            foreach (Transform child in contentPanel.transform)
            {
                GameObject.Destroy(child.gameObject);
            }


            GameObject row = UIFactory.CreateUIObject("Row", contentPanel);
            UIFactory.SetLayoutElement(row, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row, false, false, true, true, 5, 2, 2, 2, 2);

            GameObject liUpObj = UIFactory.CreateToggle(row, "liUpToggle", out Toggle liUpToggle, out Text liUpToggleText);
            UIFactory.SetLayoutElement(liUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            liUpToggleText.text = "强化开关";
            liUpToggle.isOn = HeroConfig.liUp.Value;
            HeroConfig.liUp.OnValueChanged += (bool val) => liUpToggle.isOn = val;
            liUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.liUp.Value = val;
            });

            Text liTip = UIFactory.CreateLabel(row, "cardNumTitle", "Q自带火雨" );
            UIFactory.SetLayoutElement(liTip.gameObject, minHeight: 25, minWidth: 85);

            GameObject liEnergyObj = UIFactory.CreateToggle(row, "liEnergyToggle", out Toggle liEnergyToggle, out Text liEnergyToggleText);
            UIFactory.SetLayoutElement(liEnergyObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            liEnergyToggleText.text = "永远满E";
            liEnergyToggle.isOn = HeroConfig.liEnergy.Value;
            HeroConfig.liEnergy.OnValueChanged += (bool val) => liEnergyToggle.isOn = val;
            liEnergyToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.liEnergy.Value = val;
            });



        }



        
    }
}
