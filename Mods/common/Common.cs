using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BulletChange;
using DYPublic;
using GuGuMod.Mods.Aim;
using GuGuMod.Mods.configs;
using GuGuMod.Tests;
using HarmonyLib;
using HeroAttState;
using HeroCameraName;
using HeroMoveState;
using Il2CppSystem.Diagnostics;
using Item;
using KinematicCharacterController;
using OCDrop;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static ak.wwise.core;
using static ProBuilder2.Examples.IcoBumpin;

namespace GuGuMod.Mods.common
{
    class Common:BaseMod
    {

        public void FixedUpdate()
        {
            if (AttributeConfig.airWall.Value)
            {
                UnityEngine.Object.Destroy(GameObject.Find("AirWall"));
            }

          
           
      
        }





        [HarmonyPatch(typeof(KinematicCharacterMotor), "CheckIfColliderValidForCollisions")]
        public class ColliderBody
        {
           
            public static bool Prefix(Collider coll, ref bool __result)
            {
                //
                if (AttributeConfig.noCollider.Value && Input.GetKey(KeyCode.LeftControl) && !coll.name.Contains(GameSceneManager.curSceneID.ToString()) && !coll.name.Contains("ground") && !coll.name.Contains("Terrain") && !coll.name.Contains("boxcolloder") && !coll.name.Contains("stairs") && !coll.name.Contains("shelf") && !coll.name.Contains("floor") && !coll.name.Equals("terrain") && !coll.tag.Equals("desert"))
                {
                    __result = false;
                }
                else if (coll.tag.Equals("Controller"))
                {
                    __result = false;
                }
                else
                {
                    __result = true;
                }
                return false;
            }
        }
        [HarmonyPatch(typeof(s2cnetwar), "C2GSBreakRescue")]
        public class DontBreakRescue
        {
          
            public static bool Prefix(int iRescuer, int iTarget)
            {
                return false;
            }
        }
        [HarmonyPatch(typeof(CameraCtrl), "Recoil")]
        public class NoRecoil
        {
            public static bool Prefix()
            {
                return false;
            }
        }

        [HarmonyPatch(typeof(FPSCamMotionCtrl), "ApplyBoomCameraShake")]
        public class Shake
        {
            public static bool Prefix(float py, float roll)
            {
                return !AttributeConfig.shake.Value;
            }
        }

        [HarmonyPatch(typeof(FPSCamMotionCtrl), "CustomCameraShake")]
        public class Shake1
        {
           
            public static bool Prefix(float fShakeSpeed, float fShakeTime, Vector3 vShakeAmplitude)
            {
                return !AttributeConfig.shake.Value;
            }
        }

        [HarmonyPatch(typeof(BulletReloadCompoent), "CanReload")]
        public class CanReloadBullet
        {
            public static bool Prefix(out ReloadBulletType msg, string reloadReason, ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    msg = ReloadBulletType.NoConsume;
                    __result = false;
                }
                else
                {
                    msg = ReloadBulletType.NoConsume;
                    __result = true;
                }

                return !AttributeConfig.infiniteAmmo.Value;
            }
        }




        [HarmonyPatch(typeof(ItemPropCache), "GetPropByItem")]
        public class GetItemProp
        {
            public static void Postfix(int itemid, ref NewItemProp __result)
            {
                if (__result == null) {
                    return;
                }


                //无限子弹
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    __result.CurBullet = __result.MaxBullet;
                    __result.BulletUse = 0;
                    __result.ClientCurBullet = __result.MaxBullet;
                }

                // 子弹速度
                if (AttributeConfig.bulletSpeedUp.Value ) {
                    __result.BulletSpeed = AttributeConfig.bulletSpeed.Value;
                }

                // 攻击距离
                __result.AttDis = AttributeConfig.attDis.Value;
                __result.AttDistance = AttributeConfig.attDis.Value;

                // 缚妖改攻速打不出来子弹
                if (AttributeConfig.attSpeed.Value )
                {

                    if (__result.AttSpeed != null && __result.AttSpeed.Count >= 4)
                    {




                        // 方案A：直接修改倍率（最简单）
                        //  __result.AttSpeed[3] = (int)AttributeConfig.attSpeedRatio.Value * 10000;

                        // 或者方案B：创建新List保留原始基础值

                        //int baseValue = __result.AttSpeed[0];
                        //Il2CppSystem.Collections.Generic.List<int> list = new Il2CppSystem.Collections.Generic.List<int>(4);
                        //list.Add(baseValue);
                        //list.Add(0);
                        //list.Add(0);
                        //list.Add((int)AttributeConfig.attSpeedRatio.Value * 10000);
                        //__result.AttSpeed = list;

                        var list = __result.AttSpeed;  // 取出
                        list[3] = (int)(AttributeConfig.attSpeedRatio.Value * 10000);
                        __result.AttSpeed = list;      // 赋值回去，触发setter

                    }
                }

