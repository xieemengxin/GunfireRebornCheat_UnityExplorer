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
using static Cinemachine.CinemachineOrbitalTransposer.HeadingTracker;

namespace GuGuMod.Mods.Heros
{   /**
     羚
     */
    class LineYue :BaseMod,IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 116;

        private static string CareerName = "凛";
        public LineYue() {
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

            //无条件斩杀
            GameObject executeNoDemandObj = UIFactory.CreateToggle(row1, "executeNoDemandToggle", out Toggle executeNoDemandToggle, out Text executeNoDemandToggleText);
            UIFactory.SetLayoutElement(executeNoDemandObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            executeNoDemandToggleText.text = "无条件斩杀";
            executeNoDemandToggle.isOn = HeroConfig.Ling_executeNoDemand.Value;
            executeNoDemandToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.Ling_executeNoDemand.Value = val;
            });
            HeroConfig.Ling_executeNoDemand.OnValueChanged += (bool val) => executeNoDemandToggle.isOn = val;

            //无条件命中弱点
            GameObject hitFlawNoDemandObj = UIFactory.CreateToggle(row1, "hitFlawNoDemandToggle", out Toggle hitFlawNoDemandToggle, out Text hitFlawNoDemandToggleText);
            UIFactory.SetLayoutElement(hitFlawNoDemandObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            hitFlawNoDemandToggleText.text = "永远命中破绽";
            hitFlawNoDemandToggle.isOn = HeroConfig.Ling_hitFlawNoDemand.Value;
            hitFlawNoDemandToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.Ling_hitFlawNoDemand.Value = val;
            });
            HeroConfig.Ling_hitFlawNoDemand.OnValueChanged += (bool val) => hitFlawNoDemandToggle.isOn = val;



            GameObject row2 = UIFactory.CreateUIObject("OptionsRow2", contentPanel);
            UIFactory.SetLayoutElement(row2, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row2, false, false, true, true, 5, 2, 2, 2, 2);


            GameObject FlawUpObj = UIFactory.CreateToggle(row1, "FlawUpToggle", out Toggle FlawUpToggle, out Text FlawUpToggleText);
            UIFactory.SetLayoutElement(FlawUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            FlawUpToggleText.text = "破绽放大";
            FlawUpToggle.isOn = HeroConfig.Ling_FlawUp.Value;
            FlawUpToggle.onValueChanged.AddListener((bool val) =>
            {
                HeroConfig.Ling_FlawUp.Value = val;
            });
            HeroConfig.Ling_FlawUp.OnValueChanged += (bool val) => FlawUpToggle.isOn = val;


            Text FlawSizeRateTitle = UIFactory.CreateLabel(row2, "FlawSizeRateTitle", "破绽大小倍率: " + HeroConfig.Ling_FlawSizeRate.Value.ToString("0"));
            GameObject FlawSizeRateSliderObj = UIFactory.CreateSlider(row2, "FlawSizeRateSlider", out Slider FlawSizeRateSlider);
            UIFactory.SetLayoutElement(FlawSizeRateTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(FlawSizeRateSliderObj, minHeight: 25, minWidth: 180);
            FlawSizeRateSlider.value = HeroConfig.Ling_FlawSizeRate.Value;
            FlawSizeRateSlider.minValue = 1;
            FlawSizeRateSlider.maxValue = 5;
            FlawSizeRateSlider.onValueChanged.AddListener((float val) =>
            {
                HeroConfig.Ling_FlawSizeRate.Value = (int)val;
                FlawSizeRateTitle.text = "破绽大小倍率: " + val.ToString("0");
            });

            Text FlawHitCountTitle = UIFactory.CreateLabel(row2, "FlawHitCountTitle", "破绽打击次数(条件): " + HeroConfig.Ling_FlawHitCount.Value.ToString("0"));
            GameObject FlawHitCountSliderObj = UIFactory.CreateSlider(row2, "FlawHitCountSlider", out Slider FlawHitCountSlider);
            UIFactory.SetLayoutElement(FlawHitCountTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(FlawHitCountSliderObj, minHeight: 25, minWidth: 180);
            FlawHitCountSlider.value = HeroConfig.Ling_FlawHitCount.Value;
            FlawHitCountSlider.minValue = 1;
            FlawHitCountSlider.maxValue = 500;
            FlawHitCountSlider.onValueChanged.AddListener((float val) =>
            {
                HeroConfig.Ling_FlawHitCount.Value = (int)val;
                FlawHitCountTitle.text = "破绽打击次数(条件): " + val.ToString("0");
            });


        }

        /**---------------------------------------------------------------------------------------------------------------------------------**/
        /**---------------------------------------------------------------------------------------------------------------------------------**/



        [HarmonyPatch(typeof(CArgBase), "CheckVictimBeExecuted")]
        public class CheckVictimBeExecuted
        {

            public static bool Prefix(CSkillBase skill, int pid, ref bool __result)
            {
                if (HeroConfig.Ling_executeNoDemand.Value) {
                    __result = true;
                    return false;
                }
                return true;

            }
        }


        [HarmonyPatch(typeof(FlawManager), "Update")]
        public class Flawsize
        {

            public static void Postfix(FlawManager __instance)
            {
                if (HeroConfig.Ling_FlawUp.Value)
                {

                    Vector3 enlargeScale = new Vector3(HeroConfig.Ling_FlawSizeRate.Value, HeroConfig.Ling_FlawSizeRate.Value, HeroConfig.Ling_FlawSizeRate.Value);

                    foreach (var monsterKvp in __instance.flawDict)
                    {
                        Vector3 weaktrans = NewPlayerManager.GetPlayer(monsterKvp.Key).BodyPartCom.GetWeakTrans(true, false, true).position;
                        var monsterFlaws = monsterKvp.Value;
                        if (monsterFlaws == null) continue;

                        foreach (var flawKvp in monsterFlaws)
                        {
                            var flaw = flawKvp.Value;
                            if (flaw?.effectObj != null)
                            {
                                flaw.effectObj.localScale = enlargeScale;
                                flaw.effectObj.position = weaktrans;


                            }
                        }
                    }

                }
          
            }
        }

    }
}
