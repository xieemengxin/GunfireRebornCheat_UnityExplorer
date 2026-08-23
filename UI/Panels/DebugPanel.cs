using GuGuMod.Mods.configs;
using GuGuMod.Mods.Debug;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI;
using UniverseLib.UI.Models;
using Debug = GuGuMod.Mods.Debug.Debug;

namespace GuGuMod.UI.Panels
{
    class DebugPanel:UEPanel
    {
        public DebugPanel(UIBase owner) : base(owner)
        {
        }

        public override UIManager.Panels PanelType => UIManager.Panels.Debug;

        public override string Name => "Debug";

        public override int MinWidth => 350;
        public override int MinHeight => 750;
        public override Vector2 DefaultAnchorMin => new(0.5f, 0.03f);
        public override Vector2 DefaultAnchorMax => new(0.9f, 0.2f);


        protected override void ConstructPanelContent()
        {


            // 自定义服务器
            GameObject serverButton = UIFactory.CreateUIObject("serverButton", this.ContentRoot);
            UIFactory.SetLayoutElement(serverButton, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(serverButton, false, false, true, true, 5, 2, 2, 2, 2);

            GameObject serverToggle = UIFactory.CreateToggle(serverButton, "RemoteServerSwitch", out Toggle svrToggle, out Text svrToggleText);
            UIFactory.SetLayoutElement(serverToggle, minHeight: 25, minWidth: 150, flexibleWidth: 200);
            svrToggleText.text = "远程服务器";
            svrToggle.isOn = AttributeConfig.remoteServerSwitch.Value;
            AttributeConfig.remoteServerSwitch.OnValueChanged += (bool val) => svrToggle.isOn = val;
            svrToggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.remoteServerSwitch.Value = val;
            });

            Text ipLabel = UIFactory.CreateLabel(serverButton, "ipLabel", "IP:");
            UIFactory.SetLayoutElement(ipLabel.gameObject, minHeight: 25, minWidth: 25, flexibleWidth: 0);

            InputFieldRef ipInput = UIFactory.CreateInputField(serverButton, "ServerIP", "服务器IP");
            UIFactory.SetLayoutElement(ipInput.UIRoot, minHeight: 25, minWidth: 150, flexibleWidth: 400);
            ipInput.Text = AttributeConfig.serverrIp.Value;
            AttributeConfig.serverrIp.OnValueChanged += (string val) => ipInput.Text = val;
            ipInput.OnValueChanged += (string val) => {
                AttributeConfig.serverrIp.Value = val;
            };

            Text portLabel = UIFactory.CreateLabel(serverButton, "portLabel", "端口:");
            UIFactory.SetLayoutElement(portLabel.gameObject, minHeight: 25, minWidth: 35, flexibleWidth: 0);

            InputFieldRef portInput = UIFactory.CreateInputField(serverButton, "ServerPort", "端口");
            UIFactory.SetLayoutElement(portInput.UIRoot, minHeight: 25, minWidth: 80, flexibleWidth: 100);
            portInput.Text = AttributeConfig.serverPort.Value;
            AttributeConfig.serverPort.OnValueChanged += (string val) => portInput.Text = val;
            portInput.OnValueChanged += (string val) => {
                AttributeConfig.serverPort.Value = val;
            };



            //第一行
            GameObject buttonRow0 = UIFactory.CreateUIObject("buttonRow1", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow0, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow0, false, false, true, true, 5, 2, 2, 2, 2);

            GameObject unityToggle = UIFactory.CreateToggle(buttonRow0, "DEBUGSwitch", out Toggle toggle, out Text toggleText);
            UIFactory.SetLayoutElement(unityToggle, minHeight: 25, minWidth: 150, flexibleWidth: 650);
            toggleText.text = "调试开关（别开）";
            toggle.isOn = AttributeConfig.debugSwitch.Value;
            AttributeConfig.debugSwitch.OnValueChanged += (bool val) => toggle.isOn = val;
            toggle.onValueChanged.AddListener((bool val) => {
                AttributeConfig.debugSwitch.Value = val;
            });

            //第一行
            GameObject buttonRow1 = UIFactory.CreateUIObject("buttonRow1", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow1, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow1, false, false, true, true, 5, 2, 2, 2, 2);

