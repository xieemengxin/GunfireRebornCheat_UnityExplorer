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
            Text searchAngleTitle = UIFactory.CreateLabel(firstRow, "searchAngleTitle", "搜索角度: " + AimConfig.searchAngle.Value.ToString());
            GameObject searchAngleSliderObj = UIFactory.CreateSlider(firstRow, "SearchAngleSlider", out Slider searchAngleSlider);
            UIFactory.SetLayoutElement(searchAngleTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(searchAngleSliderObj, minHeight: 25, minWidth: 180);
            searchAngleSlider.value = AimConfig.searchAngle.Value;
            searchAngleSlider.minValue = 0;
            searchAngleSlider.maxValue = 180;
            searchAngleSlider.onValueChanged.AddListener((float val) => {
                AimConfig.searchAngle.Value = val;
                searchAngleTitle.text = "搜索角度: " + val.ToString("0");
            });

            // 搜索距离滑块
            Text searchDisTitle = UIFactory.CreateLabel(firstRow, "searchDisTitle", "搜索距离: " + AimConfig.searchDis.Value.ToString());
            GameObject searchDisSliderObj = UIFactory.CreateSlider(firstRow, "SearchDisSlider", out Slider searchDisSlider);
            UIFactory.SetLayoutElement(searchDisTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(searchDisSliderObj, minHeight: 25, minWidth: 180);
            searchDisSlider.value = AimConfig.searchDis.Value;
            searchDisSlider.minValue = 0;
            searchDisSlider.maxValue = 300;
            searchDisSlider.onValueChanged.AddListener((float val) => {
                AimConfig.searchDis.Value = val;
                searchDisTitle.text = "搜索距离: " + val.ToString("0");
            });

            // 第二行 - 锁定相关
            GameObject secondRow = UIFactory.CreateUIObject("SecondRow", this.ContentRoot);
            UIFactory.SetLayoutElement(secondRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(secondRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 锁门开关
            GameObject lockHideDoorObj = UIFactory.CreateToggle(secondRow, "LockHideDoorToggle", out Toggle lockHideDoorToggle, out Text lockHideDoorText);
            UIFactory.SetLayoutElement(lockHideDoorObj, minHeight: 25, minWidth: 150);
            lockHideDoorText.text = "锁门";
            lockHideDoorToggle.isOn = AimConfig.lockHideDoor.Value;
            AimConfig.lockHideDoor.OnValueChanged += (bool val) => lockHideDoorToggle.isOn = val;
            lockHideDoorToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockHideDoor.Value = val;
            });

            // 锁召唤物开关
            GameObject lockSummObj = UIFactory.CreateToggle(secondRow, "LockSummToggle", out Toggle lockSummToggle, out Text lockSummText);
            UIFactory.SetLayoutElement(lockSummObj, minHeight: 25, minWidth: 150);
            lockSummText.text = "锁召唤物";
            lockSummToggle.isOn = AimConfig.lockSumm.Value;
            AimConfig.lockSumm.OnValueChanged += (bool val) => lockSummToggle.isOn = val;
            lockSummToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockSumm.Value = val;
            });

            // 遮挡检测开关
            GameObject isBlockedObj = UIFactory.CreateToggle(secondRow, "IsBlockedToggle", out Toggle isBlockedToggle, out Text isBlockedText);
            UIFactory.SetLayoutElement(isBlockedObj, minHeight: 25, minWidth: 150);
            isBlockedText.text = "遮挡检测";
            isBlockedToggle.isOn = AimConfig.isBlocked.Value;
            AimConfig.isBlocked.OnValueChanged += (bool val) => isBlockedToggle.isOn = val;
            isBlockedToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isBlocked.Value = val;
            });

            // 第三行 - 状态过滤和检测模式
            GameObject thirdRow = UIFactory.CreateUIObject("ThirdRow", this.ContentRoot);
            UIFactory.SetLayoutElement(thirdRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(thirdRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 锁石化开关
            GameObject lockPetrochemicalObj = UIFactory.CreateToggle(thirdRow, "LockPetrochemicalToggle", out Toggle lockPetrochemicalToggle, out Text lockPetrochemicalText);
            UIFactory.SetLayoutElement(lockPetrochemicalObj, minHeight: 25, minWidth: 150);
            lockPetrochemicalText.text = "锁石化";
            lockPetrochemicalToggle.isOn = AimConfig.lockPetrochemical.Value;
            AimConfig.lockPetrochemical.OnValueChanged += (bool val) => lockPetrochemicalToggle.isOn = val;
            lockPetrochemicalToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockPetrochemical.Value = val;
            });

            // 中心检测开关
            GameObject isCheckMonsterCenterObj = UIFactory.CreateToggle(thirdRow, "IsCheckMonsterCenterToggle", out Toggle isCheckMonsterCenterToggle, out Text isCheckMonsterCenterText);
            UIFactory.SetLayoutElement(isCheckMonsterCenterObj, minHeight: 25, minWidth: 150);
            isCheckMonsterCenterText.text = "中心检测";
            isCheckMonsterCenterToggle.isOn = AimConfig.isCheckMonsterCenter.Value;
            AimConfig.isCheckMonsterCenter.OnValueChanged += (bool val) => isCheckMonsterCenterToggle.isOn = false;
            isCheckMonsterCenterToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isCheckMonsterCenter.Value = false;
            });

            // 高度检测开关
            GameObject isCheckHeightObj = UIFactory.CreateToggle(thirdRow, "IsCheckHeightToggle", out Toggle isCheckHeightToggle, out Text isCheckHeightText);
            UIFactory.SetLayoutElement(isCheckHeightObj, minHeight: 25, minWidth: 150);
            isCheckHeightText.text = "高度检测";
            isCheckHeightToggle.isOn = AimConfig.isCheckHeight.Value;
            AimConfig.isCheckHeight.OnValueChanged += (bool val) => isCheckHeightToggle.isOn = val;
            isCheckHeightToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isCheckHeight.Value = val;
            });

            // 第四行 - 更多检测模式
            GameObject fourthRow = UIFactory.CreateUIObject("FourthRow", this.ContentRoot);
            UIFactory.SetLayoutElement(fourthRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(fourthRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 高度阈值滑块
            Text heightThresholdTitle = UIFactory.CreateLabel(fourthRow, "heightThresholdTitle", "高度阈值: " + AimConfig.heightThreshold.Value.ToString());
            GameObject heightThresholdSliderObj = UIFactory.CreateSlider(fourthRow, "HeightThresholdSlider", out Slider heightThresholdSlider);
            UIFactory.SetLayoutElement(heightThresholdTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(heightThresholdSliderObj, minHeight: 25, minWidth: 180);
            heightThresholdSlider.value = AimConfig.heightThreshold.Value;
            heightThresholdSlider.minValue = 5;
            heightThresholdSlider.maxValue = 300;
            heightThresholdSlider.onValueChanged.AddListener((float val) => {
                AimConfig.heightThreshold.Value = val;
                heightThresholdTitle.text = "高度阈值: " + val.ToString("0.0");
            });

            // 距离优先开关
            GameObject searchByDistanceObj = UIFactory.CreateToggle(fourthRow, "SearchByDistanceToggle", out Toggle searchByDistanceToggle, out Text searchByDistanceText);
            UIFactory.SetLayoutElement(searchByDistanceObj, minHeight: 25, minWidth: 150);
            searchByDistanceText.text = "距离优先";
            searchByDistanceToggle.isOn = AimConfig.searchByDistance.Value;
            AimConfig.searchByDistance.OnValueChanged += (bool val) => searchByDistanceToggle.isOn = val;
            searchByDistanceToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.searchByDistance.Value = val;
            });

            // 锁可破坏物开关
            GameObject lockCanDestroyObj = UIFactory.CreateToggle(fourthRow, "LockCanDestroyToggle", out Toggle lockCanDestroyToggle, out Text lockCanDestroyText);
            UIFactory.SetLayoutElement(lockCanDestroyObj, minHeight: 25, minWidth: 150);
            lockCanDestroyText.text = "锁可破坏物";
            lockCanDestroyToggle.isOn = AimConfig.lockCanDestroy.Value;
            AimConfig.lockCanDestroy.OnValueChanged += (bool val) => lockCanDestroyToggle.isOn = val;
            lockCanDestroyToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockCanDestroy.Value = val;
            });

            // 第五行 - 战斗规则
            GameObject fifthRow = UIFactory.CreateUIObject("FifthRow", this.ContentRoot);
            UIFactory.SetLayoutElement(fifthRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(fifthRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 无视无敌开关
            GameObject isIgnoreWudiObj = UIFactory.CreateToggle(fifthRow, "IsIgnoreWudiToggle", out Toggle isIgnoreWudiToggle, out Text isIgnoreWudiText);
            UIFactory.SetLayoutElement(isIgnoreWudiObj, minHeight: 25, minWidth: 150);
            isIgnoreWudiText.text = "无视无敌";
            isIgnoreWudiToggle.isOn = AimConfig.isIgnoreWudi.Value;
            AimConfig.isIgnoreWudi.OnValueChanged += (bool val) => isIgnoreWudiToggle.isOn = val;
            isIgnoreWudiToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isIgnoreWudi.Value = val;
            });

            // 怪物优先开关
            GameObject isMonsterFirstObj = UIFactory.CreateToggle(fifthRow, "IsMonsterFirstToggle", out Toggle isMonsterFirstToggle, out Text isMonsterFirstText);
            UIFactory.SetLayoutElement(isMonsterFirstObj, minHeight: 25, minWidth: 150);
            isMonsterFirstText.text = "怪物优先";
            isMonsterFirstToggle.isOn = AimConfig.isMonsterFirst.Value;
            AimConfig.isMonsterFirst.OnValueChanged += (bool val) => isMonsterFirstToggle.isOn = val;
            isMonsterFirstToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isMonsterFirst.Value = val;
            });

            // 锁爆炸物开关
            GameObject lockExplodeObj = UIFactory.CreateToggle(fifthRow, "LockExplodeToggle", out Toggle lockExplodeToggle, out Text lockExplodeText);
            UIFactory.SetLayoutElement(lockExplodeObj, minHeight: 25, minWidth: 150);
            lockExplodeText.text = "锁爆炸物";
            lockExplodeToggle.isOn = AimConfig.lockExplode.Value;
            AimConfig.lockExplode.OnValueChanged += (bool val) => lockExplodeToggle.isOn = val;
            lockExplodeToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.lockExplode.Value = val;
            });

            // 第六行 - 高级设置
            GameObject sixthRow = UIFactory.CreateUIObject("SixthRow", this.ContentRoot);
            UIFactory.SetLayoutElement(sixthRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(sixthRow, false, false, true, true, 5, 2, 2, 2, 2);

            // 动态锁角滑块
            Text canDesLockAngleTitle = UIFactory.CreateLabel(sixthRow, "canDesLockAngleTitle", "动态锁角: " + AimConfig.canDesLockAngle.Value.ToString());
            GameObject canDesLockAngleSliderObj = UIFactory.CreateSlider(sixthRow, "CanDesLockAngleSlider", out Slider canDesLockAngleSlider);
            UIFactory.SetLayoutElement(canDesLockAngleTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(canDesLockAngleSliderObj, minHeight: 25, minWidth: 180);
            canDesLockAngleSlider.value = AimConfig.canDesLockAngle.Value;
            canDesLockAngleSlider.minValue = 0;
            canDesLockAngleSlider.maxValue = 180;
            canDesLockAngleSlider.onValueChanged.AddListener((float val) => {
                AimConfig.canDesLockAngle.Value = val;
                canDesLockAngleTitle.text = "破坏物范围: " + val.ToString("0");
            });

            // 弱点检测开关
            GameObject isCheckMonsterWeaknessObj = UIFactory.CreateToggle(sixthRow, "IsCheckMonsterWeaknessToggle", out Toggle isCheckMonsterWeaknessToggle, out Text isCheckMonsterWeaknessText);
            UIFactory.SetLayoutElement(isCheckMonsterWeaknessObj, minHeight: 25, minWidth: 150);
            isCheckMonsterWeaknessText.text = "弱点检测";
            isCheckMonsterWeaknessToggle.isOn = AimConfig.isCheckMonsterWeakness.Value;
            AimConfig.isCheckMonsterWeakness.OnValueChanged += (bool val) => isCheckMonsterWeaknessToggle.isOn = val;
            isCheckMonsterWeaknessToggle.onValueChanged.AddListener((bool val) => {
                AimConfig.isCheckMonsterWeakness.Value = val;
            });

        }
    }
}
