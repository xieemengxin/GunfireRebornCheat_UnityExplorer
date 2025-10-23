using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;
using Il2CppSystem.Collections.Generic;
using Game;
using GuGuMod.Mods.Utils;
using GuGuMod.Mods.configs;

namespace GuGuMod.Mods.Aim
{
    class CrossWall : BaseMod
    {
        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.PhysicsSphereCast))]
        [HarmonyPrefix]
        public static bool PhysicsSphereCast_Prefix(Vector3 origin, Vector3 direction, float radius, float maxDistance, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value) {
                layerMask = LayerBackUp.bulletCrossWall;
                radius = AttributeConfig.radius.Value;
            }
              

            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetRaycastHitList), new Type[] { typeof(Vector3), typeof(Vector3), typeof(float), typeof(int), typeof(bool) })]
        [HarmonyPrefix]
        public static bool GetRaycastHitList_Prefix(Vector3 origin, Vector3 direction, float maxDis, int layerMask, bool delegateCartoon)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
              
            }

            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetRaycastHitListByRay))]
        [HarmonyPrefix]
        public static bool GetRaycastHitListByRay_Prefix(Ray ray, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetSpherecastHitListNoFiter))]
        [HarmonyPrefix]
        public static bool GetSpherecastHitListNoFiter_Prefix(Vector3 origin, float radius, Vector3 direction, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
                radius =  AttributeConfig.radius.Value;
            }
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetSpherecastHitList), new Type[] { typeof(Vector3), typeof(float), typeof(Vector3), typeof(float), typeof(int), typeof(bool) })]
        [HarmonyPrefix]
        public static bool GetSpherecastHitList_Prefix(Vector3 origin, float radius, Vector3 direction, float maxDis, int layerMask, bool delegateCartoon)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
                radius =  AttributeConfig.radius.Value;
            }
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetSpherecastSortAngle))]
        [HarmonyPrefix]
        public static bool GetSpherecastSortAngle_Prefix(Vector3 origin, float radius, Vector3 direction, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
                radius =  AttributeConfig.radius.Value;
            }
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetBoxCastHitList))]
        [HarmonyPrefix]
        public static bool GetBoxCastHitList_Prefix(Vector3 origin, Vector3 halfExtents, Vector3 direction, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetSpherecastAndRaycastHitList))]
        [HarmonyPrefix]
        public static bool GetSpherecastAndRaycastHitList_Prefix(Vector3 origin, float radius, Vector3 direction, float maxDis, int layerMask0, int layerMask1, bool delegateCartoon)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value) {
                layerMask0 = LayerBackUp.bulletCrossWall;
                layerMask1 = LayerBackUp.bulletCrossWall;
                radius =  AttributeConfig.radius.Value;
            }

            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetMoreRaycastHitList))]
        [HarmonyPrefix]
        public static bool GetMoreRaycastHitList_Prefix(Vector3 origin, float radius, Vector3 direction, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
                radius =  AttributeConfig.radius.Value;
            }
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.OverLapSector))]
        [HarmonyPrefix]
        public static bool OverLapSector_Prefix(Vector3 start, float radius, float height, float angle, Vector3 dir, float zangle, int meshCount, int layerMask, bool center2around)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
            {
                layerMask = LayerBackUp.bulletCrossWall;
                
            }
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.OverLapRing))]
        [HarmonyPrefix]
        public static bool OverLapRing_Prefix(Vector3 start, Vector3 dir, float radiusIn, float radiusOut, float angle, float height, int boxCount, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.CylinderByOverlapBox))]
        [HarmonyPrefix]
        public static bool CylinderByOverlapBox_Prefix(Vector3 pos, float radius, Vector3 halfSize, Vector3 dir, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.CylinderByOverlapCapsule))]
        [HarmonyPrefix]
        public static bool CylinderByOverlapCapsule_Prefix(Vector3 bottomPos, Vector3 topPos, float radius, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }

        [HarmonyPatch(typeof(PhysicsUtility), nameof(PhysicsUtility.GetCapsuleCastHitList))]
        [HarmonyPrefix]
        public static bool GetCapsuleCastHitList_Prefix(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDis, int layerMask)
        {
            // 用户自定义逻辑，默认返回true允许穿墙
            if (AimConfig.bulletNoCollider.Value)
                layerMask = LayerBackUp.bulletCrossWall;
            return true;
        }
    }
}
