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
    class Monkey : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 110;

        private static string CareerName = "行者";
        public Monkey()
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

            GameObject monkeyUpObj = UIFactory.CreateToggle(row1, "monkeyUpToggle", out Toggle monkeyUpToggle, out Text monkeyUpToggleText);
            UIFactory.SetLayoutElement(monkeyUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            monkeyUpToggleText.text = "猴子增强";
            monkeyUpToggle.isOn = HeroConfig.monkeyUp.Value;
            monkeyUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.monkeyUp.Value = val;
            });
            HeroConfig.monkeyUp.OnValueChanged += (bool val) => monkeyUpToggle.isOn = val;


            GameObject row2 = UIFactory.CreateUIObject("OptionsRow", contentPanel);
            UIFactory.SetLayoutElement(row2, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row2, false, false, true, true, 5, 2, 2, 2, 2);

            Text monkeySpreadNumTitle = UIFactory.CreateLabel(row2, "monkeySpreadNumTitle", "Q/E目标数(超过天赋没伤害): " + HeroConfig.monkeySpreadNum.Value.ToString("0"));
            GameObject monkeySpreadNumSliderObj = UIFactory.CreateSlider(row2, "monkeySpreadNumSlider", out Slider monkeySpreadNumSlider);
            UIFactory.SetLayoutElement(monkeySpreadNumTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(monkeySpreadNumSliderObj, minHeight: 25, minWidth: 180);
            monkeySpreadNumSlider.value = HeroConfig.monkeySpreadNum.Value;
            monkeySpreadNumSlider.minValue = 1;
            monkeySpreadNumSlider.maxValue = 50;
            monkeySpreadNumSlider.onValueChanged.AddListener((float val) => {
                HeroConfig.monkeySpreadNum.Value = (int)val;
                monkeySpreadNumTitle.text = "Q/E目标数(超过天赋没伤害): " + val.ToString("0");
            });


            Text monkeyRepeatNumTitle = UIFactory.CreateLabel(row2, "monkeyRepeatNumTitle", "E单目标重复次数: " + HeroConfig.monkeyRepeatNum.Value.ToString("0"));
            GameObject monkeyRepeatNumSliderObj = UIFactory.CreateSlider(row2, "monkeyRepeatNumSlider", out Slider monkeyRepeatNumSlider);
            UIFactory.SetLayoutElement(monkeyRepeatNumTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(monkeyRepeatNumSliderObj, minHeight: 25, minWidth: 180);
            monkeyRepeatNumSlider.value = HeroConfig.monkeyRepeatNum.Value;
            monkeyRepeatNumSlider.minValue = 1;
            monkeyRepeatNumSlider.maxValue = 50;
            monkeyRepeatNumSlider.onValueChanged.AddListener((float val) => {
                HeroConfig.monkeyRepeatNum.Value = (int)val;
                monkeyRepeatNumTitle.text = "E单目标重复次数: " + val.ToString("0");
            });


        }

        /**---------------------------------------------------------------------------------------------------------------------------------**/
        /**---------------------------------------------------------------------------------------------------------------------------------**/


        //打击次数
        [HarmonyPatch(typeof(CArgBase), "GetSmashTimes")]
        public class GetSmashTimes
        {

            public static bool Prefix(CSkillBase skill, ref int __result)
            {
                if (HeroConfig.monkeyUp.Value) { 
                    __result = HeroConfig.monkeySpreadNum.Value;
                    return false;
                }
                
                return true;

            }
        }

        //直接改动画
        [HarmonyPatch(typeof(RangeSpreadCartoon), "EnableCtrl")]
        public class RangeSpreadCartoonEnableCtrl
        {

            public static bool Prefix(CSkillBase skill, Vector3 start, int playerID, int spreadNums, int spreadRepeat, float spreadRadius, float spreadTime, UnityEngine.Object trailEffect, UnityEngine.Object preEffect, float flyRatio, float forwardRatio, float offsetF, UnityEngine.Object spark, UnityEngine.Object tailGas)
            {
                if (HeroConfig.monkeyUp.Value)
                {
                    spreadNums = HeroConfig.monkeySpreadNum.Value;
                    spreadRepeat = HeroConfig.monkeyRepeatNum.Value;

                }
                if (AttributeConfig.radiusUp.Value) { 
                    spreadRadius = AttributeConfig.radius.Value;
                }

                return true;

            }
        }
        /**
         猴子E集火
         */
        [HarmonyPatch(typeof(CActionBase), "IgnoreCurVictimOnceAfterHit")]
        public class MonkeyHitOne
        {

            public static bool Prefix(CSkillBase skill)
            {
                if (HeroConfig.monkeyUp.Value)
                {
                    return false;

                }
               

                return true;

            }
        }


        [HarmonyPatch(typeof(RangeSpreadCartoon), "EnableShow")]
        public class RangeSpreadCartoonEnableShow
        {

            public static bool Prefix(CSkillBase skill, Vector3 start, int playerID, int spreadNums, int spreadRepeat, float spreadRadius, float spreadTime, UnityEngine.Object trailEffect, UnityEngine.Object preEffect, float flyRatio, float forwardRatio, float offsetF, UnityEngine.Object spark, UnityEngine.Object tailGas)
            {
                if (HeroConfig.monkeyUp.Value)
                {
                    spreadNums = HeroConfig.monkeySpreadNum.Value;
                    spreadRepeat = HeroConfig.monkeyRepeatNum.Value;

                }
                if (AttributeConfig.radiusUp.Value)
                {
                    spreadRadius = AttributeConfig.radius.Value;
                }

                return true;

            }
        }


    }
}
