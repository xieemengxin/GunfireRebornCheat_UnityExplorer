using Game;
using GameWorkDllNS;
using GuGuMod.Mods.configs;
using HarmonyLib;
using HeroCameraName;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using SkillBolt;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.UIElements;
using UnityEngine.Experimental.UIElements.StyleEnums;
using static Cinemachine.CinemachineOrbitalTransposer.HeadingTracker;
using Vector3 = UnityEngine.Vector3;


namespace GuGuMod.Mods.Aim
{
    class Aim:BaseMod
    {
        static string WEAKNESS_TAG = "Monster_Weakness";

        /// <summary>
        /// 最佳瞄准目标信息结构
        /// </summary>
        public struct BestAimTarget
        {
            public NewPlayerObject targetObject;   // 目标怪物对象
            public float screenCenterDistance;     // 距离屏幕中心距离（用于调试显示）
            public float worldDistance;            // 距离玩家距离（用于调试显示）
            public Vector3 point;
            public Vector3 position;
            public Vector3 foot;
            public Vector3 forward;
            public Vector3 weakPosition;
        }

        // 全局最佳目标缓存
        public static BestAimTarget bestTarget = new BestAimTarget();
        private static float _lastUpdateTime = 0f;
        private const float UPDATE_INTERVAL = 0.05f; // 50ms更新间隔，更快的响应


        // 遍历怪物列表，寻找最佳瞄准目标
        void Update()
        { 
            //float currentTime = Time.time;
            //if (currentTime - _lastUpdateTime < UPDATE_INTERVAL)
            //    return;

            //_lastUpdateTime = currentTime;
            FindBestAimTarget();
        }

