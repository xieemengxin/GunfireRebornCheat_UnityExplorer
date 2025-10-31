using DataHelper;
using GuGuMod.Mods.configs;
using HarmonyLib;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static UnityEngine.Rendering.PostProcessing.MultiScaleVO;

namespace GuGuMod.Mods.Heros
{
    class HeroHook
    {
       


        /**
         很多技能会通过这个取值
         */
        [HarmonyPatch(typeof(CArgBase), "GetSkillCustomArg")]
        public class GetSkillCustomArg
        {
            public static void Postfix(CSkillBase skill, string key, ref int __result)
            {

                //BepInPluginLoader.Log.LogWarning(string.Format("技能ID: {0}  属性Key：{1}  属性值：{2}", skill.SkillID, key, __result));
                if (HeroConfig.owlUp.Value && HeroConfig.owlTopE.Value) {
                    // 释放E时空槽位的个数
                    if ("EmptyGroove".Equals(key))
                    {
                        __result = 4;
                    }

                    // 释放E的等级，满级是4
                    if ("Comb".Equals(key))
                    {
                        __result = 4;
                    }
                }

            }
        }


        //判断灵佑 
        [HarmonyPatch(typeof(CArgBase), "CheckHasBenediction")]
        public class CheckHasBenediction
        {
            public static bool Prefix(CSkillBase skill, int bid, ref bool __result)
            {
                //占星获得与上次一致的星象
                if (HeroConfig.owlUp.Value && (bid == 13544 || bid == 13543 || bid == 13545 || bid == 13549)) {
                    __result = true;
                    return false;
                }

                //璃
                if (HeroConfig.liUp.Value && (bid == 13534 || bid == 13529 || bid == 13528 || bid == 13527))
                {
                    __result = true;
                    return false;
                }

                //小九导弹连发
                if (HeroConfig.xiaoJiu_Missel_nocd.Value && (bid == 13540 || bid == 13541 || bid == 13542 || bid == 13548))
                {
                    __result = true;
                    return false;
                }

                //墨球
                if (HeroConfig.moqiuUp.Value && (bid == 13554 || bid == 13555 || bid == 13556 || bid == 13557)) {
                    __result = true;
                    return false;
                }

                if (HeroConfig.Ling_executeNoDemand.Value && (bid == 13550 || bid == 13551 || bid == 13552 || bid == 13553 || bid == 13558 || bid == 13559))
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }

        //判断天赋
        [HarmonyPatch(typeof(CArgBase), "CheckHasTalent")]
        public class CheckHasTalent
        {
            public static bool Prefix(CSkillBase skill, int sid, ref bool __result)
            {
                if (HeroConfig.owlUp.Value &&( (sid >= 3201 && sid <= 3218) || (sid >= 5028 && sid <= 5030)))
                {
                    __result = true;
                    return false;
                }

               if (HeroConfig.liUp.Value && ((sid >= 3101 && sid <= 3113) || (sid >= 3115 && sid <= 3120) || (sid >= 5022 && sid <= 5024) || (sid >= 5423 && sid <= 5424)))
                {
                    __result = true;
                    return false;
                }


                //小九导弹连发
                if (HeroConfig.xiaoJiu_Missel_nocd.Value && ((sid >= 3301 && sid <= 3318) || (sid >= 5025 && sid <= 5027) || (sid >= 5426 && sid <= 5429))) {
                    __result = true;
                    return false;
                }


                //墨球
                if (HeroConfig.moqiuUp.Value && ((sid >= 3601 && sid <= 3618) || (sid == 5031 || sid == 5035 || sid == 5036 || sid == 5430)))
                {
                    __result = true;
                    return false;
                }

                //凛
                if (HeroConfig.Ling_executeNoDemand.Value && ((sid >= 3501 && sid <= 3519)|| (sid >= 5032 && sid <= 5034)))
                {
                    __result = true;
                    return false;
                }


                return true;
            }
        }



