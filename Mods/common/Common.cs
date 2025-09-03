using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BulletChange;
using GuGuMod.Mods.configs;
using HarmonyLib;
using HeroCameraName;
using Il2CppSystem.Diagnostics;
using Item;
using KinematicCharacterController;
using OCDrop;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Linq;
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

        [HarmonyPatch(typeof(ReloadBulletCom), "CanReloadBullet")]
        public class CanReloadBullet
        {
            public static bool Prefix(out ReloadBulletType msg, ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value)
                {
                    msg = ReloadBulletType.NoReloadSkill;
                    __result = false;
                }
                else
                {
                    msg = ReloadBulletType.FreeBullet;
                    __result = true;
                }

                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(NewItemCache), "GetItemProp")]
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
                if (AttributeConfig.bulletSpeedUp.Value) {
                    __result.BulletSpeed = AttributeConfig.bulletSpeed.Value;
                }

                // 攻击距离
                __result.AttDis = AttributeConfig.attDis.Value;
                __result.AttDistance = AttributeConfig.attDis.Value;


            }
        }

                // Token: 0x0200002C RID: 44
        [HarmonyPatch(typeof(CCartoonBase), "GetVictimPierceCost")]
        public class pierce
        {
            // Token: 0x06000069 RID: 105 RVA: 0x00004F6A File Offset: 0x0000316A
            public static bool Prefix(CSkillBase skill, int targetID, ref int __result)
            {
                if (AttributeConfig.Pirece.Value)
                {
                    __result = -1;
                    return false;
                }
                return true;
            }

            // Token: 0x0600006A RID: 106 RVA: 0x00004F79 File Offset: 0x00003179
            public pierce()
            {
            }
        }

        [HarmonyPatch(typeof(NewItemCache), "GetItemProp")]
        public class ItemHack
        {
            // Token: 0x0600005F RID: 95 RVA: 0x00004E3C File Offset: 0x0000303C
            public static void Postfix(int itemid, ref NewItemProp __result)
            {
                __result.Enable = 1;

                if (AttributeConfig.attSpeed.Value)
                {

                    Il2CppSystem.Collections.Generic.List<int> list = new Il2CppSystem.Collections.Generic.List<int>(4);
                    list.Add(AttributeConfig.attSpeedval.Value);
                    list.Add(0);
                    list.Add(0);
                    list.Add(AttributeConfig.attSpeedval.Value);
                    __result.AttSpeed = list;
                }
            }

            // Token: 0x06000060 RID: 96 RVA: 0x00004EFC File Offset: 0x000030FC
            public ItemHack()
            {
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

        [HarmonyPatch(typeof(CSkillBase), "sendCostBullet")]
        class sendCostBulletHook
        {
            public static bool Prefix(bool specialHandleFor9214)
            {
                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(WeaponPerformanceObj), "ModifyBulletInPack")]
        class ModifyBulletInPackHook
        {
            public static bool Prefix(int changeCount, int beforeChangeCount, int maxamount, bool needShowMsg = true)
            {
                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(WeaponPerformanceObj), "ModifyBulletInMagzine")]
        class ModifyBulletInMagzineHook
        {
            public static bool Prefix(int changeCount, int PreMag = 0)
            {
                return !AttributeConfig.infiniteAmmo.Value;
            }
        }

        [HarmonyPatch(typeof(WeaponPerformanceObj), "DeputySkillCanAttackOnce")]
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
        [HarmonyPatch(typeof(WeaponPerformanceObj), "CanFlowingLightPFAttackOnce")]
        class CanFlowingLightPFAttackOnceHook
        {
            public static bool Prefix(ref bool __result)
            {
                if (AttributeConfig.infiniteAmmo.Value) {
                    __result = true;
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(WeaponPerformanceObj), "CanAttackOnce")]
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
         这个只有摧妖右键有效
         */
        [HarmonyPatch(typeof(CArgBase), "GetScatterRadius")]
        public class TuiYaoScatterHack
        {
            public static bool Prefix(CSkillBase skill, ref float __result)
            {
                if (AttributeConfig.radiusUp.Value )
                {
                    __result = AttributeConfig.radius.Value;
                    return false;
                }
                return true;
            }
        }
        /**
         这个用来修复显示的效果，不至于全屏爆炸特效
         */
        [HarmonyPatch(typeof(CArgBase), "GetSkillScaleByRadius")]
        public class ViewScatterFixHack
        {
            public static bool Prefix(CSkillBase skill, ref Vector3 __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = new Vector3(1f, 1f, 1f);
                    return false;
                }
                return true;
            }
        }

        /**
         踏空跳
         */
        [HarmonyPatch(typeof(HeroMoveManager), "OnStartJump")]
        public class AirJumpHack
        {
            public static bool Prefix(bool pass, float speed)
            {
                if (AttributeConfig.airJump.Value)
                {
                    HeroMoveManager.Jump(true, true);
                    HeroMoveManager.HMMJS.OnJump(true);
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(OCGloveTimer.SubGloveTimer), "EnableTimer")]
        public class GloveTime1
        {

            public static void Postfix()
            {
                if (NewPlayerManager.MonsterLst.Count > 0)
                {
                    Input.GetKey(KeyCode.Mouse0);
                }
            }
        }

        [HarmonyPatch(typeof(CArgBase), "GetWeaponAttackDis")]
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

    }
}