        /// <summary>
        /// 查找最佳瞄准目标（使用屏幕坐标版本）
        /// </summary>
        private void FindBestAimTarget()
        {
            

            if (!AimConfig.slientAim.Value)
            {
                bestTarget.targetObject = null; // 功能关闭时清除目标
                return;
            }

            if (NewPlayerManager.MonsterLst == null || NewPlayerManager.MonsterLst.Count == 0)
            {
                bestTarget.targetObject = null; // 没有怪物时清除目标
                return;
            }

            Vector3 heroPos = CameraManager.MainCamera.position;
            float maxDistance = AimConfig.searchDis.Value;
            float maxFov = AimConfig.searchAngle.Value; // 使用FOV配置作为屏幕范围筛选
            float bestCenterDistance = maxFov; // 初始化为最大范围

            foreach (NewPlayerObject monster in NewPlayerManager.MonsterLst)
            {
                if (!IsValidTarget(monster))
                    continue;

                try
                {
                    Transform weakTrans = monster.BodyPartCom?.GetWeakTrans(true);
                    if (weakTrans == null)
                        continue;

                    // 转换为屏幕坐标（参考OldSlient实现）
                    Vector3 screenPoint = CameraManager.MainCameraCom.WorldToViewportPoint(weakTrans.position);
                    
                    // 后面的目标跳过
                    if (screenPoint.z <= 0)
                        continue;

                    // 计算距离屏幕中心的距离（参考OldSlient实现）
                    float centerDistance = Vector3.Distance(
                        new Vector3(0.5f, 0.5f, 0), 
                        new Vector3(screenPoint.x, screenPoint.y, 0)
                    );
                   
                    // 超出屏幕范围跳过
                    if (centerDistance > maxFov)
                        continue;

                    // 计算世界距离用于遮挡检测
                    Vector3 direction = weakTrans.position - heroPos;
                    float worldDistance = direction.magnitude;

                    // BepInPluginLoader.Log.LogWarning($"屏幕距离：{centerDistance}   世界距离: {worldDistance}");
                    // 距离检查
                    if (worldDistance > maxDistance)
                        continue;

                    // 遮挡检测（参考OldSlient的射线检测）
                    if (AimConfig.isBlocked.Value)
                    {
                        Ray ray = new Ray(heroPos, direction);
                        var hits = Physics.RaycastAll(ray, worldDistance);
                        
                        // 检查是否有遮挡物
                        bool isBlocked = hits.Any(hit => 
                            hit.collider.gameObject.layer == 0 || 
                            hit.collider.gameObject.layer == 30 || 
                            hit.collider.gameObject.layer == 31 || 
                            hit.collider.gameObject.tag == "Monster_Shield"
                        );
                        
                        if (isBlocked) 
                            continue;
                    }

                    // 找到更接近屏幕中心的目标
                    if (centerDistance < bestCenterDistance)
                    {
                        bestCenterDistance = centerDistance;

                        // 只存储目标对象，不计算具体坐标
                        bestTarget.targetObject = monster;
                        bestTarget.screenCenterDistance = centerDistance; // 存储屏幕距离用于调试显示
                        bestTarget.worldDistance = worldDistance;
                        Vector3 position2 = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true).position;
                        Vector3 forward = bestTarget.targetObject.BodyPartCom.gameTrans.forward;
                        Vector3 vector2 = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true).localScale;
                        Vector3 point = new Vector3(position2.x + 3f * forward.x, position2.y + vector2.y / 3f, position2.z + 3f * forward.z);
                        bestTarget.weakPosition = position2;
                        bestTarget.point = point;
                        bestTarget.position = new Vector3(position2.x, position2.y + vector2.y / 3f, position2.z);
                        bestTarget.foot = bestTarget.targetObject.BodyPartCom.gameTrans.position;
                        bestTarget.forward = forward;

                       
                    }
                }
                catch (Exception)
                {
                    // IL2CPP异常处理
                    continue;
                }
            }

        }

        /// <summary>
        /// 检查目标是否有效（参考OldSlient实现）
        /// </summary>
        private bool IsValidTarget(NewPlayerObject monster)
        {
            if (monster?.playerProp == null || monster.gameTrans == null)
                return false;

            // 检查死亡状态
            if (monster.playerProp.HP <= 0f || monster.playerProp.Dead == 1 || !monster.IsLive())
                return false;


            // 检查石化状态
            if (!AimConfig.lockPetrochemical.Value && monster.IsPetrochemical())
                return false;

            return true;
        }

        /// <summary>
        /// 实时计算最佳瞄准位置（替代原LockMonster）
        /// </summary>
        public static Vector3 GetBestAimPosition() { 


            Vector3 lockPos = new Vector3();
            lockPos = Vector3.zero;
            
            if (bestTarget.targetObject?.BodyPartCom == null)
                return lockPos;

            Transform weakTrans = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true);
            if (weakTrans == null)
                return lockPos;

            // 实时计算瞄准位置（优先弱点）
            if (AimConfig.isCheckMonsterWeakness.Value)
            {
                lockPos = weakTrans.position;
            }
            else
            {
                lockPos = bestTarget.targetObject.gameTrans.position;
            }

            // 应用Y轴偏移（参考OldSlient实现）
            Vector3 localScale = weakTrans.localScale;
            lockPos = new Vector3(
                lockPos.x, 
                lockPos.y + localScale.y / 4f, 
                lockPos.z
            );

            return lockPos;
        }

        /// <summary>
        /// 获取最佳目标ID（替代原LockMonsterRID）
        /// </summary>
        public static int GetBestTargetID()
        {
            if (bestTarget.targetObject?.playerProp == null)
                return 0;

            return bestTarget.targetObject.playerProp.ID;
        }

        /// <summary>
        /// 获取最佳目标对象ID
        /// </summary>
        public static int GetBestTargetObjectID()
        {
            if (bestTarget.targetObject == null)
                return 0;

            return bestTarget.targetObject.ObjectID;
        }

        /// <summary>
        /// 检查是否有有效的瞄准目标
        /// </summary>
        public static bool HasValidTarget()
        {
            return bestTarget.targetObject != null;
        }

        /// <summary>
        /// 获取目标详细信息（用于调试）
        /// </summary>
        public static string GetTargetInfo()
        {
            if (bestTarget.targetObject == null)
                return "No valid target";

            bool hasWeakness = bestTarget.targetObject.BodyPartCom?.GetWeakTrans(true) != null;
            return $"Target: ID={GetBestTargetID()}, Distance={bestTarget.worldDistance:F2}m, " +
                   $"ScreenDistance={bestTarget.screenCenterDistance:F4}, HasWeakness={hasWeakness}, Position: {bestTarget.position}";
        }

        /// <summary>
        /// 要射击的怪是不是存在
        /// </summary>
        public static bool IsValidTargetForAiming(NewPlayerObject target)
        {
            if (target?.playerProp == null )
                return false;

            return target.IsLive();
        }

        /**
         弱点放大
         */
        [HarmonyPatch(typeof(NewPlayerManager), "AddPlayer")]
        public class WeakResizeHook
        {
            public static void Postfix(int pid, NewPlayerObject pobj)
            {
                if (!AimConfig.weakReSize.Value)
                {
                    return;
                }
                if (!NewPlayerManager.IsMonster(pobj.ObjectID)) {
                    return;
                }


                //去盾
                Il2CppArrayBase<Component> comps = pobj.gameTrans.GetComponentsInChildren<Component>();
                foreach (Component comp in comps)
                {
                    if (comp.CompareTag(Tag.BronzeShield) || comp.CompareTag(Tag.Monster_Shield) || comp.CompareTag(Tag.StoneShield))
                    {
                        //销毁这个transform
                        Destroy(comp);
                    }

                }
                Il2CppArrayBase<CapsuleCollider> componentsInChildren = pobj.BodyPartCom.GetWeakTrans(false).GetComponentsInChildren<CapsuleCollider>();
                Il2CppArrayBase<BoxCollider> componentsInChildren2 = pobj.BodyPartCom.GetWeakTrans(false).GetComponentsInChildren<BoxCollider>();
                Il2CppArrayBase<SphereCollider> componentsInChildren3 = pobj.BodyPartCom.GetWeakTrans(false).GetComponentsInChildren<SphereCollider>();
                Il2CppArrayBase<CapsuleCollider> componentsInChildren4 = pobj.gameTrans.GetComponentsInChildren<CapsuleCollider>();
                Il2CppArrayBase<BoxCollider> componentsInChildren5 = pobj.gameTrans.GetComponentsInChildren<BoxCollider>();
                Il2CppArrayBase<SphereCollider> componentsInChildren6 = pobj.gameTrans.GetComponentsInChildren<SphereCollider>();
                foreach (CapsuleCollider capsuleCollider in componentsInChildren4)
                {
                    capsuleCollider.radius = AimConfig.weakSizeRate.Value; ;
                    capsuleCollider.height = 0.1f;
                    capsuleCollider.tag = "Monster_Weakness";
                    capsuleCollider.gameObject.tag = "Monster_Weakness";
                }
                foreach (BoxCollider boxCollider in componentsInChildren5)
                {
                    boxCollider.size = new Vector3(AimConfig.weakSizeRate.Value, AimConfig.weakSizeRate.Value, AimConfig.weakSizeRate.Value);
                    boxCollider.tag = "Monster_Weakness";
                    boxCollider.gameObject.tag = "Monster_Weakness";
                }
                foreach (SphereCollider sphereCollider in componentsInChildren6)
                {
                    sphereCollider.radius = AimConfig.weakSizeRate.Value;
                    sphereCollider.tag = "Monster_Weakness";
                    sphereCollider.gameObject.tag = "Monster_Weakness";
                }




            }
        }

        [HarmonyPatch(typeof(CArgBase), "CheckHitWeakness")]
        public class CheckHitWeakness
        {
            public static bool Prefix(CSkillBase skill, ref bool __result)
            {
                if (AimConfig.weakReSize.Value)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }
        // 缚妖专用的
        //[HarmonyPatch(typeof(CArgBase), "GetCameraDirPos")]
        //public class GetCameraDirPos
        //{
        //    public static bool Prefix(CSkillBase skill, float distance, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            __result = bestTarget.position;
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        // 这个实际替代了线性瞄准的方法
        [HarmonyPatch(typeof(CArgBase), "GetAimTargetPosition")]
        public class SightAccPosHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
            {
                //BepInPluginLoader.Log.LogWarning(GetTargetInfo());
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                  
                   
                   __result = bestTarget.position;
                    
                   return false;

                }
                return true;
            }
        }
        // 这里投掷物的落点计算
        [HarmonyPatch(typeof(CArgBase), "GetSceneCenterPosition")]
        public class GetSceneCenterPositionHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
            {
                //BepInPluginLoader.Log.LogWarning(GetTargetInfo());
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    // 实时计算瞄准位置


                    if (skill.SkillID == 1410)
                    {
                        __result = bestTarget.foot;
                    }
                    else {
                        __result = bestTarget.position;
                    }

                        return false;

                }
                return true;
            }
        }


        // IDA 无调用
        //[HarmonyPatch(typeof(CArgBase), "CrtArgSkillEndPos")]
        //public class CrtArgSkillEndPosHook
        //{
        //    public static bool Prefix(CSkillBase skill, ref Vector3 __result)
        //    {
        //        //BepInPluginLoader.Log.LogWarning(GetTargetInfo());
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            // 实时计算瞄准位置

        //            //__result = GetBestAimPosition();
        //            __result = bestTarget.position;
        //            return false;

        //        }
        //        return true;
        //    }
        //}

        //[HarmonyPatch(typeof(CArgBase), "CrtArgSightCentrePosByDis")]
        //public class SightCentrePosByDisHook
        //{
        //    public static bool Prefix(CSkillBase skill, float inner, float outside, float dis, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            //__result = GetBestAimPosition();
        //            __result = bestTarget.position;
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        [HarmonyPatch(typeof(CArgBase), "GetCurrentBulletPosition")]
        public class BulletCurPosHook
        {
            public static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {

                    __result = bestTarget.point;
                    return false;
                    
                }
                return true;
            }
        }

        //[HarmonyPatch(typeof(CArgBase), "CrtArgSightCentrePos")]
        //public class SightCentrePosHook
        //{
        //    public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            if (skill.SkillID == 1410)
        //            {
        //                // 实时获取怪物中心位置
        //                __result = new Vector3(bestTarget.foot.x, bestTarget.foot.y, bestTarget.foot.z);
        //            }
        //            else
        //            {
        //                Vector3 position = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true).position;
        //                Vector3 localScale = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true).localScale;
        //                __result = new Vector3(position.x, position.y + localScale.y / 4f, position.z);

        //            }
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        // 火麟右键 + 刺猬右键
        [HarmonyPatch(typeof(CArgBase), "CrtArgSightFakerAnglePos")]
        public class SightFakerAngleHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, float signangle, int maxindex, float offset, ref Vector3 __result)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    //__result = GetBestAimPosition();
                    __result = bestTarget.position;
                    return false;
                }
                return true;
            }
        }

        //[HarmonyPatch(typeof(CArgBase), "GetCameraCenterPosition")]
        //public class CameraCenterPosHook
        //{
        //    public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            // 实时计算瞄准位置
        //            //Vector3 aimPos = GetBestAimPosition();

        //            //Vector3 localScale = bestTarget.targetObject.BodyPartCom.GetWeakTrans(true).localScale;
        //            //    Vector3 forward = bestTarget.targetObject.gameTrans.forward;
        //            //    __result = new Vector3(aimPos.x + 3f * forward.x, aimPos.y + localScale.y / 4f, aimPos.z + 3f * forward.z);
        //            //    return false;
        //            __result = bestTarget.position;
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        //[HarmonyPatch(typeof(CArgBase), "GetCartoonStart")]
        //public class CartoonStartHook
        //{
        //    public static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            __result = bestTarget.position;
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        //[HarmonyPatch(typeof(CArgBase), "GetCartoonEnd")]
        //public class CartoonEndHook
        //{
        //    public static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            __result = bestTarget.position;
        //            return false;
        //        }
        //        return true;
        //    }
        //}

        [HarmonyPatch(typeof(CServerArg), "GetCurBulletFinalPos")]
        public class BulletFinalPosHook
        {
            public static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    __result = bestTarget.position;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(TraceLineCartoon), "GetEndPosition")]
        public class LineTracer
        {
            public static void Postfix(ref Vector3 __result, ref TraceLineCartoon __instance)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    __result = bestTarget.position;

                }

            }
        }

        [HarmonyPatch(typeof(TraceLineCartoon), "GetSpecialEndpos")]
        public class LineTracerSpecial
        {
            public static void Postfix(CSkillBase skill,ref Vector3 __result, ref TraceLineCartoon __instance)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    __result = bestTarget.position;

                }

            }
        }
        [HarmonyPatch(typeof(CActionBase), "NormalLockTarget")]
        public class NormalLockTarget
        {
            public static void Postfix(CSkillBase skill, Il2CppSystem.Collections.Generic.List<float> args, GO_ENUM.LockShape shape = GO_ENUM.LockShape.None)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                   IsValidTargetForAiming(bestTarget.targetObject)) { 
                    Il2CppSystem.Collections.Generic.List<int> list = new Il2CppSystem.Collections.Generic.List<int>();
                    list.Add(bestTarget.targetObject.ObjectID);
                    WarSelectTargetManager.m_instance.m_RangeMonsterList = list;
                }
            }
        }

        [HarmonyPatch(typeof(TraceIntensifyLineCartoon), "GetEndPos")]
        public class TraceIntensify
        {
          
            private static void Postfix(ref Vector3 __result, ref TraceIntensifyLineCartoon __instance)
            {
                if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
                   IsValidTargetForAiming(bestTarget.targetObject))
                {
                    // 实时计算瞄准位置
                    __result = bestTarget.position;

                }
            }
        }

        //[HarmonyPatch(typeof(CUnityUtility), "GetRayByScreenCenterPos")]
        //public class ScreenCenterRayHook
        //{
        //    public static bool Prefix(Camera camera, ref Ray __result)
        //    {
        //        if (AimConfig.slientAim.Value && bestTarget.targetObject != null &&
        //            IsValidTargetForAiming(bestTarget.targetObject))
        //        {
        //            // 实时计算瞄准位置
        //            Vector3 position = CameraManager.MainCamera.position;
        //            __result = new Ray(position, bestTarget.position - position);
        //            return false;

        //        }
        //        return true;
        //    }
        //}

        // 王蛇的连电索敌
        [HarmonyPatch(typeof(CActionBase), "NormalLockTargetList")]
        public class NormalLockTargetListHook
        {
            public static bool Prefix(CSkillBase skill, int targetID, float lockAngle, float lockDis, int state = 0, int lockCount = 0)
            {
                if (AimConfig.slientAim.Value)
                {
                    lockAngle = 360;
                    lockDis = AttributeConfig.radius.Value;
                    lockCount = 32;
                }
                return true;
            }
        }

        // 路飞，子弹堵脸
        [HarmonyPatch(typeof(CArgBase), "GetMuzzlePosition")]
        public class GetMuzzlePositionHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
            {
                if (AimConfig.muzzleAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    // 实时计算瞄准位置
                    Vector3 aimPos = GetBestAimPosition();

                    if (HeroCtrlMgr.HeroObj.playerProp.CurWeapon.Contains(1509))
                    {
                        __result = new Vector3
                        {
                            x = bestTarget.position.x,
                            y = bestTarget.position.y + bestTarget.forward.y + 2f,
                            z = bestTarget.position.z
                        };
                    }
                    else
                    {
                        __result = bestTarget.point;
                    }

                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(CArgBase), "GetMuzzlePos")]
        public class GetMuzzlePosHook
        {
            public static bool Prefix(CSkillBase skill, ref Vector3 __result)
            {
                if (AimConfig.muzzleAim.Value && bestTarget.targetObject != null &&
                    IsValidTargetForAiming(bestTarget.targetObject))
                {
                    // 实时计算瞄准位置
                    Vector3 aimPos = GetBestAimPosition();

                    if (HeroCtrlMgr.HeroObj.playerProp.CurWeapon.Contains(1509))
                    {
                        __result = new Vector3
                        {
                            x = bestTarget.position.x,
                            y = bestTarget.position.y + bestTarget.forward.y + 2f,
                            z = bestTarget.position.z
                        };
                    }
                    else
                    {
                        __result = bestTarget.point;
                    }

                    return false;
                }
                return true;
            }
        }
        // 增强的追踪，缚妖这种
        [HarmonyPatch(typeof(TraceCartoon), "EnableCtrl")]
        public class TraceCartoonHook
        {
            public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 end, int pierce, float distance, float speed, Vector3 showstart = default(Vector3), GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ALL, UnityEngine.Object effect = null, int targetID = 0, float liveTime = 0f, UnityEngine.Object trailEffect = null, float effectLiveTime = 0f, float lineDistance = 0f, float angle = 0f, bool lockWeakness = false, float lockAngle = 0f, float canDesAngle = 0f, float lockDis = 0f, float IgnoreDefalutDis = 0f, bool IgnoreSummon = false, int iIgnoreMonsterID = 0, bool FilterDie = true, bool lockFromCartoon = false, bool isMultipleBeacon = false, Vector3 targetOffset = default(Vector3), bool arriveDoTrigger = false, float accelerated = 0f, bool lockSumm = false, bool lockCanDestroy = false, bool lockHideDoor = false, bool isBlocked = false, bool isMonsterFirst = false, bool lockExplode = false, int traceTimes = 1, ServerDefine.FightType maskFightType = ServerDefine.FightType.NWARRIOR_DROP, bool noTargetOver = false, bool searchByDistance = false)
            {
                if (AimConfig.slientAim.Value)
                {
                    distance = 999f;
                    targettype = GO_ENUM.OBJ_TYPE.OBJ_ENEMY;
                    lockWeakness = true;
                    pierce = 99;
                    iIgnoreMonsterID = 0;
                    isMonsterFirst = true;
                    angle = 180f;
                    lockAngle = 180f;
                    lockDis = 999f;
                    lineDistance = 999f;
                    accelerated = 30f;
                    isBlocked = false;
                    traceTimes = 10;
                }
                return true;
            }
        }



        // 纷飞的散射
        [HarmonyPatch(typeof(SplitTraceCartoon), "Enable")]
        public class SplitTraceCartoonHook
        {
            public static bool Prefix(CSkillBase skill, Vector3 start, ref Vector3 end, int pierce, float distance, float speed, GO_ENUM.OBJ_TYPE targettype, UnityEngine.Object effect, float liveTime, UnityEngine.Object traileffect, float effectlivetime, float nullLockAngle, bool lockWeakness, bool forwardModel)
            {
                if (AimConfig.slientAim.Value)
                {
                    distance = 999f;
                    targettype = GO_ENUM.OBJ_TYPE.OBJ_ENEMY;
                    lockWeakness = true;
                    pierce = 99;
                }
                return true;
            }
        }

        public static UnityEngine.Vector3 lastPos = UnityEngine.Vector3.zero;
        // 飞镖现在连续击中同一物体没有伤害了
        //[HarmonyPatch(typeof(ThrowLogicCartoon), "EnableCtrl")]
        //public class ThrowFix
        //{

        //    public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 dir, float speed, int delayTrigger, bool hitOver, bool hitStaticOver, UnityEngine.Object effect, UnityEngine.Object trailEffect = null, int pierce = 0, float fallAccVec = 0f, float radius = 0f, GO_ENUM.OBJ_TYPE targettype = GO_ENUM.OBJ_TYPE.OBJ_ENEMY, GO_ENUM.HIT_OVER_TYPE hitovertype = GO_ENUM.HIT_OVER_TYPE.HIT_OVER_NORMAL, bool ignoreShield = false, bool ignorePetrochemical = false, bool rebound = true)
        //    {
        //        if (AimConfig.shuriken.Value)
        //        {

        //            hitOver = false;


        //        }
        //        return true;
        //    }
        //}
        // 飞镖飞出碰撞箱，记录一下飞镖的位置
        [HarmonyPatch(typeof(GrenadeTrigger), "OnTriggerExit")]
        public class Throw1
        {
          
            public static void Postfix(Collider triggerobj, ref GrenadeTrigger __instance)
            {
                if (AimConfig.shuriken.Value) {

                  

                  lastPos = __instance.gameObject.transform.position;
                }
               
            }
        }

        [HarmonyPatch(typeof(GrenadeTrigger), "OnCollisionEnter")]
        public class Throw2
        {
            public static void Postfix(Collision collision, ref GrenadeTrigger __instance)
            {

                if (AimConfig.shuriken.Value)
                {
                
                    lastPos = __instance.gameObject.transform.position;
                }
            }
        }

        // 更新时，检测子弹是否距离上一次碰撞一定距离了，如果是则调转方向追踪敌人
        [HarmonyPatch(typeof(GrenadeTrigger), "FixedUpdate")]
        public class Throw3
        {

            private static readonly float turnDistance = 4f; // 穿透距离阈值
            private static  float turnSpeed = 25f; // 转向速度


            public static bool Prefix(ref GrenadeTrigger __instance)
            {
                if (AimConfig.shuriken.Value)
                {
                  
                    // 检查配置是否启用子弹追踪
                    if (!AimConfig.slientAim.Value)
                        return true;

                    if (AttributeConfig.bulletSpeedUp.Value) {
                        turnSpeed = AttributeConfig.bulletSpeed.Value;
                    }


                    UnityEngine.Vector3 currentPos = __instance.transform.position;
                    float distance = (currentPos - lastPos).magnitude;

                    // 检查是否达到转向距离且有有效目标
                    if (distance > turnDistance &&
                        bestTarget.targetObject != null &&
                        IsValidTargetForAiming(bestTarget.targetObject))
                    {
                        UnityEngine.Vector3 targetPos = Aim.bestTarget.position;
                        UnityEngine.Vector3 directionToTarget = (targetPos - currentPos).normalized;
                        UnityEngine.Vector3 newVelocity = directionToTarget * turnSpeed;

                        // 更新子弹速度
                        var rigidbody = __instance.m_rigidbody;
                        if (rigidbody != null)
                        {
                            rigidbody.velocity = newVelocity;
                        }

                        // 更新最后位置，防止连续转向
                        lastPos = currentPos;
                    }

                }

                return true;
            }
        }



    }
}
