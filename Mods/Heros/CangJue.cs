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
using UniverseLib.UI.Models;

namespace GuGuMod.Mods.Heros
{
    class CangJue : BaseMod, IHeroPanel
    {
        public int HeroId { get; set; }
        public GameObject contentPanel { get; set; }

        private static int CareerID = 118;

        private static string CareerName = "苍玦";
        public CangJue()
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

            GameObject row0 = UIFactory.CreateUIObject("OptionsRow0", contentPanel);
            UIFactory.SetLayoutElement(row0, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row0, false, false, true, true, 5, 2, 2, 2, 2);

            Text cangJueAlertTitle = UIFactory.CreateLabel(row0, "cangJueAlertTitle", "（玩儿狮子不要开子弹穿墙）");
            UIFactory.SetLayoutElement(cangJueAlertTitle.gameObject, minHeight: 25, minWidth: 85);


            GameObject row1 = UIFactory.CreateUIObject("OptionsRow1", contentPanel);
            UIFactory.SetLayoutElement(row1, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row1, false, false, true, true, 5, 2, 2, 2, 2);

            GameObject lionUpObj = UIFactory.CreateToggle(row1, "lionUpToggle", out Toggle lionUpToggle, out Text lionUpToggleText);
            UIFactory.SetLayoutElement(lionUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            lionUpToggleText.text = "狮子增强";
            lionUpToggle.isOn = HeroConfig.lionUp.Value;
            lionUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.lionUp.Value = val;
            });
            HeroConfig.lionUp.OnValueChanged += (bool val) => lionUpToggle.isOn = val;

            Text cangJueAttSpeedTitle = UIFactory.CreateLabel(row1, "cangJueAttSpeedTitle", "狮子攻速倍率: " + HeroConfig.cangJueAttSpeed.Value.ToString());
            GameObject cangJueAttSpeedSliderObj = UIFactory.CreateSlider(row1, "cangJueAttSpeedSlider", out Slider cangJueAttSpeedSlider);
            UIFactory.SetLayoutElement(cangJueAttSpeedTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(cangJueAttSpeedSliderObj, minHeight: 25, minWidth: 180);
            cangJueAttSpeedSlider.value = HeroConfig.cangJueAttSpeed.Value;
            cangJueAttSpeedSlider.minValue = 1f;
            cangJueAttSpeedSlider.maxValue = 10f;
            cangJueAttSpeedSlider.onValueChanged.AddListener((float val) => {
                HeroConfig.cangJueAttSpeed.Value = val;
                cangJueAttSpeedTitle.text = "狮子攻速倍率: " + val.ToString("0.00");
            });


            GameObject row2 = UIFactory.CreateUIObject("OptionsRow2", contentPanel);
            UIFactory.SetLayoutElement(row2, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row2, false, false, true, true, 5, 2, 2, 2, 2);



            GameObject lionViewUpObj = UIFactory.CreateToggle(row2, "lionViewUpToggle", out Toggle lionViewUpToggle, out Text lionViewUpToggleText);
            UIFactory.SetLayoutElement(lionViewUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            lionViewUpToggleText.text = "狮子操控优化";
            lionViewUpToggle.isOn = HeroConfig.lionViewUp.Value;
            lionViewUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.lionViewUp.Value = val;
            });
            HeroConfig.lionViewUp.OnValueChanged += (bool val) => lionViewUpToggle.isOn = val;