                // 准确度,这个同时代表了青鸾的散射程度
                if (__result.Accuracy != null && __result.Accuracy.Count >= 4)
                {
                    var list = __result.Accuracy;  // 取出
                    list[3] = (int)(10 * 10000);
                    __result.Accuracy = list;      // 赋值回去，触发setter
                }
            }
        }

   
        
        [HarmonyPatch(typeof(HeroAttackCtrl), "GetIsReload")]
        public class GetIsReload
        {
            public static bool Prefix(int itemid, ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                   
                    __result = false;
                }

                return !AttributeConfig.infiniteAmmo.Value;
            }
        }
        [HarmonyPatch(typeof(HeroEquipWeapon), "NotUseBullet")]
        public class NotUseBullet
        {
            public static bool Prefix(AttackSkillBase skill, ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    __result = true;
                }

                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(CSkillBase), "ConsumeBullet")]
        class sendCostBulletHook
        {
            public static bool Prefix(bool specialHandleFor9214)
            {
                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(CWeaponPerformance), "ModifyBulletInPack")]
        class ModifyBulletInPackHook
        {
            public static bool Prefix(int changeCount, int beforeChangeCount, int maxamount, bool needShowMsg = true)
            {
                if (changeCount < 0)
                    return !AttributeConfig.infiniteAmmo.Value;
                else
                    return true;
            }
        }

        [HarmonyPatch(typeof(CWeaponPerformance), "ModifyBulletInMagzine")]
        class ModifyBulletInMagzineHook
        {
            public static bool Prefix(int changeCount, int PreMag = 0)
            {
                if (changeCount < 0)
                    return !AttributeConfig.infiniteAmmo.Value;
                else
                    return true;
            }
        }

        [HarmonyPatch(typeof(CWeaponPerformance), "DeputySkillCanAttackOnce")]
        class DeputySkillCanAttackOnceHook
        {
            public static bool Prefix(int performid, bool firstAtt,ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }
        //[HarmonyPatch(typeof(WeaponPerformanceObj), "CanFlowingLightPFAttackOnce")]
        //class CanFlowingLightPFAttackOnceHook
        //{
        //    public static bool Prefix(ref bool __result)
        //    {
        //        if (AttributeConfig.infiniteAmmo.Value) {
        //            __result = true;
        //            return false;
        //        }
        //        return true;
        //    }
        //}
        [HarmonyPatch(typeof(CWeaponPerformance), "CanAttackOnce")]
        class CanAttackOnceHook
        {
            public static bool Prefix(int performid, int performSid,ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }


        /**
         技能通用修改
          返回值为 int 类型
         */
        [HarmonyPatch]
        public class GetSkillItemAttrIntHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetSkillItemAttr", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(int)
                });
            }
            public static bool Prefix(CSkillBase skill, STR_ENUM.INFO_PROP_LIST attr, ref int __result)
            {
                //伤害间隔 
                if (attr == STR_ENUM.INFO_PROP_LIST.DamInterval && AttributeConfig.damintervalUp.Value) {

                    __result = AttributeConfig.daminterval.Value;
                    return false;
                }

                if (attr == STR_ENUM.INFO_PROP_LIST.KeepTime && AttributeConfig.keepTimeUp.Value)
                {
                    __result = AttributeConfig.keepTime.Value;
                    return false;
                }

                // 这里是仓绝攻速
                if (attr == STR_ENUM.INFO_PROP_LIST.ExplodeDelay && HeroConfig.lionUp.Value)
                {
                    __result = (int) ((HeroConfig.cangJueAttSpeed.Value - 1) * 100);
                    return false;
                }

                // 最大目标数量
                if (attr == STR_ENUM.INFO_PROP_LIST.MaxTarget && AttributeConfig.radiusUp.Value) {
                    __result = 99;
                    return false;
                }

               


                return true;
            }
        }
        /**
         技能通用修改
          返回值为 float 类型
         */
        [HarmonyPatch]
        public class GetSkillItemAttrFloatHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetSkillItemAttr", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(float)
                });
            }
            public static bool Prefix(CSkillBase skill, STR_ENUM.INFO_PROP_LIST attr, ref float __result)
            {
                bool isDashSkill = (skill.SkillID == 1310);
                //范围
                if (attr == STR_ENUM.INFO_PROP_LIST.Radius)
                {
                    //兔子的飞剑数量，这个被和谐了
                    if (skill.SkillID == 1312 || skill.SkillID == 1313) {
                        return true;
                    }
                
                    if (isDashSkill)
                    {
                        if (AttributeConfig.dashUp.Value)
                        {
                            __result = AttributeConfig.dashDis.Value;
                            return false;
                        }
                    }
                    else if (AttributeConfig.radiusUp.Value)
                    {
                        __result = AttributeConfig.radius.Value;
                        return false;
                    }
                }

                //攻击距离
                if (attr == STR_ENUM.INFO_PROP_LIST.AttDis || attr == STR_ENUM.INFO_PROP_LIST.AttDistance) {
                   __result = isDashSkill ? AttributeConfig.dashDis.Value : AttributeConfig.attDis.Value;
                    return false;
                }

                if (attr == STR_ENUM.INFO_PROP_LIST.BulletSpeed && AttributeConfig.bulletSpeedUp.Value) {
                    __result = AttributeConfig.bulletSpeed.Value;
                }



                return true;
            }
        }

        /**
         这个是 哟哟和仓绝 吸纳记得
         */
        [HarmonyPatch(typeof(CArgBase), "GetScaleByOriginSize")]
        public class YoYoScatterHack
        {
            public static bool Prefix(float originR, float targetR, ref Vector3 __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = new Vector3(1f,1f,1f);
                    return false;
                }
                return true;
            }
        }
        /**
         这个用来修复显示的效果，不至于全屏爆炸特效
         */
        [HarmonyPatch(typeof(CArgBase), "GetSkillDamageRadius")]
        public class GetSkillDamageRadiusHook
        {
            public static bool Prefix(CSkillBase skill, float customR, ref Vector3 __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = new Vector3(1f,1f,1f);
                    return false;
                }

                return true;
            }
        }


        /**
         踏空跳
         */
        [HarmonyPatch(typeof(CharacterMotionManager), "OnStartJump")]
        public class AirJumpHack
        {
            public static bool Prefix(bool pass, float speed, string reason)
            {
                if (AttributeConfig.airJump.Value)
                {
                    CharacterMotionManager.Jump(true, true);
                    CharacterMotionManager.HMMJS.OnJump(true);
                    return false;
                }
                return true;
            }
        }
        /*-------------------------------👇 毒手套修改 👇-----------------------------------*/
        //// 手套自动右键
        
        [HarmonyPatch(typeof(OCGloveTimer), "CheckReadyToBuff")]
        public class AutoTriggerEnhancement
        {
            public static void Postfix(bool __result)
            {
                
                    try
                    {
                        // 直接设置增强时间
                        var heroObj = HeroCtrlMgr.HeroObj;
                        if (heroObj?.GloveTimerCom != null)
                        {
                            heroObj.GloveTimerCom.maxIntensifyTime = float.MaxValue;
                            heroObj.GloveTimerCom.SetIntensifyTime(float.MaxValue);

                        }
                    }
                    catch { }
                
            }
        }

        [HarmonyPatch(typeof(TraceIntensifyLineCartoon), "EnableCtrl")]
        public class GloveRedius
        {
            public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 end, int pierce, float distance, GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ALL, UnityEngine.Object effect = null, float radius = 0.2f, bool lockTeamer = false, bool canStopLaserMusic = false, bool needCheckBuff = false)
            {

                if (AttributeConfig.radiusUp.Value) {
                    radius = AttributeConfig.radius.Value;
                }
                return true;
            }
        }

        // 龙息QTE，失败自动成功
        [HarmonyPatch(typeof(QTESaveObject), "SetQTEFail")]
        public class QTESaveObjectSuccess
        {
            public static bool Prefix(ref QTESaveObject __instance)
            {
                __instance.SetQTESuccess();
                return false;
            }
        }   



        /*-------------------------------👆 毒手套修改 👆-----------------------------------*/


        [HarmonyPatch(typeof(CArgBase), "GetWeaponAttDis")]
        public class AttDisHack
        {
            public static void Postfix(CSkillBase skill, ref float __result)
            {
                __result = AttributeConfig.attDis.Value;
            }
        }


        [HarmonyPatch(typeof(DropManager), "AddAutoPickItem")]
        public class PickUpRadiusHack
        {
            public static void Postfix(int ObjID, OCDropBase drop)
            {
                drop.AutoPickRange = AttributeConfig.pickUpRadius.Value;
            }
        }



        [HarmonyPatch(typeof(CActionBase), "SkillForbid")]
        public class SkillForbid
        {
            public static bool Prefix(CSkillBase skill, bool enable, int forbidRule)
            {
              //  BepInPluginLoader.Log.LogWarning($"skill {skill.SkillID}");
          
                return false;
            }
        }


        // 王蛇，暴击
        [HarmonyPatch(typeof(CArgBase), "IsCrazyShoot")]
        public class IsCrazyShoot
        {
            public static bool Prefix(CSkillBase skill,ref bool __result)
            {
                if ( AttributeConfig.radiusUp.Value) {
                    __result = true;
                    return false;
                }

                return true;
            }
        }
        [HarmonyPatch(typeof(CArgBase), "CheckHasInscription")]
        public class CheckHasInscription
        {
            public static bool Prefix(CSkillBase skill, int sid, ref bool __result)
            {
                // 王蛇机瞄出弱点
                if (AttributeConfig.radiusUp.Value && sid == 13115)
                {
                    __result = true;
                    return false;
                }

                // 速射弓，追踪箭
                //if (AttributeConfig.radiusUp.Value && sid == 13111) {
                //    __result = true;
                //    return false;
                //}

                return true;
            }
        }



        // 示缺 是否开镜
        [HarmonyPatch(typeof(CArgBase), "IsOpenIronSnipe")]
        public class IsOpenIronSnipe
        {
            public static bool Prefix(CSkillBase skill, ref bool __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }
        // 狙击枪+王蛇 是否开镜
        [HarmonyPatch(typeof(CArgBase), "IsOpenSnipe")]
        public class IsOpenSnipe
        {
            public static bool Prefix(CSkillBase skill, ref bool __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }
        // 棱刺开镜
        [HarmonyPatch(typeof(CArgBase), "GetNowIsOnSnipe")]
        public class GetNowIsOnSnipe
        {
            public static bool Prefix(CSkillBase skill, ref bool __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }

        //// 碎玉/兔子大招，射多少剑
        //[HarmonyPatch(typeof(CArgBase), "GetContinueCount")]
        //public class GetContinueCount
        //{
        //    public static bool Prefix(CSkillBase skill, ref int __result)
        //    {
        //        if (skill.SkillID != 1312) {
        //            __result = 999999;
        //            return false;
        //        }
        //        return true;
        //    }
        //}



        // 太子手雷不反弹
        [HarmonyPatch(typeof(ThrowByPowerCartoon), "EnableCtrl")]
        public class ThrowByPowerCartoonInstantBoom
        {
            public static bool Prefix(
                CSkillBase skill,
                Vector3 start,
                Vector3 dir,
                float speed,
                float radius,
                Vector3 upForce,
                ref Vector2 bounciness,
                ref int delayTrigger,           // ✅ ref 参数
                ref bool hitOver,                // ✅ ref 参数
                ref bool hitStaticOver,          // ✅ ref 参数
                UnityEngine.Object grenade,
                float liveTime,
                UnityEngine.Object grenadeEffect,
                float effectLiveTime,
                float innerRadius,               // ❌ 去掉默认值
                ref int pierce,                      // ❌ 去掉默认值
                bool ignoreMonster,              // ❌ 去掉默认值
                Vector2 hitUnitBounciness,       // ❌ 去掉默认值
                GO_ENUM.OBJ_TYPE targettype,
                ref GO_ENUM.HIT_OVER_TYPE hitovertype,  // ✅ ref 参数，❌ 去掉默认值
                float changeRadius,              // ❌ 去掉默认值
                float maxRadius,                 // ❌ 去掉默认值
                bool ignorePetrochemical,        // ❌ 去掉默认值
                ref int iTriggerBullet,              // ❌ 去掉默认值
                bool ignoreShield,               // ❌ 去掉默认值
                float checkWeaknessAngle,        // ❌ 去掉默认值
                float checkWeaknessDis,          // ❌ 去掉默认值
                bool canPierceWeakness,          // ❌ 去掉默认值
                float hitFallAcc,                // ❌ 去掉默认值
                float verticalThreshold)         // ❌ 去掉默认值
            {
                // 只在手雷技能时生效
                if (skill?.SkillID == 1410)
                {
                    pierce = 2;
                    bounciness = new Vector2(0f, 0f);
                    delayTrigger = delayTrigger / 2;
                    // hitOver = true;
                    // hitStaticOver = true;
                    //  hitovertype = GO_ENUM.HIT_OVER_TYPE.HIT_OVER_NORMAL;
                    // delayTrigger = 0;  // 立即爆炸
                }

                return true;  // 继续执行原方法
            }
        }


     


    }
}
