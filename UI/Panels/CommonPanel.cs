using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI.Widgets.ScrollView;
using UniverseLib.UI;
using GuGuMod.Mods.configs;
using UniverseLib.UI.Models;
using SkillBolt;
using GuGuMod.Mods.Utils;

namespace GuGuMod.UI.Panels
{

    class CommonPanel:UEPanel
    {
        public CommonPanel(UIBase owner) : base(owner)
        {
        }

        public override UIManager.Panels PanelType => UIManager.Panels.Common;

        public override string Name => "Common";

        public override int MinWidth => 350;
        public override int MinHeight => 750;
        public override Vector2 DefaultAnchorMin => new(0.5f, 0.03f);
        public override Vector2 DefaultAnchorMax => new(0.9f, 0.2f);

        public static bool isTps = false;
        protected override void ConstructPanelContent()
        {
            //提示行 
            GameObject alertRow = UIFactory.CreateUIObject("alertRow", this.ContentRoot);
            UIFactory.SetLayoutElement(alertRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(alertRow, false, false, true, true, 5, 2, 2, 2, 2);
            Text alertLabel = UIFactory.CreateLabel(alertRow, "dashDisLabel", 
                "1. 按住LAlt显示地图资源\n" +
                "2. C+Z 键回收所有掉落物\n" +
                "3. C+V 一键标记所有内容\n" +
                "4. C+P 一键丢弃背包所有内容\n" +
                "5. 上排数字键 9 召集所有凋落物到面前\n" + 
                "6. 开启穿墙后，按住LCtrl进行穿墙\n" +
                "7. 上排 ~ 键，瞬移到队友身边\n" +
                "8. MOD免费，加Q群：709040560 ，倒卖狗没妈");
            UIFactory.SetLayoutElement(alertLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);




            //第一行
            GameObject optionsRow = UIFactory.CreateUIObject("OptionsRow", this.ContentRoot);
            UIFactory.SetLayoutElement(optionsRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(optionsRow, false, false, true, true, 5, 2, 2, 2, 2);

            //无限子弹
            GameObject unityToggle = UIFactory.CreateToggle(optionsRow, "infiniteAmo", out Toggle toggle, out Text toggleText);
            UIFactory.SetLayoutElement(unityToggle, minHeight: 25, minWidth: 150,flexibleWidth:650);
            toggleText.text = "无限子弹";
            toggle.isOn = AttributeConfig.infiniteAmmo.Value;
            AttributeConfig.infiniteAmmo.OnValueChanged += (bool val) => toggle.isOn = val;
            toggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.infiniteAmmo.Value = val;
            });

            //第二行
            GameObject row2 = UIFactory.CreateUIObject("row2", this.ContentRoot);
            UIFactory.SetLayoutElement(row2, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row2, false, false, true, true, 5, 2, 2, 2, 2);

            //冲刺增强
            GameObject dashUpObj = UIFactory.CreateToggle(row2, "dashUp", out Toggle dashToggle, out Text dashToggleText);
            UIFactory.SetLayoutElement(dashUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            dashToggleText.text = "冲刺增强";
            dashToggle.isOn = AttributeConfig.dashUp.Value;
            AttributeConfig.dashUp.OnValueChanged += (bool val) => dashToggle.isOn = val;
            dashToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.dashUp.Value = val;
            });

            //冲刺距离标题
            Text dashDisLabel = UIFactory.CreateLabel(row2, "dashDisLabel", "冲刺距离(米)");
           UIFactory.SetLayoutElement(dashDisLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
           //冲刺距离输入框
           InputFieldRef dashDisInput = UIFactory.CreateInputField(row2, "dashDisInput", "冲刺距离(米)");
           UIFactory.SetLayoutElement(dashDisInput.UIRoot, minHeight: 25, minWidth: 120, flexibleWidth: 650);
           dashDisInput.Text = AttributeConfig.dashDis.Value.ToString("0.00");
           AttributeConfig.dashDis.OnValueChanged += (float val) => dashDisInput.Text = val.ToString("0.00");
           dashDisInput.OnValueChanged += (string val) =>
           {
               if (float.TryParse(val, out float value))
               {
                   AttributeConfig.dashDis.Value = value;
               }
           };

            //第三行
            GameObject row3 = UIFactory.CreateUIObject("row3", this.ContentRoot);
             UIFactory.SetLayoutElement(row3, minHeight: 25, flexibleWidth: 9999);
             UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row3, false, false, true, true, 5, 2, 2, 2, 2);