            //Dump英雄信息
            ButtonRef dumpCareerButton = UIFactory.CreateButton(buttonRow1, "Dump_Career", "Dump 英雄信息");
            UIFactory.SetLayoutElement(dumpCareerButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpCareerButton.OnClick += () =>
            {
                Debug.DumpCareerData();
                Debug.dumpRoomChallenge();
                Debug.dumpMap();
            };

            //Dump英雄技能
            ButtonRef dumpCareerSkillButton = UIFactory.CreateButton(buttonRow1, "Dump_CareerSkill","Dump 职业技能");
            UIFactory.SetLayoutElement(dumpCareerSkillButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpCareerSkillButton.OnClick += () =>
            {
                Debug.DumpCareerSkillData();
            };


            //投掷技能
            ButtonRef dumpThrowSkillButton = UIFactory.CreateButton(buttonRow1, "Dump_ThrowSkil", "Dump 投掷技能");
            UIFactory.SetLayoutElement(dumpThrowSkillButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpThrowSkillButton.OnClick += () =>
            {
                Debug.DumpThrowSkillData();
            };




            //第二行
            GameObject buttonRow2 = UIFactory.CreateUIObject("buttonRow2", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow2, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow2, false, false, true, true, 5, 2, 2, 2, 2);


            //DumpItem信息
            ButtonRef dumpItemButton = UIFactory.CreateButton(buttonRow2, "Dump_ItemData", "Dump 物品信息");
            UIFactory.SetLayoutElement(dumpItemButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpItemButton.OnClick += () =>
            {
                Debug.DumpItemData();
            };


            //天赋
            ButtonRef dumpTalentButton = UIFactory.CreateButton(buttonRow2, "Dump_Talent", "Dump 天赋");
            UIFactory.SetLayoutElement(dumpTalentButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpTalentButton.OnClick += () =>
            {
                Debug.DumpTalentData();
            };

            //秘券
            ButtonRef dumpRelicButton = UIFactory.CreateButton(buttonRow2, "Dump_Relic", "Dump 秘券");
            UIFactory.SetLayoutElement(dumpRelicButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpRelicButton.OnClick += () =>
            {
                Debug.DumpRelicData();
            };

            //第3行
            GameObject buttonRow3 = UIFactory.CreateUIObject("buttonRow3", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow3, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow3, false, false, true, true, 5, 2, 2, 2, 2);

            //铭刻
            ButtonRef dumpInscriptionButton = UIFactory.CreateButton(buttonRow3, "Dump_Inscription", "Dump 铭刻");
            UIFactory.SetLayoutElement(dumpInscriptionButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpInscriptionButton.OnClick += () =>
            {
                Debug.DumpInscriptionData();
            };

            //灵佑
            ButtonRef dumpBenedicationButton = UIFactory.CreateButton(buttonRow3, "Dump_Inscription", "Dump 灵佑");
            UIFactory.SetLayoutElement(dumpBenedicationButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpBenedicationButton.OnClick += () =>
            {
                Debug.DumpBenedictionData();
            };

            //秘券天赋体系
            ButtonRef dumpRelicTalentButton = UIFactory.CreateButton(buttonRow3, "Dump_RelicTalent", "Dump 秘券的天赋");
            UIFactory.SetLayoutElement(dumpRelicTalentButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100,flexibleWidth:650);
            dumpRelicTalentButton.OnClick += () =>
            {
                Debug.DumpRelicTalentData();
            };



            //第4行
            GameObject buttonRow4 = UIFactory.CreateUIObject("buttonRow4", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow4, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow4, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpPetButton = UIFactory.CreateButton(buttonRow4, "Dump_Pet", "Dump 宠物");
            UIFactory.SetLayoutElement(dumpPetButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpPetButton.OnClick += () =>
            {
                Debug.DumpPetData();
            };

            ButtonRef dumpPetAbilityButton = UIFactory.CreateButton(buttonRow4, "Dump_PetAbility", "Dump 宠物能力");
            UIFactory.SetLayoutElement(dumpPetAbilityButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpPetAbilityButton.OnClick += () =>
            {
                Debug.DumpPetAbility();
            };

            ButtonRef dumpMonsterButton = UIFactory.CreateButton(buttonRow4, "Dump_Monster", "Dump 怪物");
            UIFactory.SetLayoutElement(dumpMonsterButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpMonsterButton.OnClick += () =>
            {
                Debug.DumpMonster();
            };


            //第5行
            GameObject buttonRow5 = UIFactory.CreateUIObject("buttonRow5", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow5, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow5, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpHeroReleButton = UIFactory.CreateButton(buttonRow5, "Dump_HeroRe", "Dump 英雄相关");
            UIFactory.SetLayoutElement(dumpHeroReleButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpHeroReleButton.OnClick += () =>
            {
                Debug.DumpHeroRelevance();
            };

            ButtonRef dumpEnhanceButton = UIFactory.CreateButton(buttonRow5, "Dump_Enhance", "Dump 强化");
            UIFactory.SetLayoutElement(dumpEnhanceButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpEnhanceButton.OnClick += () =>
            {
                Debug.DumpEnhance();
            };

            ButtonRef dumpCommonActiveSkillButton = UIFactory.CreateButton(buttonRow5, "Dump_CommonActiveSkill", "Dump 普通技能");
            UIFactory.SetLayoutElement(dumpCommonActiveSkillButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpCommonActiveSkillButton.OnClick += () =>
            {
                Debug.DumpCommonActiveSkill();
            };

            //第6行
            GameObject buttonRow6 = UIFactory.CreateUIObject("buttonRow6", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow6, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow6, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpAttackSkillButton = UIFactory.CreateButton(buttonRow6, "Dump_DumpAttackSkillData", "Dump 攻击技能");
            UIFactory.SetLayoutElement(dumpAttackSkillButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpAttackSkillButton.OnClick += () =>
            {
                Debug.DumpAttackSkillData();
            };

            ButtonRef dumpAttrEnumButton = UIFactory.CreateButton(buttonRow6, "Dump_AttrEnum", "Dump 属性枚举");
            UIFactory.SetLayoutElement(dumpAttrEnumButton.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpAttrEnumButton.OnClick += () =>
            {
                Debug.DumpAttrEnumData();
            };


            //第7行
            GameObject buttonRow7 = UIFactory.CreateUIObject("buttonRow7", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow7, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow7, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpState = UIFactory.CreateButton(buttonRow7, "dumpState", "Dump 状态");
            UIFactory.SetLayoutElement(dumpState.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpState.OnClick += () =>
            {
                Debug.dumpState();
            };

            ButtonRef dumpSeasonTalent = UIFactory.CreateButton(buttonRow7, "dumpSeasonTalent", "Dump 赛季天赋");
            UIFactory.SetLayoutElement(dumpSeasonTalent.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpSeasonTalent.OnClick += () =>
            {
                Debug.dumpSeasonTalent();
            };

            ButtonRef dumpDeviceSkill = UIFactory.CreateButton(buttonRow7, "dumpDeviceSkill", "Dump DeviceSkill");
            UIFactory.SetLayoutElement(dumpDeviceSkill.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpDeviceSkill.OnClick += () =>
            {
                Debug.dumpDeviceSkill();
            };



            //第8行
            GameObject buttonRow8 = UIFactory.CreateUIObject("buttonRow8", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow8, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow8, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpPet = UIFactory.CreateButton(buttonRow8, "dumpPet", "Dump Pet");
            UIFactory.SetLayoutElement(dumpPet.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpPet.OnClick += () =>
            {
                Debug.dumpPet();
            };


            ButtonRef dumpS5CardPack = UIFactory.CreateButton(buttonRow8, "dumpS5CardPack", "Dump S5CardPack");
            UIFactory.SetLayoutElement(dumpS5CardPack.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpS5CardPack.OnClick += () =>
            {
                Debug.dumpS5CardPack();
            };

           


            //第8行
            GameObject buttonRow9 = UIFactory.CreateUIObject("buttonRow9", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow9, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow9, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpDice = UIFactory.CreateButton(buttonRow9, "dumpDice", "Dump S6 Dice");
            UIFactory.SetLayoutElement(dumpDice.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpDice.OnClick += () =>
            {
                Debug.dumpDice();
            };

            ButtonRef dumpStone = UIFactory.CreateButton(buttonRow9, "dumpStone", "Dump S7 Stone");
            UIFactory.SetLayoutElement(dumpStone.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpStone.OnClick += () =>
            {
                Debug.dumpS7_stone();
            };


            ButtonRef dumpEnhace = UIFactory.CreateButton(buttonRow9, "dumpEnhace", "Dump Enhace");
            UIFactory.SetLayoutElement(dumpEnhace.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpEnhace.OnClick += () =>
            {
                Debug.dumpEnhace();
            };

            ButtonRef dumpMonsterRelicData = UIFactory.CreateButton(buttonRow9, "dumpMonsterRelicData", "Dump MonsterRelicData");
            UIFactory.SetLayoutElement(dumpMonsterRelicData.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpMonsterRelicData.OnClick += () =>
            {
                Debug.dumpMonsterRelicData();
            };



            //第10行
            GameObject buttonRow10 = UIFactory.CreateUIObject("buttonRow10", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow10, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow10, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpNPC = UIFactory.CreateButton(buttonRow10, "dumpNPC", "Dump NPC");
            UIFactory.SetLayoutElement(dumpNPC.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpNPC.OnClick += () =>
            {
                Debug.dumpNPC();
            };

            //第11行
            GameObject buttonRow11 = UIFactory.CreateUIObject("buttonRow11", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow11, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow11, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef archiveKey = UIFactory.CreateButton(buttonRow11, "dumpArchiveKey", "存档Key解密");
            UIFactory.SetLayoutElement(archiveKey.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            archiveKey.OnClick += () =>
            {
                Debug.dumpArchiveKey();
            };

            //第12行
            GameObject buttonRow12 = UIFactory.CreateUIObject("buttonRow12", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow12, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow12, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpSeasonTask = UIFactory.CreateButton(buttonRow12, "dumpSeasonTask", "赛季信息(任务,奖励)");
            UIFactory.SetLayoutElement(dumpSeasonTask.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpSeasonTask.OnClick += () =>
            {
                Debug.dumpSeasonTask();
            };

            ButtonRef dumpWeaponSkins = UIFactory.CreateButton(buttonRow12, "dump武器皮肤", "武器皮肤数据");
            UIFactory.SetLayoutElement(dumpWeaponSkins.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpWeaponSkins.OnClick += () =>
            {
                Debug.dumpWeaponSkins();
            };


            ButtonRef dumpForbidData = UIFactory.CreateButton(buttonRow12, "dumpForbidData", "技能屏蔽规则");
            UIFactory.SetLayoutElement(dumpForbidData.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpForbidData.OnClick += () =>
            {
                Debug.dumpForbid();
            };


            //第13行
            GameObject buttonRow13 = UIFactory.CreateUIObject("buttonRow13", this.ContentRoot);
            UIFactory.SetLayoutElement(buttonRow13, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(buttonRow13, false, false, true, true, 5, 2, 2, 2, 2);

            ButtonRef dumpUnlockData = UIFactory.CreateButton(buttonRow13, "dumpUnlockData", "解锁进度");
            UIFactory.SetLayoutElement(dumpUnlockData.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpUnlockData.OnClick += () =>
            {
                Debug.dumpUnlock();
            };


            ButtonRef dumpStandByAction = UIFactory.CreateButton(buttonRow13, "候场动作", "候场动作");
            UIFactory.SetLayoutElement(dumpStandByAction.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpStandByAction.OnClick += () =>
            {
                Debug.dumpStandByAction();
            };

            ButtonRef dumpEmotion = UIFactory.CreateButton(buttonRow13, "表情", "表情");
            UIFactory.SetLayoutElement(dumpEmotion.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpEmotion.OnClick += () =>
            {
                Debug.dumpEmotion();
            };

            ButtonRef dumpFrameData = UIFactory.CreateButton(buttonRow13, "边框", "边框");
            UIFactory.SetLayoutElement(dumpFrameData.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpFrameData.OnClick += () =>
            {
                Debug.dumpFrameData();
            };

            ButtonRef dumpSeasonShop = UIFactory.CreateButton(buttonRow13, "dumpSeasonShop", "赛季商店");
            UIFactory.SetLayoutElement(dumpSeasonShop.Component.gameObject, minHeight: 23, flexibleHeight: 0, minWidth: 100, flexibleWidth: 650);
            dumpSeasonShop.OnClick += () =>
            {
                Debug.dumpSeasonShop();
            };
        }
    }
}
