using Game;
using GameWorkDllNS;
using GuGuMod.Mods.configs;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using SkillBolt;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Experimental.UIElements;
using static Cinemachine.CinemachineOrbitalTransposer.HeadingTracker;

namespace GuGuMod.Mods.Aim
{
    class Aim:BaseMod
    {

        static string WEAKNESS_TAG = "Monster_Weakness";

        static bool isLockMonsterActive = false;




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

        /**
         使用GetRangeMonster 实现LockMonster
         */
        public static bool LockMonster(out Vector3 lockPos) {

            lockPos = new Vector3();
            if (!AimConfig.slientAim.Value) {
                return false;
            }
            if (WarGetTargetManager.Instance == null)
            {
                BepInPluginLoader.Log.LogWarning("获取 WarGetTargetManager 失败，执行原有逻辑");
                return false;
            }
            Il2CppSystem.Collections.Generic.List<int> monsterLst = WarGetTargetManager.Instance.GetRangeMonster(
                AimConfig.searchAngle.Value,
                AimConfig.searchDis.Value,
                AimConfig.lockHideDoor.Value,
                default,
                default,
                AimConfig.lockSumm.Value,
                AimConfig.isBlocked.Value,
                AimConfig.lockPetrochemical.Value,
                AimConfig.isCheckMonsterCenter.Value,
                AimConfig.isCheckHeight.Value,
                AimConfig.heightThreshold.Value,
                AimConfig.searchByDistance.Value,
                AimConfig.lockCanDestroy.Value,
                AimConfig.perform.Value,
                AimConfig.isIgnoreWudi.Value,
                AimConfig.isMonsterFirst.Value,
                AimConfig.lockExplode.Value,
                AimConfig.canDesLockAngle.Value,
                AimConfig.isCheckMonsterWeakness.Value,
                default
                );

          //  BepInPluginLoader.Log.LogWarning(string.Format("获取到 {0} 个怪物", monsterLst.Count));
            if (monsterLst == null || monsterLst.Count == 0) {
                return false;
            }

           /* for (int i = 0; i < monsterLst.Count; i++) {
                NewPlayerObject lockMonster = NewPlayerManager.GetPlayer(monsterLst[i]);
                if (lockMonster == null) {
                    continue;
                }
                Transform weakTrans = FindChildrenWithTag(lockMonster.gameTrans, WEAKNESS_TAG);
                if (weakTrans == null)
                {
                    BepInPluginLoader.Log.LogWarning("没有获取到弱点Trans");
                    continue;
                }
                BepInPluginLoader.Log.LogWarning(monsterLst[i] + ":" + lockMonster.FightType +    "    weakTrans Tag:" + weakTrans.tag + " position:" + weakTrans.position);
                
                Renderer weakRenderer = weakTrans.GetComponent<Renderer>();
                if (weakRenderer == null)
                {
                    BepInPluginLoader.Log.LogWarning("没有获取到弱点Renderer");
    
                }
                Collider weakCollider = weakTrans.GetComponent<Collider>();
                if (weakCollider == null)
                {
                    BepInPluginLoader.Log.LogWarning("没有获取到弱点Collider");
                }
                BepInPluginLoader.Log.LogWarning("\n\n");
            }*/

          
            NewPlayerObject lockMonster = NewPlayerManager.GetPlayer(monsterLst[0]);
            if (lockMonster == null || lockMonster.gameTrans == null || lockMonster.playerProp.Dead == 1 || lockMonster.playerProp.HP <= 0f) {
               // BepInPluginLoader.Log.LogWarning("第一个怪物为NULL");
                return false;
            }
            lockPos = lockMonster.gameTrans.position; 
            //找出弱点位置,开启弱点扫描
            if (AimConfig.isCheckMonsterWeakness.Value && lockMonster.BodyPartCom != null)
            {
                    Transform weakTrans = lockMonster.BodyPartCom.GetWeakTrans(true);
                    if (weakTrans != null)
                    {
                        //BepInPluginLoader.Log.LogWarning("weakTrans Tag:" + weakTrans.tag + " position:" + weakTrans.position);
                        lockPos = weakTrans.position;
                        return true;
                    }
            }
            return true;
        }


