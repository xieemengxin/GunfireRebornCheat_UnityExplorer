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
    class YoYo : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 119;

        private static string CareerName = "呦呦";
        public YoYo()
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

            GameObject row1 = UIFactory.CreateUIObject("OptionsRow", contentPanel);
            UIFactory.SetLayoutElement(row1, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row1, false, false, true, true, 5, 2, 2, 2, 2);



        }
    }


    // 植物普工范围
    [HarmonyPatch(typeof(CArgBase), "CheckSkillRandomInRange")]
    public class PlantRadius
    {

        public static bool Prefix(CSkillBase skill, int min, int max)
        {
            min = int.MinValue;
            max = int.MaxValue;

            return true;
        }
    }

}
