using GuGuMod.Mods.configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI;
using UniverseLib.UI.Models;

namespace GuGuMod.UI.Panels
{
    class AimPanel : UEPanel
    {
        public AimPanel(UIBase owner) : base(owner)
        {
        }

        public override UIManager.Panels PanelType => UIManager.Panels.Aim;

        public override string Name => "Aim";

        public override int MinWidth => 350;
        public override int MinHeight => 750;
        public override Vector2 DefaultAnchorMin => new(0.5f, 0.03f);
        public override Vector2 DefaultAnchorMax => new(0.9f, 0.2f);

        protected override void ConstructPanelContent()
        {
            GameObject optionsRow = UIFactory.CreateUIObject("OptionsRow", this.ContentRoot);
            UIFactory.SetLayoutElement(optionsRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(optionsRow, false, false, true, true, 5, 2, 2, 2, 2);

            //静默自瞄
            GameObject unityToggle = UIFactory.CreateToggle(optionsRow, "SlientAim", out Toggle toggle, out Text toggleText);
            UIFactory.SetLayoutElement(unityToggle, minHeight: 25, minWidth: 150);
            toggleText.text = "静默自瞄";
            toggle.isOn = AimConfig.slientAim.Value;
            AimConfig.slientAim.OnValueChanged += (bool val) => toggle.isOn = val;
            toggle.onValueChanged.AddListener((bool val) => { 
                AimConfig.slientAim.Value = val;
            });


            GameObject muzzleAimObj = UIFactory.CreateToggle(optionsRow, "muzzleAimToggle", out Toggle muzzleAimToggle, out Text muzzleAimText);
            UIFactory.SetLayoutElement(muzzleAimObj, minHeight: 25, minWidth: 150);
            muzzleAimText.text = "路飞(子弹堵脸)";
            muzzleAimToggle.isOn = AimConfig.muzzleAim.Value;
            AimConfig.muzzleAim.OnValueChanged += (bool val) => muzzleAimToggle.isOn = val;
            muzzleAimToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.muzzleAim.Value = val;
            });


