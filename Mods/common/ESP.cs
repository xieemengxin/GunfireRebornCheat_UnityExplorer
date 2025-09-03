using DataHelper;
using GuGuMod.Mods.configs;
using Il2CppSystem.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ak.wwise.core;

namespace GuGuMod.Mods.common
{
    class ESP : BaseMod
    {
        // Token: 0x06000021 RID: 33 RVA: 0x00004D08 File Offset: 0x00004D08
        public bool ShowObject(NewPlayerObject obj)
        {
            return obj.FightType == ServerDefine.FightType.NWARRIOR_DROP_EQUIP || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_DROP_RELIC || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_SMITH || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_SHOP || 
                (obj.FightType == ServerDefine.FightType.WARRIOR_OBSTACLE_NORMAL && (obj.Shape == 4406 || obj.Shape == 4419 || obj.Shape == 4427)) ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_EVENT || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_ITEMBOX || 
                (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TRANSFER && (obj.Shape == 4016 || obj.Shape == 4009 || obj.Shape == 4019)) || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_GSCASHSHOP ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_BENEDICTION || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_GOLDENCUP || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_GSCASHSHOP ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_ROOMCHALLENGE || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TRANSFER || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_LOCKEDBOX ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_PASSBOX || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_INITBOX || 
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_MAGICBOX ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_LIMITGOLDENCUP ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RAREGOLDENCUP ||
                obj.FightType == ServerDefine.FightType.WARRIOR_OBSTACLE_TRANGATE ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELIC ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_WEAPONSTORE ||
                obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TASKNPC ||
                     obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_EXCHANGEGOLDENCUP ||
                      obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_PETSHOP ||
                       obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELICROLLBOX ||
                       obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELICLOTTERY ||
                       obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_WANDSHOP 
                ;
        }
        public string FightTypeToString(NewPlayerObject obj)
        {
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_DROP_EQUIP)
            {
              
                return string.Concat(new string[]
                {
                    DataHelper.ItemData.GetInstance().GetWeaponData(obj.Shape).Name,
                    " 等级：",
                    obj.DropOPCom.WeaponInfo.SIProp.Grade.ToString(),
                    " ID:",
                    DataHelper.ItemData.GetInstance().GetWeaponData(obj.Shape).IconID.ToString()
                });
            }
            if (obj.Shape == 4430)
            {
                return "未开秘境";
            }
            if (obj.FightType == ServerDefine.FightType.WARRIOR_OBSTACLE_NORMAL)
            {
                return "未开秘境";
            }
            if (obj.FightType == ServerDefine.FightType.WARRIOR_OBSTACLE_TRANGATE)
            {
                return "秘境或者传送门";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TRANSFER)
            {
                return "秘境或者传送门";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_ITEMBOX)
            {
                return "奖励宝箱";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_EVENT)
            {
                return "橙色宝箱";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_SMITH)
            {
                return "工匠";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_SHOP)
            {
                return "商人";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_BENEDICTION)
            {
                return "灵猫庇佑";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_GOLDENCUP)
            {
                return "大圣杯";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_LOCKEDBOX)
            {
                return "上锁的箱子";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_PASSBOX)
            {
                return "传送门箱子";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_INITBOX)
            {
                return "初始箱子";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_GSCASHSHOP)
            {
                return "奇遇商人";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_MAGICBOX)
            {
                return "技能箱子";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_ROOMCHALLENGE)
            {
                return "房间挑战";
            }
            if (obj.Shape == 1064)
            {
                return "宝库卫士";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TASKNPC)
            {
                return "训练家";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_LIMITGOLDENCUP)
            {
                return "圣杯(受限)";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RAREGOLDENCUP)
            {
                return "圣杯(Rare)";
            }

            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELIC)
            {
                return "秘券NPC";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_WEAPONSTORE)
            {
                return "武器商店";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_TASKNPC)
            {
                return "任务NPC";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_EXCHANGEGOLDENCUP)
            {
                return "圣杯(交换)";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_PETSHOP)
            {
                return "宠物商店";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELICROLLBOX)
            {
                return "秘券扭蛋";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_RELICLOTTERY)
            {
                return "秘券抽奖";
            }
            if (obj.FightType == ServerDefine.FightType.NWARRIOR_NPC_WANDSHOP)
            {
                return "令牌商人";
            }

            return "";
        }

        private void OnGUI()
        {
            if (Input.GetKey(KeyCode.LeftAlt))
            {
                GUIStyle guistyle = new GUIStyle();
                guistyle.normal.textColor = Color.yellow;
                foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, NewPlayerObject> keyValuePair in NewPlayerManager.PlayerDict)
                {
                    if (this.ShowObject(keyValuePair.value))
                    {
                        Vector3 vector = CameraManager.MainCameraCom.WorldToScreenPoint(keyValuePair.value.centerPointTrans.transform.position);
                        if (vector.z > 0f)
                        {
                            float num = Vector3.Distance(HeroMoveManager.HeroObj.centerPointTrans.position, keyValuePair.value.centerPointTrans.position);
                            guistyle.fontSize = 40 - (int)Mathf.Clamp(num - 10f, 10f, 30f);
                            guistyle.normal.textColor = new Color32(byte.MaxValue, 128, 64, (byte)((int)Mathf.Clamp(num + 150f, 150f, 240f)));
                            GUI.Label(new Rect(vector.x, (float)Screen.height - vector.y, 150f, 100f), this.FightTypeToString(keyValuePair.value) + "(" + num.ToString("0") + "m)", guistyle);
                        }
                    }
                }
            }
        }

        private void Update()
        {
            if (AttributeConfig.esp.Value)
            {
                WeaponInscriptionMgr.Instance.RealShowTar();
            }
        }
    }
}