            GameObject lionAdsorptionUpObj = UIFactory.CreateToggle(row2, "lionAdsorptionUpToggle", out Toggle lionAdsorptionUpToggle, out Text lionAdsorptionUpToggleText);
            UIFactory.SetLayoutElement(lionAdsorptionUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            lionAdsorptionUpToggleText.text = "狮子吸附增强";
            lionAdsorptionUpToggle.isOn = HeroConfig.lionAdsorptionUp.Value;
            lionAdsorptionUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.lionAdsorptionUp.Value = val;
            });
            HeroConfig.lionAdsorptionUp.OnValueChanged += (bool val) => lionAdsorptionUpToggle.isOn = val;



            GameObject lionHitUpObj = UIFactory.CreateToggle(row2, "lionHitUpToggle", out Toggle lionHitUpToggle, out Text lionHitUpToggleText);
            UIFactory.SetLayoutElement(lionHitUpObj, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            lionHitUpToggleText.text = "狮子命中优化";
            lionHitUpToggle.isOn = HeroConfig.lionHitUp.Value;
            lionHitUpToggle.onValueChanged.AddListener((bool val) => {
                HeroConfig.lionHitUp.Value = val;
            });
            HeroConfig.lionHitUp.OnValueChanged += (bool val) => lionHitUpToggle.isOn = val;


            GameObject row3 = UIFactory.CreateUIObject("OptionsRow3", contentPanel);
            UIFactory.SetLayoutElement(row3, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row3, false, false, true, true, 5, 2, 2, 2, 2);

            Text lionChainTimesLabel = UIFactory.CreateLabel(row3, "lionChainTimesLabel", "基础式连击打前{n}段");
            UIFactory.SetLayoutElement(lionChainTimesLabel.gameObject, minHeight: 25, minWidth: 80, flexibleWidth: 650);
            InputFieldRef lionChainTimesInput = UIFactory.CreateInputField(row3, "lionChainTimesInput", "狮子连击除数");
            UIFactory.SetLayoutElement(lionChainTimesInput.UIRoot, minHeight: 25, minWidth: 80, flexibleWidth: 650);
            lionChainTimesInput.Text = HeroConfig.lionChainTimes.Value.ToString();
            lionChainTimesInput.OnValueChanged += (string val) => {
                try
                {
                    if (int.TryParse(val, out int value))
                    {
                        HeroConfig.lionChainTimes.Value = value;
                    }
                }
                catch (Exception ex)
                {
                    GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
                }
            };
            HeroConfig.lionChainTimes.OnValueChanged += (int val) => {
                if (lionChainTimesInput != null && lionChainTimesInput.Component != null)
                    lionChainTimesInput.Text = val.ToString();
            };



            //Text lionChainTimesUpLabel = UIFactory.CreateLabel(row3, "lionChainTimesUpLabel", "进阶式连击打前{n}段");
            //UIFactory.SetLayoutElement(lionChainTimesUpLabel.gameObject, minHeight: 25, minWidth: 80, flexibleWidth: 650);
            //InputFieldRef lionChainTimesUpInput = UIFactory.CreateInputField(row3, "lionChainTimesUpInput", "狮子连击除数");
            //UIFactory.SetLayoutElement(lionChainTimesUpInput.UIRoot, minHeight: 25, minWidth: 80, flexibleWidth: 650);
            //lionChainTimesUpInput.Text = HeroConfig.lionChainTimesUp.Value.ToString();
            //lionChainTimesUpInput.OnValueChanged += (string val) => {
            //    try
            //    {
            //        if (int.TryParse(val, out int value))
            //        {
            //            HeroConfig.lionChainTimesUp.Value = value;
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
            //    }
            //};
            //HeroConfig.lionChainTimesUp.OnValueChanged += (int val) => {
            //    if (lionChainTimesUpInput != null && lionChainTimesUpInput.Component != null)
            //        lionChainTimesUpInput.Text = val.ToString();
            //};



            GameObject row4 = UIFactory.CreateUIObject("OptionsRow4", contentPanel);
            UIFactory.SetLayoutElement(row4, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(row4, false, false, true, true, 5, 2, 2, 2, 2);


            Text cangJueAngleTitle = UIFactory.CreateLabel(row4, "cangJueAngleTitle", "狮子拳击角度: " + HeroConfig.cangJueAngle.Value.ToString());
            GameObject cangJueAngleSliderObj = UIFactory.CreateSlider(row4, "cangJueAngleSlider", out Slider cangJueAngleSlider);
            UIFactory.SetLayoutElement(cangJueAngleTitle.gameObject, minHeight: 25, minWidth: 85);
            UIFactory.SetLayoutElement(cangJueAngleSliderObj, minHeight: 25, minWidth: 150);
            cangJueAngleSlider.value = HeroConfig.cangJueAngle.Value;
            cangJueAngleSlider.minValue = 1f;
            cangJueAngleSlider.maxValue = 180f;
            cangJueAngleSlider.onValueChanged.AddListener((float val) => {
                HeroConfig.cangJueAngle.Value = val;
                cangJueAngleTitle.text = "狮子拳击角度: " + val.ToString("0.00");
            });



            Text cangJueRadiusTitle = UIFactory.CreateLabel(row4, "cangJueRadiusTitle", "狮子拳击距离: " + HeroConfig.cangJueRadius.Value.ToString());
            InputFieldRef cangJueRadiusInput = UIFactory.CreateInputField(row4, "cangJueRadiusInput", "持续时间");
            UIFactory.SetLayoutElement(cangJueRadiusInput.UIRoot, minHeight: 25, minWidth: 100, flexibleWidth: 650);
            cangJueRadiusInput.Text = HeroConfig.cangJueRadius.Value.ToString();
            cangJueRadiusInput.OnValueChanged += (string val) => {
                try
                {
                    if (float.TryParse(val, out float value))
                    {
                        // 限制小数点后2位
                        float roundedValue = (float)Math.Round(value, 2);
                        HeroConfig.cangJueRadius.Value = roundedValue;

                        // 更新输入框显示（避免无限循环）
                        string formattedValue = roundedValue.ToString("F2");
                        if (cangJueRadiusInput.Text != formattedValue)
                        {
                            cangJueRadiusInput.Text = formattedValue;
                        }

                        // 更新标题显示
                        cangJueRadiusTitle.text = "狮子拳击距离: " + formattedValue;
                    }
                }
                catch (Exception ex)
                {
                    GuGuCore.LogWarning($"解析输入值错误: {ex.Message}");
                }
            };




        }
    }

    // 无视距离吸附
    [HarmonyPatch(typeof(CArgBase), "CrtArgDestPosDirPlane")]
    public class CangjueAttackPos
    {

        public static bool Prefix(CSkillBase skill, Vector3 pos, Vector3 dir, float dis, int angle,ref Vector3 __result)
        {

          //  BepInPluginLoader.Log.LogWarning($"CrtArgDestPosDirPlane  {skill.SkillID}");
            // 冲刺不能吸附
            if (HeroConfig.lionAdsorptionUp.Value && AimConfig.slientAim.Value && Aim.Aim.bestTarget.targetObject != null &&
                   Aim.Aim.IsValidTargetForAiming(Aim.Aim.bestTarget.targetObject)  && skill.SkillID != 1310)
            {
                __result = Aim.Aim.bestTarget.position;
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(CArgBase), "LionAttackSearchEnemy")]
    public class CangjueSearch
    {

        public static bool Prefix(CSkillBase skill, float fRadius, float fAngle, Vector3 vCenterPos, int iNum, bool iCheckFly, bool iCheckLockStateFromSelf)
        {

            if (HeroConfig.lionAdsorptionUp.Value )
            {
                fRadius = 50f;
                fAngle = 180;
                iCheckFly = false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(WinkPosCartoon), "EnableCtrl")]
    public class WinkPosDirect
    {

        public static bool Prefix(CSkillBase skill, Vector3 end, float totalTime, float speed, List<float> shapeargs, List<ServerDefine.FightType> ignoreTypeLst, GO_ENUM.ATT_SHAPE dashshape = GO_ENUM.ATT_SHAPE.ATT_SHAPE_LINE, float acceleration = 0f, float decrease = 0f, GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ALL, bool hitOver = true, bool bWaitOverTime = false, float upSpeed = 0f)
        {

          //  BepInPluginLoader.Log.LogWarning($"WinkPosCartoon  {skill.SkillID}");
          // shift的冲刺不能吸附
            if (HeroConfig.lionAdsorptionUp.Value && skill.SkillID != 1310)
            {
                end = Aim.Aim.bestTarget.point;
            }
            return true;
        }
    }

    // 自由操控
    [HarmonyPatch(typeof(CActionBase), "ForbidOp")]
    public class ForbidOp
    {

        public static bool Prefix(CSkillBase skill, bool isForbidMove, bool isForbidRotate)
        {
            if (HeroConfig.lionViewUp.Value) {
                isForbidMove = false;
                isForbidRotate = false;

            }
            return true;
        }
    }

    // 优化命中判定
    [HarmonyPatch(typeof(DirectPosCartoon), "EnableCtrl")]
    public class CanJueEnhanceAOE
    {
        public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 end, List<float> shapeargs, GO_ENUM.ATT_SHAPE attshape = GO_ENUM.ATT_SHAPE.ATT_SHAPE_SECTOR, GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ALL, bool pierceStatic = false, bool explosion = false, GO_ENUM.EXT_CHECK extCheck = GO_ENUM.EXT_CHECK.CRT_EXTCHECK_NONE, bool multipleExplode = true, int explosionDelay = 10)
        {
            if (HeroConfig.lionHitUp.Value) {
                if ((skill.SkillID <= 1336 && skill.SkillID >= 1329) || skill.SkillID == 1434) {
                    explosion = true;
                    multipleExplode = true;
                    explosionDelay = 0;

           
                }
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(DirectPosCartoon), "CheckAllTarget")]
    public class CanJueEnhanceAOECheck
    {
        public static bool Prefix(CSkillBase skill,ref DirectPosCartoon __instance)
        {
            if (HeroConfig.lionHitUp.Value)
            {
                if ((skill.SkillID <= 1336 && skill.SkillID >= 1329) || skill.SkillID == 1434)
                {
                    var list = new Il2CppSystem.Collections.Generic.List<float>();
                    list.Add(HeroConfig.cangJueRadius.Value);
                    list.Add(HeroConfig.cangJueRadius.Value);
                    list.Add(HeroConfig.cangJueAngle.Value);
                    list.Add(HeroConfig.cangJueAngle.Value);
                    __instance.m_shapeargs = list;
                }
            }
            return true;
        }
    }




    // 去除禁止交互
    [HarmonyPatch(typeof(CActionBase), "ForbidInteraction")]
    public class ForbidRevert
    {
        public static bool Prefix(CSkillBase skill)
        {
            if (HeroConfig.lionUp.Value)
            {
                return false;
            }
            return true;
        }
    }

    // 无条件打控制
    [HarmonyPatch(typeof(CArgBase), "CheckMonsterType")]
    public class NoConditionShakeMonster
    {
        public static bool Prefix(CSkillBase skill, ServerDefine.FightType fightType, int pid,ref bool __result)
        {
            if (HeroConfig.lionUp.Value)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(CActionBase), "ShakeVitMonsterHead")]
    public class EnhancedShake
    {
        [HarmonyPrefix]
        public static bool SuperShake(
            ref float offsetAngle,
            ref float shakeAngle,
            ref float shakeTimes,
            ref float shakeTime)
        {
            if (!HeroConfig.lionUp.Value)
                return true;

            // ⭐ 增强震动效果
            shakeAngle = 180.0f;    // 45度（原版12度）
            shakeTime = 10f;      // 1秒（原版0.1秒）

            return true;
        }
    }


    //[HarmonyPatch(typeof(CActionBase), "SetSkillCacheIntPara")]
    //public class CActionBasePatch
    //{
    //    public static bool Prefix(CSkillBase skill,ref int num)
    //    {
    //        if (skill.SkillID == 1330) {
    //            num = 2;
    //        }
    //        return true;
    //    }
    //}

   
}