        public static int LockMonsterRID()
        {
            int lockId = 0;
            if (!AimConfig.slientAim.Value)
            {
                return lockId;
            }
            if (WarGetTargetManager.Instance == null)
            {
                BepInPluginLoader.Log.LogWarning("获取 WarGetTargetManager 失败，执行原有逻辑");
                return lockId;
            }
            Il2CppSystem.Collections.Generic.List<int> monsterLst = WarGetTargetManager.Instance.GetRangeMonster(
                AimConfig.searchAngle.Value,
                AimConfig.searchDis.Value,
                AimConfig.lockHideDoor.Value,
                default,
                default,
                AimConfig.lockSumm.Value,
                AimConfig.isBlocked.Value,
                AimConfig.lockPetrochemical.Value,
                AimConfig.isCheckMonsterCenter.Value,
                AimConfig.isCheckHeight.Value,
                AimConfig.heightThreshold.Value,
                AimConfig.searchByDistance.Value,
                AimConfig.lockCanDestroy.Value,
                AimConfig.perform.Value,
                AimConfig.isIgnoreWudi.Value,
                AimConfig.isMonsterFirst.Value,
                AimConfig.lockExplode.Value,
                AimConfig.canDesLockAngle.Value,
                AimConfig.isCheckMonsterWeakness.Value,
                default
                );

            //  BepInPluginLoader.Log.LogWarning(string.Format("获取到 {0} 个怪物", monsterLst.Count));
            if (monsterLst == null || monsterLst.Count == 0)
            {
                return lockId;
            }

            /* for (int i = 0; i < monsterLst.Count; i++) {
                 NewPlayerObject lockMonster = NewPlayerManager.GetPlayer(monsterLst[i]);
                 if (lockMonster == null) {
                     continue;
                 }
                 Transform weakTrans = FindChildrenWithTag(lockMonster.gameTrans, WEAKNESS_TAG);
                 if (weakTrans == null)
                 {
                     BepInPluginLoader.Log.LogWarning("没有获取到弱点Trans");
                     continue;
                 }
                 BepInPluginLoader.Log.LogWarning(monsterLst[i] + ":" + lockMonster.FightType +    "    weakTrans Tag:" + weakTrans.tag + " position:" + weakTrans.position);

                 Renderer weakRenderer = weakTrans.GetComponent<Renderer>();
                 if (weakRenderer == null)
                 {
                     BepInPluginLoader.Log.LogWarning("没有获取到弱点Renderer");

                 }
                 Collider weakCollider = weakTrans.GetComponent<Collider>();
                 if (weakCollider == null)
                 {
                     BepInPluginLoader.Log.LogWarning("没有获取到弱点Collider");
                 }
                 BepInPluginLoader.Log.LogWarning("\n\n");
             }*/


            NewPlayerObject lockMonster = NewPlayerManager.GetPlayer(monsterLst[0]);
            if (lockMonster == null || lockMonster.gameTrans == null || lockMonster.playerProp.Dead == 1 || lockMonster.playerProp.HP <= 0f)
            {
                // BepInPluginLoader.Log.LogWarning("第一个怪物为NULL");
                return lockId;
            }
            lockId = lockMonster.playerProp.ID;
          
            return lockId;
        }

        /**
         这里是 发射子弹的那种
         瞄准时，返回瞄准的坐标，使用WaegetTargetManager的锁定功能
         */
        [HarmonyPatch(typeof(CArgBase), "CrtArgSightAccPos")]
        class CrtArgSightAccPosHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon,ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value) {
                    return true;
                }
                
                bool lockSuccess = LockMonster(out __result);

