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
    class MoQiu : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 117;

        private static string CareerName = "墨秋";



        public MoQiu()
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

            GameObject moqiuUpObj = UIFactory.CreateToggle(row, "moqiuUpToggle", out Toggle moqiuUpToggle, out Text moqiuUpToggleText);
            UIFactory.SetLayoutElement(moqiuUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            moqiuUpToggleText.text = "强化开关";
            moqiuUpToggle.isOn = HeroConfig.moqiuUp.Value;
            HeroConfig.moqiuUp.OnValueChanged += (bool val) => moqiuUpToggle.isOn = val;
            moqiuUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.moqiuUp.Value = val;
            });

            



        }



        
    }
}
