using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using GuGuMod.Mods.configs;
using GuGuMod.UI.Panels;
using HarmonyLib;
using HeroWarSign;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI;
using static ak.wwise.core;
/**
 猫头鹰
 */
namespace GuGuMod.Mods.Heros
{
    class Owl : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 113;

        private static string CareerName = "紫鸮";



        public Owl()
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

            GameObject owlUpObj = UIFactory.CreateToggle(row, "owlUpToggle", out Toggle owlUpToggle, out Text owlUpToggleText);
            UIFactory.SetLayoutElement(owlUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            owlUpToggleText.text = "强化开关";
            owlUpToggle.isOn = HeroConfig.owlUp.Value;
            HeroConfig.owlUp.OnValueChanged += (bool val) => owlUpToggle.isOn = val;
            owlUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.owlUp.Value = val;
            });

            GameObject owlTopEObj = UIFactory.CreateToggle(row, "owlTopEToggle", out Toggle owlTopEToggle, out Text owlTopEToggleText);
            UIFactory.SetLayoutElement(owlTopEObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            owlTopEToggleText.text = "永远满E";
            owlTopEToggle.isOn = HeroConfig.owlTopE.Value;
            HeroConfig.owlTopE.OnValueChanged += (bool val) => owlTopEToggle.isOn = val;
            owlTopEToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.owlTopE.Value = val;
            });


            GameObject row1 = UIFactory.CreateUIObject("owlRow1", contentPanel);
            UIFactory.SetLayoutElement(row1, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row1, false, false, true, true, 5, 2, 2, 2, 2);


            //鸟人卡牌质量 
            // 创建脚本文件下拉框
            Text qualityLabel = UIFactory.CreateLabel(row1, "qualityLabel", "卡牌质量: ");
            UIFactory.SetLayoutElement(qualityLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            GameObject dropdownObj = UIFactory.CreateDropdown(row1, "owlQualityDrop", out Dropdown qualityDropdown, "卡牌等级", 16, (int index) => {

            });
            UIFactory.SetLayoutElement(dropdownObj, minHeight: 30, minWidth: 200, flexibleWidth: 9999);
            // 清空现有选项
              qualityDropdown.ClearOptions();
              // 添加默认选项
              qualityDropdown.options.Add(new Dropdown.OptionData("白板"));
              qualityDropdown.options.Add(new Dropdown.OptionData("普通"));
              qualityDropdown.options.Add(new Dropdown.OptionData("高级"));
              qualityDropdown.options.Add(new Dropdown.OptionData("诅咒"));

              //qualityDropdown.value = GetIndexByQuality();

              qualityDropdown.onValueChanged.AddListener((int val) =>
              {
                  switch (val)
                  {
                      case 0: HeroConfig.owlCardQuality.Value = QualityDefine.QUALITY_TYPE_LOW; break;
                      case 1: HeroConfig.owlCardQuality.Value = QualityDefine.QUALITY_TYPE_NORMAL; break;
                      case 2: HeroConfig.owlCardQuality.Value = QualityDefine.QUALITY_TYPE_HIGH; break;
                      case 3: HeroConfig.owlCardQuality.Value = QualityDefine.QUALITY_TYPE_CURSE; break;
                      default: break;
                  }
              });



              GameObject row2 = UIFactory.CreateUIObject("OptionsRow2", contentPanel);
              UIFactory.SetLayoutElement(row2, minHeight: 25, flexibleWidth: 9999);
              UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row2, false, false, true, true, 5, 2, 2, 2, 2);


              Text cardNumTitle = UIFactory.CreateLabel(row2, "cardNumTitle", "卡牌数量: " + HeroConfig.owlCardNum.Value.ToString("0"));
              GameObject cardNumSliderObj = UIFactory.CreateSlider(row2, "cardNumSlider", out Slider cardNumSlider);
              UIFactory.SetLayoutElement(cardNumTitle.gameObject, minHeight: 25, minWidth: 85);
              UIFactory.SetLayoutElement(cardNumSliderObj, minHeight: 25, minWidth: 180);
              cardNumSlider.value = HeroConfig.owlCardNum.Value;
              cardNumSlider.minValue = 30f;
              cardNumSlider.maxValue = 1000f;
              cardNumSlider.onValueChanged.AddListener((float val) => {
                  HeroConfig.owlCardNum.Value = (int)val;
                  cardNumTitle.text = "卡牌数量: " + val.ToString("0");
              });

        }

        public static int GetIndexByQuality() {
            int val = HeroConfig.owlCardQuality.Value;
            switch (val)
            {
                case 1: return 0;
                case 2: return 1;
                case 4: return 2;
                case 8: return 3;
                default: return 0;
            }
        }


        /**---------------------------------------------------------------------------------------------------------------------------------**/
        /**---------------------------------------------------------------------------------------------------------------------------------**/
      

        /**
          当前可用最大卡牌数
         */
        [HarmonyPatch(typeof(CArgBase), "OwlGetCurCanUseCardMaxCount")]
        public class OwlGetCurCanUseCardMaxCount
        {
          
            public static void Postfix( CSkillBase skill, ref int __result)
            {
                if (HeroConfig.owlUp.Value && HeroConfig.owlCardNum.Value != 0)
                {
                    __result = HeroConfig.owlCardNum.Value;
                }
            }
        }
        /**
         拥有的 牌库 数量
         */
        [HarmonyPatch(typeof(CArgBase), "OwlGetHasQualityGrooveCount")]
        public class OwlGetHasQualityGrooveCount
        {
            public static void Postfix( CSkillBase skill, ref int __result)
            {
                if (HeroConfig.owlUp.Value && HeroConfig.owlCardNum.Value != 0)
                {
                    __result = HeroConfig.owlCardNum.Value;
                }
            }
        }

        /**
         牌库 每种 质量卡牌的数量
         */
        [HarmonyPatch(typeof(CArgBase), "OwlGetSlotQualityCount")]
        public class OwlGetSlotQualityCount
        {
           
            public static void Postfix(CSkillBase skill, List<int> qualityTypeList, ref int __result)
            {
                if (HeroConfig.owlUp.Value && HeroConfig.owlCardNum.Value != 0) {
                    __result = HeroConfig.owlCardNum.Value;
                }
               
            }
        }

        /**
         丢出的卡牌的 质量
         */
        [HarmonyPatch(typeof(CArgBase), "OwlGetLastSlotQuality")]
        public class OwlGetLastSlotQuality
        {

            public static void Postfix(ref int __result)
            {
                if (HeroConfig.owlUp.Value && HeroConfig.owlCardQuality.Value != 0) { 
                    __result = HeroConfig.owlCardQuality.Value;
                }
            }
        }

        /**
         丢出的卡牌的质量 ，在无法指定时会随机
         */
        [HarmonyPatch(typeof(CArgBase), "OwlRandomOneQuality")]
        public class OwlRandomOneQuality
        {

            public static void Postfix(CSkillBase skill, ref int __result)
            {
                if (HeroConfig.owlUp.Value && HeroConfig.owlCardQuality.Value != 0)
                {
                    __result = HeroConfig.owlCardQuality.Value;
                }

            }
        }
       
        //[HarmonyPatch(typeof(OwlQManager), "AutoUseSkillUpdate")]
        //public class AutoUseSkillUpdate1
        //{

        //    public static bool Prefix(ref OwlQManager __instance)
        //    {
        //        if (HeroConfig.owlUp.Value)
        //        {
        //            __instance.aimUseCardCount = HeroConfig.owlCardNum.Value;
        //            return false;

        //        }
        //        return true;
        //    }
        //}



    }
}
