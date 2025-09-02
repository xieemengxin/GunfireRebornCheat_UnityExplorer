using HeroCameraName;
using Item;
using Relic;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Il2CppSystem.Collections.Generic;
using HarmonyLib;
using SkillBolt;
using GuGuMod.Mods.configs;
using GuGuMod.Mods.Aim;

namespace GuGuMod.Mods.common
{
    class Utils:BaseMod
    {
        // 记录子弹上次碰撞位置，用于计算穿透距离
    
    
        public static float GetRandomNumber(float minimum, float maximum)
        {
            return UnityEngine.Random.value * (maximum - minimum) + minimum;
        }


        public static void RecycleAll()
        {
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerDict)
            {
                if (keyValuePair.Value.FightType == ServerDefine.FightType.NWARRIOR_DROP_EQUIP || keyValuePair.Value.FightType == ServerDefine.FightType.NWARRIOR_DROP_RELIC)
                {
                    s2cnetwar.C2GSRecycleDrop(keyValuePair.Value.ObjectID);
                }
            }
        }


        public static void DropAll()
        {
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, ItemObject> keyValuePair in ItemManager.ItemDict)
            {
                s2citemcon.C2GSItemContainerOp(104, 100, keyValuePair.Value.ItemID, 0, 0);
            }
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, Il2CppSystem.Collections.Generic.Dictionary<int, RelicObject>> keyValuePair2 in RelicManager.teamerRelicDict)
            {
                foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, RelicObject> keyValuePair3 in keyValuePair2.Value)
                {
                    s2crelic.C2GSRemoveRelic(keyValuePair3.Value.RelicID, keyValuePair3.Value.relicType);
                }
            }
        }


        public static void signalAll()
        {
            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerDict)
            {
                NewPlayerObject value = keyValuePair.Value;
                if (value.FightType == ServerDefine.FightType.NWARRIOR_DROP_EQUIP)
                {
                    s2cwarsignal.C2GSAddObjSignal(1101, value.ObjectID);
                }
                if (value.FightType == ServerDefine.FightType.NWARRIOR_DROP_RELIC)
                {
                    s2cwarsignal.C2GSAddObjSignal(1102, value.ObjectID);
                }
                if (value.FightType == ServerDefine.FightType.NWARRIOR_NPC_ITEMBOX)
                {
                    s2cwarsignal.C2GSAddObjSignal(1207, value.ObjectID);
                }
                if (value.FightType == ServerDefine.FightType.NWARRIOR_NPC_EVENT)
                {
                    s2cwarsignal.C2GSAddObjSignal(1207, value.ObjectID);
                }
                if (value.FightType == ServerDefine.FightType.NWARRIOR_NPC_GOLDENCUP)
                {
                    s2cwarsignal.C2GSAddObjSignal(1103, value.ObjectID);
                }
            }
        }

        // Token: 0x0600000E RID: 14 RVA: 0x0000271C File Offset: 0x0000271C
        private void Update()
        {
            //回收
            if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.Z))
            {
                RecycleAll();
            }
            //标记
            if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.V))
            {
               signalAll();
            }
            //全丢
            if (Input.GetKey(KeyCode.C) && Input.GetKeyDown(KeyCode.P))
            {
                DropAll();
            }
         
            // 瞬移到队友位置
            if (Input.GetKeyUp(KeyCode.BackQuote))
            {
                Il2CppSystem.Collections.Generic.List<NewPlayerObject> list = new Il2CppSystem.Collections.Generic.List<NewPlayerObject>();
                foreach (int pid in NewPlayerManager.TeamPlayerLst)
                {
                    list.Add(NewPlayerManager.GetPlayer(pid));
                }
                foreach (NewPlayerObject item in NewPlayerManager.NpcLst)
                {
                    list.Add(item);
                }
                float num3 = -1f;
                NewPlayerObject newPlayerObject2 = null;
                Vector3 position = CameraManager.MainCamera.position;
                Vector2 b = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                foreach (NewPlayerObject newPlayerObject3 in list)
                {
                    if (CameraManager.MainCameraCom.WorldToViewportPoint(newPlayerObject3.gameTrans.position).z > 0f)
                    {
                        Vector2 a = new Vector2
                        {
                            x = CameraManager.MainCameraCom.WorldToScreenPoint(newPlayerObject3.gameTrans.position).x,
                            y = CameraManager.MainCameraCom.WorldToScreenPoint(newPlayerObject3.gameTrans.position).y
                        };
                        if (newPlayerObject2 == null)
                        {
                            newPlayerObject2 = newPlayerObject3;
                        }
                        else if (num3 == -1f)
                        {
                            num3 = Vector2.Distance(a, b);
                            Vector2 a2 = new Vector2
                            {
                                x = CameraManager.MainCameraCom.WorldToScreenPoint(newPlayerObject2.gameTrans.position).x,
                                y = CameraManager.MainCameraCom.WorldToScreenPoint(newPlayerObject2.gameTrans.position).y
                            };
                            if (num3 < Vector2.Distance(a2, b))
                            {
                                newPlayerObject2 = newPlayerObject3;
                            }
                        }
                        else if (Vector2.Distance(a, b) < num3)
                        {
                            newPlayerObject2 = newPlayerObject3;
                        }
                    }
                }
                Transform gameTrans = newPlayerObject2.gameTrans;
                if (gameTrans != null)
                {
                    Vector3 b2 = new Vector3
                    {
                        x = HeroCameraManager.HeroObj.gameTrans.position.x,
                        y = gameTrans.position.y + 0.2f,
                        z = HeroCameraManager.HeroObj.gameTrans.position.z
                    };
                    Vector3 forward = gameTrans.position - b2;
                    forward.y += 0f;
                    HeroCameraManager.HeroObj.gameTrans.rotation = Quaternion.LookRotation(forward);
                    forward = gameTrans.position - position;
                    forward.y += 0f;
                    CameraManager.MainCamera.rotation = Quaternion.LookRotation(forward);
                    HeroMoveManager.HeroTran.position = new Vector3(newPlayerObject2.gameTrans.position.x, newPlayerObject2.gameTrans.position.y, newPlayerObject2.gameTrans.position.z);
                }
            }
            //全图收集
            if (Input.GetKeyUp(KeyCode.Alpha9))
            {
                foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerDict)
                {
                    if (keyValuePair.Value.FightType == ServerDefine.FightType.NWARRIOR_DROP_EQUIP || keyValuePair.Value.FightType == ServerDefine.FightType.NWARRIOR_DROP_RELIC || keyValuePair.Value.FightType == ServerDefine.FightType.NWARRIOR_NPC_GOLDENCUP)
                    {
                        Ray ray4 = new Ray(CameraManager.MainCamera.position, CameraManager.MainCamera.forward);
                        Vector3 point4 = ray4.GetPoint(3f);
                        keyValuePair.Value.gameTrans.position = new Vector3(point4.x + GetRandomNumber(-2f, 2f), HeroCameraManager.HeroTran.position.y + 3f, point4.z + GetRandomNumber(-2f, 2f));
                    }
                }
            }
        }



       
    }

    [HarmonyPatch(typeof(RollingStoneCartoon), "Enable")]
    public class RollingStone
    {
     
        public static bool Prefix(CSkillBase skill, Vector3 start, Vector3 velocity, float radius, Vector3 upForce, int delayTrigger, bool hitOver, bool hitStaticOver, Il2CppSystem.Object grenade, float liveTime, Il2CppSystem.Object grenadeEffect, float effectLiveTime, float innerRadius, int pierce, GO_ENUM.OBJ_TYPE targettype, GO_ENUM.HIT_OVER_TYPE hitovertype)
        {
            return false;
        }
    }

   

   


}
