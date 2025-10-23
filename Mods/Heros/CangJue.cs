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
            cangJueAttSpeedSlider.maxValue = 3f;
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
                __result = new Vector3
                {
                    x = Aim.Aim.bestTarget.position.x,
                    y = Aim.Aim.bestTarget.position.y + Aim.Aim.bestTarget.forward.y + 2f,
                    z = Aim.Aim.bestTarget.position.z
                };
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
                end = new Vector3
                {
                    x = Aim.Aim.bestTarget.position.x,
                    y = Aim.Aim.bestTarget.position.y + Aim.Aim.bestTarget.forward.y + 2f,
                    z = Aim.Aim.bestTarget.position.z
                };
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
                explosion = true;
                multipleExplode = true;
                explosionDelay = 0;
            }
            return true;
        }
    }


}