             //范围
             GameObject radiusUpObj = UIFactory.CreateToggle(row3, "radiusUp", out Toggle radiusToggle, out Text radiusToggleText);
             UIFactory.SetLayoutElement(radiusUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
             radiusToggleText.text = "范围增强";
             radiusToggle.isOn = AttributeConfig.radiusUp.Value;
             radiusToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.radiusUp.Value = val;
             });
             AttributeConfig.radiusUp.OnValueChanged += (bool val) => {
                radiusToggle.isOn = val;
             };
            //范围标题
             Text radiusLabel = UIFactory.CreateLabel(row3, "radiusLabel", "扩散范围(米)");
             UIFactory.SetLayoutElement(radiusLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
             //范围输入框
             InputFieldRef radiusInput = UIFactory.CreateInputField(row3, "radiusInput", "扩散范围(米)");
             UIFactory.SetLayoutElement(radiusInput.UIRoot, minHeight: 25, minWidth: 120, flexibleWidth: 650);
             radiusInput.Text = AttributeConfig.radius.Value.ToString("0.0");
             AttributeConfig.radius.OnValueChanged += (float val) => radiusInput.Text = val.ToString("0.0");
             radiusInput.OnValueChanged += (string val) =>
             {
                 if (float.TryParse(val, out float value))
                 {
                     AttributeConfig.radius.Value = value;
                 }
             };

            //第四行
            GameObject row4 = UIFactory.CreateUIObject("row4", this.ContentRoot);
            UIFactory.SetLayoutElement(row4, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row4, false, false, true, true, 5, 2, 2, 2, 2);

            //伤害间隔+老虎闪电链穿透时间
            GameObject damintervalUpObj = UIFactory.CreateToggle(row4, "damintervalUp", out Toggle damintervalToggle, out Text damintervalToggleText);
            UIFactory.SetLayoutElement(damintervalUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            damintervalToggleText.text = "伤害间隔/充能时间缩小";
            damintervalToggle.isOn = AttributeConfig.damintervalUp.Value;
            damintervalToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.damintervalUp.Value = val;
            });
            AttributeConfig.damintervalUp.OnValueChanged += (bool val) => {
                if (damintervalToggle != null)
                    damintervalToggle.isOn = val;
            };
            //范围标题
            Text damintervalLabel = UIFactory.CreateLabel(row4, "damintervalLabel", "伤害间隔(秒)");
            UIFactory.SetLayoutElement(damintervalLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            //范围输入框
            InputFieldRef damintervalInput = UIFactory.CreateInputField(row4, "damintervalInput", "伤害间隔");
            UIFactory.SetLayoutElement(damintervalInput.UIRoot, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            damintervalInput.Text = AttributeConfig.daminterval.Value.ToString();
            damintervalInput.OnValueChanged += (string val) => {
                try
                {
                    if (int.TryParse(val, out int value))
                    {
                        AttributeConfig.daminterval.Value = value;
                    }
                }
                catch (Exception ex)
                {
                    GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
                }
            };
            AttributeConfig.daminterval.OnValueChanged += (int val) => {
                if (damintervalInput != null && damintervalInput.Component != null)
                    damintervalInput.Text = val.ToString();
            };


            //第五行
            GameObject row5 = UIFactory.CreateUIObject("optionRow5", this.ContentRoot);
            UIFactory.SetLayoutElement(row5, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row5, false, false, true, true, 5, 2, 2, 2, 2);

            //伤害间隔+老虎闪电链穿透时间
             GameObject keepTimeUpObj = UIFactory.CreateToggle(row5, "keepTimeUpToggle", out Toggle keepTimeToggle, out Text keepTimeToggleText);
            UIFactory.SetLayoutElement(keepTimeUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            keepTimeToggleText.text = "持续时间增强";
            keepTimeToggle.isOn = AttributeConfig.keepTimeUp.Value;
            AttributeConfig.keepTimeUp.OnValueChanged += (bool val) => keepTimeToggle.isOn = val;
            keepTimeToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.keepTimeUp.Value = val;
            });
            //范围标题
           Text keepTimeLabel = UIFactory.CreateLabel(row5, "keepTimeLabel", "持续时间(秒)");
           UIFactory.SetLayoutElement(keepTimeLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
           //范围输入框
           InputFieldRef keepTimeInput = UIFactory.CreateInputField(row5, "keepTimeInput", "持续时间");
           UIFactory.SetLayoutElement(keepTimeInput.UIRoot, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            keepTimeInput.Text = AttributeConfig.keepTime.Value.ToString();
            keepTimeInput.OnValueChanged += (string val) => {
                try
                {
                    if (int.TryParse(val, out int value))
                    {
                        AttributeConfig.keepTime.Value = value;
                    }
                }
                catch (Exception ex)
                {
                    GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
                }
            };
            AttributeConfig.keepTime.OnValueChanged += (int val) => {
                if (keepTimeInput != null && keepTimeInput.Component != null)
                    keepTimeInput.Text = val.ToString();
            };


            //第六行
            GameObject row6 = UIFactory.CreateUIObject("optionRow6", this.ContentRoot);
            UIFactory.SetLayoutElement(row6, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row6, false, false, true, true, 5, 2, 2, 2, 2);

            //踏空跳
            GameObject airJumpObj = UIFactory.CreateToggle(row5, "airJumpToggle", out Toggle airJumpToggle, out Text airJumpToggleText);
            UIFactory.SetLayoutElement(airJumpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            airJumpToggleText.text = "踏空跳";
            airJumpToggle.isOn = AttributeConfig.airJump.Value;
            AttributeConfig.airJump.OnValueChanged += (bool val) => airJumpToggle.isOn = val;
            airJumpToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.airJump.Value = val;
            });

            Text attDisTitle = UIFactory.CreateLabel(row6, "attDisTitle", "攻击距离: " + AttributeConfig.attDis.Value.ToString());
            GameObject attDisSliderObj = UIFactory.CreateSlider(row6, "attDisSlider", out Slider attDisSlider);
            UIFactory.SetLayoutElement(attDisTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(attDisSliderObj, minHeight: 25, minWidth: 180);
            attDisSlider.value = AttributeConfig.attDis.Value;
            attDisSlider.minValue = 0f;
            attDisSlider.maxValue = 1000f;
            attDisSlider.onValueChanged.AddListener((float val) => {
                AttributeConfig.attDis.Value = val;
                attDisTitle.text = "攻击距离: " + val.ToString("0.00");
            });

            // 新增的第七行 (原来的row7向下移动)
            GameObject row7_new = UIFactory.CreateUIObject("optionRow7_new", this.ContentRoot);
            UIFactory.SetLayoutElement(row7_new, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row7_new, false, false, true, true, 5, 2, 2, 2, 2);
            
            // 攻击射速开关
            GameObject attSpeedObj = UIFactory.CreateToggle(row7_new, "attSpeedToggle", out Toggle attSpeedToggle, out Text attSpeedToggleText);
            UIFactory.SetLayoutElement(attSpeedObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            attSpeedToggleText.text = "攻击射速增强"; // 或者 "攻击射速开关"
            attSpeedToggle.isOn = AttributeConfig.attSpeed.Value;
            AttributeConfig.attSpeed.OnValueChanged += (bool val) => attSpeedToggle.isOn = val;
            attSpeedToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.attSpeed.Value = val;
            });
            
            // 攻速
            Text attSpeedRatioTitle = UIFactory.CreateLabel(row7_new, "attSpeedRatioTitle", "攻速倍率");
            UIFactory.SetLayoutElement(attSpeedRatioTitle.gameObject, minHeight: 25, minWidth: 40, flexibleWidth: 650);
            GameObject attSpeedRatioSliderObj = UIFactory.CreateSlider(row7_new, "attSpeedRatioSlider", out Slider attSpeedRatioSlider);
            UIFactory.SetLayoutElement(attSpeedRatioSliderObj, minHeight: 25, minWidth: 180);
            attSpeedRatioSlider.value = AttributeConfig.attSpeedRatio.Value;
            attSpeedRatioSlider.minValue = 1f;
            attSpeedRatioSlider.maxValue = 10f;
            attSpeedRatioSlider.onValueChanged.AddListener((float val) => {
                AttributeConfig.attSpeedRatio.Value = val;
                attSpeedRatioTitle.text = "总攻速倍率: " + val.ToString("0.00");
            });




            //第七行
            GameObject row7 = UIFactory.CreateUIObject("optionRow7", this.ContentRoot);
            UIFactory.SetLayoutElement(row7, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row7, false, false, true, true, 5, 2, 2, 2, 2);

            Text pickUpRadiusTitle = UIFactory.CreateLabel(row7, "pickUpRadiusTitle", "自动拾取距离: " + AttributeConfig.pickUpRadius.Value.ToString());
            GameObject pickUpRadiusSliderObj = UIFactory.CreateSlider(row7, "pickUpRadiusSlider", out Slider pickUpRadiusSlider);
            UIFactory.SetLayoutElement(pickUpRadiusTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(pickUpRadiusSliderObj, minHeight: 25, minWidth: 180);
            pickUpRadiusSlider.value = AttributeConfig.pickUpRadius.Value;
            pickUpRadiusSlider.minValue = 3f;
            pickUpRadiusSlider.maxValue = 500f;
            pickUpRadiusSlider.onValueChanged.AddListener((float val) => {
                AttributeConfig.pickUpRadius.Value = val;
                pickUpRadiusTitle.text = "自动拾取距离: " + val.ToString("0.00");
            });

            GameObject row8 = UIFactory.CreateUIObject("optionrow8", this.ContentRoot);
            UIFactory.SetLayoutElement(row8, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row8, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef changeViewButton = UIFactory.CreateButton(row8, "ChangeView", "FPS/TPS");
            UIFactory.SetLayoutElement(changeViewButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            changeViewButton.OnClick += () =>
            {
                isTps = !isTps;
                CSkillBase cSkill = new CSkillBase();
                cSkill.IsCtrl = true;
                AnimationCurve curve = new AnimationCurve();
                
                CActionBase.ChangeCameraMode(cSkill, isTps, curve);
            };


            GameObject airWallObj = UIFactory.CreateToggle(row8, "airWallToggle", out Toggle airWallToggle, out Text airWallToggleText);
            UIFactory.SetLayoutElement(airWallObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            airWallToggleText.text = "去除空气墙";
            airWallToggle.isOn = AttributeConfig.airWall.Value;
            AttributeConfig.airWall.OnValueChanged += (bool val) => airWallToggle.isOn = val;
            airWallToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.airWall.Value = val;
            });


            GameObject row9 = UIFactory.CreateUIObject("optionrow8", this.ContentRoot);
            UIFactory.SetLayoutElement(row9, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row9, false, false, true, true, 5, 2, 2, 2, 2);

            GameObject noColliderObj = UIFactory.CreateToggle(row9, "noColliderToggle", out Toggle noColliderToggle, out Text noColliderToggleText);
            UIFactory.SetLayoutElement(noColliderObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            noColliderToggleText.text = "人物穿墙(LCtrl)";
            noColliderToggle.isOn = AttributeConfig.noCollider.Value;
            AttributeConfig.noCollider.OnValueChanged += (bool val) => noColliderToggle.isOn = val;
            noColliderToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.noCollider.Value = val;
            });



            GameObject shakeObj = UIFactory.CreateToggle(row9, "shakeToggle", out Toggle shakeToggle, out Text shakeToggleText);
            UIFactory.SetLayoutElement(shakeObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            shakeToggleText.text = "去除屏幕震动";
            shakeToggle.isOn = AttributeConfig.shake.Value;
            AttributeConfig.shake.OnValueChanged += (bool val) => shakeToggle.isOn = val;
            shakeToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.shake.Value = val;
            });

       

            //第10
            GameObject row10 = UIFactory.CreateUIObject("optionrow10", this.ContentRoot);
            UIFactory.SetLayoutElement(row10, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row10, false, false, true, true, 5, 2, 2, 2, 2);

      
            GameObject bulletSpeedUpObj = UIFactory.CreateToggle(row10, "bulletSpeedUpToggle", out Toggle bulletSpeedToggle, out Text bulletSpeedToggleText);
            UIFactory.SetLayoutElement(bulletSpeedUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            bulletSpeedToggleText.text = "自定义子弹速度";
            bulletSpeedToggle.isOn = AttributeConfig.bulletSpeedUp.Value;
            AttributeConfig.bulletSpeedUp.OnValueChanged += (bool val) => bulletSpeedToggle.isOn = val;
            bulletSpeedToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.bulletSpeedUp.Value = val;
            });
  
            Text bulletSpeedLabel = UIFactory.CreateLabel(row10, "bulletSpeedLabel", "子弹速度");
            UIFactory.SetLayoutElement(bulletSpeedLabel.gameObject, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            InputFieldRef bulletSpeedInput = UIFactory.CreateInputField(row10, "bulletSpeedInput", "子弹速度");
            UIFactory.SetLayoutElement(bulletSpeedInput.UIRoot, minHeight: 25, minWidth: 120, flexibleWidth: 650);
            bulletSpeedInput.Text = AttributeConfig.bulletSpeed.Value.ToString();
            bulletSpeedInput.OnValueChanged += (string val) => {
                try
                {
                    if (int.TryParse(val, out int value))
                    {
                        AttributeConfig.bulletSpeed.Value = value;
                    }
                }
                catch (Exception ex)
                {
                    GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
                }
            };
            AttributeConfig.bulletSpeed.OnValueChanged += (int val) => {
                if (bulletSpeedInput != null && bulletSpeedInput.Component != null)
                    bulletSpeedInput.Text = val.ToString();
            };


            //第11
            GameObject row11 = UIFactory.CreateUIObject("optionrow11", this.ContentRoot);
            UIFactory.SetLayoutElement(row11, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row11, false, false, true, true, 5, 2, 2, 2, 2);


            //Text moveSpeedRatioTitle = UIFactory.CreateLabel(row11, "moveSpeedRatioTitle", "总移速倍率");
            //UIFactory.SetLayoutElement(moveSpeedRatioTitle.gameObject, minHeight: 25, minWidth: 40, flexibleWidth: 120);
            //GameObject moveSpeedRatioSliderObj = UIFactory.CreateSlider(row11, "moveSpeedRatioSlider", out Slider moveSpeedRatioSlider);
            //UIFactory.SetLayoutElement(moveSpeedRatioSliderObj, minHeight: 25, minWidth: 180);
            //moveSpeedRatioSlider.value = AttributeConfig.moveSpeedRatio.Value;
            //moveSpeedRatioSlider.minValue = 1f;
            //moveSpeedRatioSlider.maxValue = 10f;
            //moveSpeedRatioSlider.onValueChanged.AddListener((float val) => {
            //    AttributeConfig.moveSpeedRatio.Value = val;
            //    moveSpeedRatioTitle.text = "总移速倍率: " + val.ToString("0.00");
            //});


        }
    }
}