            GameObject weakResizeObj = UIFactory.CreateToggle(optionsRow, "weakResizeToggle", out Toggle weakResizeToggle, out Text weakResizeText);
            UIFactory.SetLayoutElement(weakResizeObj, minHeight: 25, minWidth: 150);
            weakResizeText.text = "弱点放大(去盾)";
            weakResizeToggle.isOn = AimConfig.weakReSize.Value;
            AimConfig.weakReSize.OnValueChanged += (bool val) => weakResizeToggle.isOn = val;
            weakResizeToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.weakReSize.Value = val;
            });


            // 弱点大小倍率
            Text weakSizeRateTitle = UIFactory.CreateLabel(optionsRow, "weakSizeRateTitle", "弱点大小倍率: " + AimConfig.weakSizeRate.Value.ToString());
            GameObject weakSizeRateSliderObj = UIFactory.CreateSlider(optionsRow, "weakSizeRateSlider", out Slider weakSizeRateSlider);
            UIFactory.SetLayoutElement(weakSizeRateTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(weakSizeRateSliderObj, minHeight: 25, minWidth: 180);
            weakSizeRateSlider.value = AimConfig.weakSizeRate.Value;
            weakSizeRateSlider.minValue = 1.0f;
            weakSizeRateSlider.maxValue = 3.0f;
            weakSizeRateSlider.onValueChanged.AddListener((float val) => {
                AimConfig.weakSizeRate.Value = val;
                weakSizeRateTitle.text = "弱点大小倍率: " + val.ToString("0.00");
            });




            // 第一行 - 搜索范围
            GameObject firstRow = UIFactory.CreateUIObject("FirstRow", this.ContentRoot);
            UIFactory.SetLayoutElement(firstRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(firstRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 搜索角度滑块
            //Text searchAngleTitle = UIFactory.CreateLabel(firstRow, "searchAngleTitle", "搜索角度: " + AimConfig.searchAngle.Value.ToString());
            //GameObject searchAngleSliderObj = UIFactory.CreateSlider(firstRow, "SearchAngleSlider", out Slider searchAngleSlider);
            //UIFactory.SetLayoutElement(searchAngleTitle.gameObject, minHeight: 25, minWidth: 85);
            //UIFactory.SetLayoutElement(searchAngleSliderObj, minHeight: 25, minWidth: 180);
            //searchAngleSlider.value = AimConfig.searchAngle.Value;
            //searchAngleSlider.minValue = 0f;
            //searchAngleSlider.maxValue = 0.71f;
            //searchAngleSlider.onValueChanged.AddListener((float val) => {
            //    AimConfig.searchAngle.Value = val;
            //    searchAngleTitle.text = "搜索角度: " + val.ToString("0.00");
            //});

            // 搜索距离滑块
            Text searchDisTitle = UIFactory.CreateLabel(firstRow, "searchDisTitle", "搜索距离: " + AimConfig.searchDis.Value.ToString());
            GameObject searchDisSliderObj = UIFactory.CreateSlider(firstRow, "SearchDisSlider", out Slider searchDisSlider);
            UIFactory.SetLayoutElement(searchDisTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(searchDisSliderObj, minHeight: 25, minWidth: 180);
            searchDisSlider.value = AimConfig.searchDis.Value;
            searchDisSlider.minValue = 0;
            searchDisSlider.maxValue = 3000;
            searchDisSlider.onValueChanged.AddListener((float val) => {
                AimConfig.searchDis.Value = val;
                searchDisTitle.text = "搜索距离: " + val.ToString("0");
            });

            // 第二行 - 锁定相关
            GameObject secondRow = UIFactory.CreateUIObject("SecondRow", this.ContentRoot);
            UIFactory.SetLayoutElement(secondRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(secondRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 优先弱点
            GameObject isCheckMonsterWeaknessObj = UIFactory.CreateToggle(secondRow, "isCheckMonsterWeaknessToggle", out Toggle isCheckMonsterWeaknessToggle, out Text isCheckMonsterWeaknessText);
            UIFactory.SetLayoutElement(isCheckMonsterWeaknessObj, minHeight: 25, minWidth: 150);
            isCheckMonsterWeaknessText.text = "优先弱点";
            isCheckMonsterWeaknessToggle.isOn = AimConfig.isCheckMonsterWeakness.Value;
            AimConfig.isCheckMonsterWeakness.OnValueChanged += (bool val) => isCheckMonsterWeaknessToggle.isOn = val;
            isCheckMonsterWeaknessToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isCheckMonsterWeakness.Value = val;
            });

            // 过滤掩体
            GameObject isBlockedObj = UIFactory.CreateToggle(secondRow, "isBlockedToggle", out Toggle isBlockedToggle, out Text isBlockedText);
            UIFactory.SetLayoutElement(isBlockedObj, minHeight: 25, minWidth: 150);
            isBlockedText.text = "过滤掩体";
            isBlockedToggle.isOn = AimConfig.isBlocked.Value;
            AimConfig.isBlocked.OnValueChanged += (bool val) => isBlockedToggle.isOn = val;
            isBlockedToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isBlocked.Value = val;
            });

            // 锁石化开关
            GameObject lockPetrochemicalObj = UIFactory.CreateToggle(secondRow, "LockPetrochemicalToggle", out Toggle lockPetrochemicalToggle, out Text lockPetrochemicalText);
            UIFactory.SetLayoutElement(lockPetrochemicalObj, minHeight: 25, minWidth: 150);
            lockPetrochemicalText.text = "锁石化";
            lockPetrochemicalToggle.isOn = AimConfig.lockPetrochemical.Value;
            AimConfig.lockPetrochemical.OnValueChanged += (bool val) => lockPetrochemicalToggle.isOn = val;
            lockPetrochemicalToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockPetrochemical.Value = val;
            });


        }
    }
}