        //判断天赋
        [HarmonyPatch(typeof(CArgBase), "CheckHasState")]
        public class CheckHasState
        {
            public static bool Prefix(CSkillBase skill, int sid, ref bool __result)
            {
                //小九导弹无CD
                if (HeroConfig.xiaoJiu_Missel_nocd.Value && sid == 32919) {
                    __result = true;
                    return false;
                }

                //玩家不会被击退
                if (sid == 1044)
                {
                    __result = false;
                    return false;
                }

                //玩家不会受减速
                if (downSpeedState.Contains(sid))
                {
                    __result = false;
                    return false;
                }
                // 腐蚀碎片，免疫减速的
                if (noDownSpeedState.Contains(sid))
                {
                    __result = true;
                    return false;
                }

                return true;
            }
        }

        // 减速状态
        private static List<int> downSpeedState = new List<int>() { 1003, 1011, 1012, 1111, 1205,1211, 1253, 1320, 1620,1860,32938, 20027 };
        // 免疫减速状态
        private static List<int> noDownSpeedState = new List<int>() { 1195,1196,1197 };

        [HarmonyPatch(typeof(GOStateCache), "HasStateSID")]
        public class HasStateSIDHook
        {
            public static bool Prefix(int statesid, ref bool __result)
            {

                //玩家不会被击退
                if (statesid == 1044) {
                    __result = false;
                    return false;
                }

                //玩家不会受减速
                if (downSpeedState.Contains(statesid))
                {
                    __result = false;
                    return false;
                }
                // 腐蚀碎片，免疫减速的
                if (noDownSpeedState.Contains(statesid)) {
                    __result = true;
                    return false;
                }


                    //小九导弹无CD
                    if (HeroConfig.xiaoJiu_Missel_nocd.Value && statesid == 32919)
                {
                    __result = true;
                    return false;
                }


                return true;
            }
        } 
        //[HarmonyPatch(typeof(ForbidManager), "IsForbidBySkill")]
        //public class IsForbidBySkill
        //{
        //    public static bool Prefix(int objID, int skillSID, int weaponID, ref bool __result)
        //    {
        //        __result = false;

        //        return false;
        //    }
        //}

        [HarmonyPatch(typeof(CArgBase), "GetTalentLevel")]
        public class GetTalentLevel
        {
            public static bool Prefix(CSkillBase skill, int sid, ref int __result)
            {
                talentdataclass talentData = DataHelper.TalentData.GetInstance().GetTalentData(sid);
                int maxLevel = talentData.UpLevel + 1;
                if (HeroConfig.owlUp.Value && ((sid >= 3201 && sid <= 3218) || (sid >= 5028 && sid <= 5030)))
                {
                    __result = maxLevel;
                    return false;
                }
                // 不能直接修改升级天赋  
                if (HeroConfig.liUp.Value && ((sid >= 3101 && sid <= 3120 && sid != 3115) || (sid >= 5022 && sid <= 5024) || (sid >= 5423 && sid <= 5424))) {
                    __result = maxLevel;
                    return false;
                }

                // 小九
                if (HeroConfig.xiaoJiu_Missel_nocd.Value && ((sid >= 3301 && sid <= 3318 ) || (sid >= 5025 && sid <= 5027) || (sid >= 5426 && sid <= 5429)))
                {
                    __result = maxLevel;
                    return false;
                }

                return true;
            }
        }

    


        [HarmonyPatch(typeof(CArgBase), "GetAttackerStateCount")]
        public class GetAttackerStateCount
        {

            public static void Postfix(CSkillBase skill, int stateSID, [Optional] Dictionary<int, int> dState, ref int __result)
            {
                if (HeroConfig.owlUp.Value && stateSID == 32763)
                {
                    __result = 99999;
                }

                if (HeroConfig.Ling_executeNoDemand.Value && stateSID == 33007) {
                    __result = 720;
                }
               

            }
        }