                if (!lockSuccess)
                    return true;
                return false;
            }
        }

        //这个一般是start未知
        [HarmonyPatch(typeof(CArgBase), "CrtArgSightCentrePos")]
        class CrtArgSightCentrePosHook
        {
            public static bool Prefix(CSkillBase skill, CCartoonBase cartoon, ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
                if (WarGetTargetManager.Instance == null)
                {
                    BepInPluginLoader.Log.LogWarning("[CrtArgSightCentrePosHook] 获取 WarGetTargetManager 失败，执行原有逻辑");
                    return true;
                }

                bool lockSuccess = LockMonster( out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(CArgBase), "CrtArgSightCentrePosByDis")]
        class CrtArgSightCentrePosByDisHook
        {
            public static bool Prefix(CSkillBase skill, float inner, float outside, float dis, ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }

                bool lockSuccess = LockMonster( out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }

        /**
         这里是 镭射武器的追踪
         */
        [HarmonyReversePatch]
        [HarmonyPatch(typeof(CUnityUtility), "GetRayByScreenCenterPos")]
        public static Ray Original_GetRayByScreenCenterPos(Camera camera)
        {
            // 这个空实现会被Harmony替换为原方法
            return default;
        }
        [HarmonyPatch(typeof(CUnityUtility), "GetRayByScreenCenterPos")]
        public class GetRayByScreenCenterPosHook
        {

            private static bool Prefix(Camera camera, ref Ray __result)
            {
                // 如果是从LockMonster调用的，则返回原始射线
                if (isLockMonsterActive)
                {
                    __result = Original_GetRayByScreenCenterPos(camera);
                    return false; // 跳过原方法
                }

                // 正常逻辑：调用LockMonster并返回其结果
                var lockPos = new Vector3();
                isLockMonsterActive = true;
                //需要用小手枪开一枪
                bool lockSuccess = LockMonster(out lockPos);
                isLockMonsterActive = false;
                if (!lockSuccess)
                    return true;

                __result = new Ray(camera.transform.position,
                             (lockPos - camera.transform.position).normalized);
                return false; // 跳过原方法
            }
        }

        /**
         彩虹类，飞剑类，飞针类的追踪
         */
        [HarmonyPatch(typeof(TraceLineCartoon), "GetEndPos")]
        public class TraceLineCartoonEndPos
        {
             static bool Prefix(ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
  
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(TraceCartoon), "GetEndPos")]
        public class TraceCartoonEndPos
        {
            static bool Prefix(ref TraceCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
      
                Vector3 result = new Vector3();
                bool lockSuccess = LockMonster( out result);
                __instance.m_End = result;
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(TraceIntensifyLineCartoon), "GetEndPos")]
        public class TraceIntensifyLineCartoonEndPos
        {
            static bool Prefix(ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
    
                bool lockSuccess = LockMonster( out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(SplitTraceCartoon), "GetEndPos")]
        public class SplitTraceCartoonEndPos
        {
            static bool Prefix(ref Vector3 __result, ref SplitTraceCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
     
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(DelegateCurveCartoon), "GetEndPos")]
        public class DelegateCurveCartoonEndPos
        {
            static bool Prefix(ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(CurveCartoon), "GetEndPos")]
        public class CurveCartoonEndPos
        {
            static bool Prefix(ref Vector3 __result, ref CurveCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }

                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(HoverTraceCartoon), "GetEndPos")]
        public class HoverTraceCartoonEndPos
        {
            static bool Prefix(ref Vector3 __result, ref HoverTraceCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
          
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;

                return false;
            }
        }
        [HarmonyPatch(typeof(CArgBase), "GetCartoonEnd")]
        public class GetCartoonEndHook
        {
            static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
    
       
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(CArgBase), "GetBulletCurPos")]
        public class GetBulletCurPosHook
        {
            static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }


                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }
        [HarmonyPatch(typeof(CServerArg), "GetCurBulletFinalPos")]
        public class GetCurBulletFinalPosHook
        {
            static bool Prefix(CSkillBase skill, int sid, ref Vector3 __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }


                bool lockSuccess = LockMonster( out __result);
                if (!lockSuccess)
                    return true;
                return false;
            }
        }

        [HarmonyPatch(typeof(ThrowByPowerCartoon), "GetFinal")]
        public class ThrowByPowerCartoonFinalPos
        {
            static bool Prefix(ref Vector3 __result, ref ThrowByPowerCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
    
                bool lockSuccess = LockMonster(out __result);
                if (!lockSuccess)
                    return true;

                return false;
            }
        }
        
        [HarmonyPatch(typeof(SplitArrowCartoon), "LockTargetSecond")]
        public class SplitArrowCartoonLock
        {
            static bool Prefix(CSkillBase skill, bool lockWeakness, float lockAngle, float lockDis, ref SplitArrowCartoon.ArrowData arrow,ref SplitArrowCartoon __instance)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
                else {
                    lockWeakness = true;
                    lockAngle = AimConfig.searchAngle.Value;
                    lockDis = 1000f;
                }

               return true;
            }
        }

        /**
         璇玑
         */
        [HarmonyPatch(typeof(CArgBase), "GetAimTarget")]
        public class GetAimTargetLock
        {
            static bool Prefix(CSkillBase skill, ref int __result)
            {
                if (!AimConfig.slientAim.Value)
                {
                    return true;
                }
                else
                {
                    __result = LockMonsterRID();
                    return false;
                }

            }
        }

    }
}
