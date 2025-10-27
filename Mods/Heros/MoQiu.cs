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


            Text moqiuWallRadiusTitle = UIFactory.CreateLabel(row, "moqiuWallRadiusTitle", "墨秋墙大小倍率: " + HeroConfig.moqiuWallRadius.Value.ToString());
            GameObject moqiuWallRadiusSliderObj = UIFactory.CreateSlider(row, "moqiuWallRadiusSlider", out Slider moqiuWallRadiusSlider);
            UIFactory.SetLayoutElement(moqiuWallRadiusTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(moqiuWallRadiusSliderObj, minHeight: 25, minWidth: 180);
            moqiuWallRadiusSlider.value = HeroConfig.moqiuWallRadius.Value;
            moqiuWallRadiusSlider.minValue = 1f;
            moqiuWallRadiusSlider.maxValue = 10f;
            moqiuWallRadiusSlider.onValueChanged.AddListener((float val) => {
                HeroConfig.moqiuWallRadius.Value = val;
                moqiuWallRadiusTitle.text = "墨秋墙大小倍率: " + val.ToString("0.00");
            });


        }



        [HarmonyPatch(typeof(WallSummonCartoon), "EnableCtrl")]
        public class WallSummonCartoonAOE
        {
            public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 showstart, Vector3 end, Vector3 scale, int pierce, int summon, float distance, float speed, int livetime, GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ENEMY, UnityEngine.Object effect = null, bool ignoreStatic = false)
            {
                if (HeroConfig.moqiuUp.Value)
                {
                    scale = new UnityEngine.Vector3(scale.x * HeroConfig.moqiuWallRadius.Value, scale.y * HeroConfig.moqiuWallRadius.Value, scale.z * HeroConfig.moqiuWallRadius.Value);
                    distance = AttributeConfig.attDis.Value;
                    pierce = 9999;
                    ignoreStatic = true;
                }
                return true;
            }
        }



    }
}