        [HarmonyPatch]
        public class GetAttackerPerformAttrIntHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetAttackerPerformAttr", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(int)
                });
            }
            public static bool Prefix(CSkillBase skill, int perform, STR_ENUM.INFO_PROP_LIST attr, ref int __result)
            {

                //伤害间隔 
                if (attr == STR_ENUM.INFO_PROP_LIST.DamInterval && AttributeConfig.damintervalUp.Value)
                {

                    __result = AttributeConfig.daminterval.Value;
                    return false;
                }

                if (attr == STR_ENUM.INFO_PROP_LIST.KeepTime && AttributeConfig.keepTimeUp.Value)
                {
                    __result = AttributeConfig.keepTime.Value;
                    return false;
                }

                //重复次数
                if (attr == STR_ENUM.INFO_PROP_LIST.AddStateTime && HeroConfig.monkeyUp.Value ) { 
                    __result = HeroConfig.monkeyRepeatNum.Value;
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
        public class GetAttackerPerformAttrFloatHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetAttackerPerformAttr", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(float)
                });
            }
            public static bool Prefix(CSkillBase skill, int perform, STR_ENUM.INFO_PROP_LIST attr, ref float __result)
            {
                bool isDashSkill = (skill.SkillID == 1310);
                //范围
                if (attr == STR_ENUM.INFO_PROP_LIST.Radius)
                {
                    //兔子的飞剑数量，这个被和谐了
                    if (skill.SkillID == 1312 || skill.SkillID == 1313)
                    {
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
                if (attr == STR_ENUM.INFO_PROP_LIST.AttDis || attr == STR_ENUM.INFO_PROP_LIST.AttDistance)
                {
                    __result = isDashSkill ? AttributeConfig.dashDis.Value : AttributeConfig.attDis.Value;
                    return false;
                }

                return true;
            }
        }


        /**
         任务技能通用修改
          返回值为 int 类型
         */
        [HarmonyPatch]
        public class GetSkillHeroAttrIntHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetSkillHeroAttr", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(int)
                });
            }
            public static bool Prefix(CSkillBase skill, STR_ENUM.BASIC_PROP_LIST attr, ref int __result)
            {
               
                
                return true;
            }
        }



        /**
         技能通用修改
          返回值为 int 类型
         */
        [HarmonyPatch]
        public class GetSkillVarCacheIntHook
        {
            private static MethodInfo TargetMethod()
            {
                return typeof(CArgBase).GetMethod("GetSkillVarCache", BindingFlags.Static | BindingFlags.Public).MakeGenericMethod(new Type[]
                {
                    typeof(int)
                });
            }
            public static bool Prefix(CSkillBase skill, string key, ref int __result)
            {
                if (HeroConfig.lionUp.Value) {
                    // 连击除数，默认是4，第四下特殊攻击
                    // 超过4之后，后续几下攻击没有动作
                    
                    if (key == "ChainTimes" ) {
                        // 基础式 1330
                        if (skill.SkillID == 1330) {
                            __result = HeroConfig.lionChainTimes.Value;
                            return false;
                        }

                        //// 进阶式
                        //if (skill.SkillID == 1336)
                        //{
                        //    __result = HeroConfig.lionChainTimes.Value;
                        //    return false;
                        //}

                    }
                   


                    //if (key == "PFSkillCount") {
                    //    __result = 9999;
                    //    return false;
                    //}
                }
                // 寒霜在地上转圈能打多少下
                if (AttributeConfig.radiusUp.Value && skill.SkillID == 9213 && key == "HitCount") {
                    __result = 999;
                }

                return true;
            }
        }
        // 充能时间
        [HarmonyPatch(typeof(ChargeCartoon), "EnableCtrl")]
        public class ChargeCartoonHook
        {
            public static bool Prefix(CSkillBase skill, int intervalTime, int maxChargeLevel, int perBulletCost, bool autoEnd, bool advanceEnd, UnityEngine.Object effect = null, bool halfEnd = false, float offsetTime = 0f, bool breaktips = true, UnityEngine.Object scanEffect = null, float scanAngle = 0f, float scanDistance = 0f, float minEffectScale = 1f, int maxScanNum = 0, int showEffectLevel = 0, int prepareTime = 0, bool hasLv0 = false, bool allowMaxChargeLowAmmo = false)
            {
                if (AttributeConfig.damintervalUp.Value)
                {
                    intervalTime = intervalTime / 100000;
                }

                return true;
            }
        }


        // 小鹿爆炸的范围
        [HarmonyPatch(typeof(CArgBase), "GetThrowBoomRadiusByShape")]
        public class GetThrowBoomRadiusByShapeHook
        {
            public static bool Prefix(CSkillBase skill, int iShape, float fDefault,ref float __result)
            {
                if (AttributeConfig.radiusUp.Value)
                {
                    __result = AttributeConfig.radius.Value;
                    return false;
                }

                return true;
            }
        }
 

    }
}
