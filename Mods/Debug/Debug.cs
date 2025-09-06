using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Converters;
using Il2CppSystem.Collections.Generic;

namespace GuGuMod.Mods.Debug
{
 
    

    class Debug :BaseMod
    {
        private static readonly string dumpPath = Path.Combine(GuGuCore.ExplorerFolder, "Dumps");
        
        void Start() {
            // 检查Dumps文件夹是否存在，如果不存在则创建
            try
            {


                // 检查目录是否存在
                if (!Directory.Exists(dumpPath))
                {
                    GuGuCore.Log($"创建Dumps文件夹: {dumpPath}");
                    Directory.CreateDirectory(dumpPath);
                }
                else
                {
                    GuGuCore.Log($"Dumps文件夹已存在: {dumpPath}");
                }
            }
            catch (Exception ex)
            {
                GuGuCore.Log($"创建Dumps文件夹时出错: {ex.Message}");
            }
        }
        public static void DumpCareerData()
        {
            string filePath = Path.Combine(dumpPath, "英雄.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.HeroData.GetInstance().m_HeroData, Formatting.Indented));
                writer.Flush();
            }

        }
        public static void DumpCareerSkillData() {
            string filePath = Path.Combine(dumpPath, "英雄大招.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8)) 
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.CareerSkilldata.GetInstance().m_Data, Formatting.Indented)); 
                writer.Flush(); 
            }

        }
        public static void DumpThrowSkillData()
        {
            string filePath = Path.Combine(dumpPath, "投掷技能.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ThrowSkillData.GetInstance().m_Data, Formatting.Indented));
                writer.Flush();
            }

        }


        public static void DumpTalentData()
        {
            string filePath = Path.Combine(dumpPath, "天赋.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.TalentData.GetInstance().m_TalentDataDict, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpRelicData()
        {
            string filePath = Path.Combine(dumpPath, "秘券.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.RelicData.GetInstance().m_RelicDataDict, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpInscriptionData()
        {
            string filePath = Path.Combine(dumpPath, "铭刻.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.inscriptionData.GetInstance().m_InscriptionDict, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpBenedictionData()
        {
            string filePath = Path.Combine(dumpPath, "灵佑.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.BenedictionData.GetInstance().m_BenedictionData, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpRelicTalentData()
        {
            string filePath = Path.Combine(dumpPath, "秘券的天赋.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.RelicTalentData.GetInstance().allTableData, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpPetData()
        {
            string filePath = Path.Combine(dumpPath, "宠物List.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetData.GetInstance().allPet, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "宠物Dict.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetData.GetInstance()._petData, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "宠物Group.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetData.GetInstance()._petGroup, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpPetAbility()
        {
            string filePath = Path.Combine(dumpPath, "宠物能力.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetAbilityData.GetInstance()._petData, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "宠物被排除的能力.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetAbilityData.GetInstance()._petExclusiveDict, Formatting.Indented));
                writer.Flush();
            }

        }

        public static void DumpEnhance()
        {
            string filePath = Path.Combine(dumpPath, "强化.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.EnhanceData.GetInstance().EnhancesData, Formatting.Indented));
                writer.Flush();
            }


        }

        public static void DumpHeroRelevance()
        {
            string filePath = Path.Combine(dumpPath, "英雄相关.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.HerorelevanceData.GetInstance().m_HerorelevanceData, Formatting.Indented));
                writer.Flush();
            }


        }

        public static void DumpMonster()
        {
            string filePath = Path.Combine(dumpPath, "怪物.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.MonsterInfoData.GetInstance().MIData, Formatting.Indented));
                writer.Flush();
            }


        }

        public static void DumpCommonActiveSkill()
        {
            string filePath = Path.Combine(dumpPath, "普通技能.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.CommonAtiveSkillData.GetInstance().m_Data, Formatting.Indented));
                writer.Flush();
            }


        }

        public static void DumpAttackSkillData()
        {
            string filePath = Path.Combine(dumpPath, "攻击技能.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.AttackSkillData.GetInstance().m_ASData, Formatting.Indented));
                writer.Flush();
            }
        }
        public static Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> ToIl2CppDictionary<TKey, TValue>(System.Collections.Generic.Dictionary<TKey, TValue> systemDict)
        {
            var il2cppDict = new Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>();
            foreach (var pair in systemDict)
            {
                il2cppDict.Add(pair.Key, pair.Value);
            }
            return il2cppDict;
        }
        public static void DumpAttrEnumData()
        {
            string filePath = Path.Combine(dumpPath, "属性枚举.json");
   

            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                Il2CppSystem.Collections.Generic.Dictionary<String, Il2CppSystem.Collections.Generic.Dictionary<string, int>> data = new Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppSystem.Collections.Generic.Dictionary<string, int>>();

                var WeaponPropInt = Enum.GetValues(typeof(STR_ENUM.WeaponPropInt))
                        .Cast<STR_ENUM.WeaponPropInt>()
                         .ToDictionary(
                            e => e.ToString(),  
                                 e => (int)e       
                        );
                data.Add("STR_ENUM.WeaponPropInt", ToIl2CppDictionary(WeaponPropInt));

                var BASIC_PROP_LIST = Enum.GetValues(typeof(STR_ENUM.BASIC_PROP_LIST))
                        .Cast<STR_ENUM.BASIC_PROP_LIST>()
                         .ToDictionary(
                            e => e.ToString(),
                                 e => (int)e
                        );
                data.Add("STR_ENUM.BASIC_PROP_LIST", ToIl2CppDictionary(BASIC_PROP_LIST));

                var INFO_PROP_LIST = Enum.GetValues(typeof(STR_ENUM.INFO_PROP_LIST))
                       .Cast<STR_ENUM.INFO_PROP_LIST>()
                        .ToDictionary(
                           e => e.ToString(),
                                e => (int)e
                       );
                data.Add("STR_ENUM.INFO_PROP_LIST", ToIl2CppDictionary(INFO_PROP_LIST));

                var BEFORE_INFO_PROP_LIST = Enum.GetValues(typeof(STR_ENUM.BEFORE_INFO_PROP_LIST))
                       .Cast<STR_ENUM.BEFORE_INFO_PROP_LIST>()
                        .ToDictionary(
                           e => e.ToString(),
                                e => (int)e
                       );
                data.Add("STR_ENUM.BEFORE_INFO_PROP_LIST", ToIl2CppDictionary(BEFORE_INFO_PROP_LIST));

                writer.Write(JsonConvert.SerializeObject(data, Formatting.Indented));
                writer.Flush();
            }
        }

        public static void DumpItemData()
        {
            string filePath = Path.Combine(dumpPath, "可用物_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_AvaibleData, Formatting.Indented));
                writer.Flush();
            }


            filePath = Path.Combine(dumpPath, "子弹_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_BulletDataDict, Formatting.Indented));
                writer.Flush();
            }


            filePath = Path.Combine(dumpPath, "普通掉落_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_ComDropDataDict, Formatting.Indented));
                writer.Flush();
            }


            filePath = Path.Combine(dumpPath, "药品_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_DrugDataDict, Formatting.Indented));
                writer.Flush();
            }


            filePath = Path.Combine(dumpPath, "物品种类_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_ItemTypeDataDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "关键物品_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_KeyItemDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "稀有物品_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_RareItemData, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "奖励_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_RewardDataDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "武器_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.ItemData.GetInstance().m_WeaponDataDict, Formatting.Indented));
                writer.Flush();
            }

        }


        public static void dumpState()
        {

            string filePath = Path.Combine(dumpPath, "状态_ITEM.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.StateData.GetInstance().m_StateDataDict, Formatting.Indented));
                writer.Flush();
            }
        }

        public static void dumpSeasonTalent()
        {

            string filePath = Path.Combine(dumpPath, "赛季天赋_ALL.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.SeasonTalentData.GetInstance().allSeasonTalent, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "赛季天赋.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.SeasonTalentData.GetInstance()._seasontalentData, Formatting.Indented));
                writer.Flush();
            }
        }

        public static void dumpDeviceSkill()
        {

            string filePath = Path.Combine(dumpPath, "DeviceData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.DevicedData.GetInstance().deviceDatas, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "DeviceComp.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.DevicecompData.GetInstance().devicecompDatas, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "DevicePfSkill.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.DevicepfData.GetInstance().m_Data, Formatting.Indented));
                writer.Flush();
            }

        }


        public static void dumpPet()
        {

            string filePath = Path.Combine(dumpPath, "PetData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetData.GetInstance()._petData, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "PetPfData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetPFData.GetInstance().m_PetPFDataDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "PetAbility.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetAbilityData.GetInstance()._petData, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "PetAbilityGroup.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetAbilityGroupData.GetInstance()._petAbilityGroupData, Formatting.Indented));
                writer.Flush();
            }
            filePath = Path.Combine(dumpPath, "PetAbilityTemplate.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.PetAbilityTemplate.GetInstance().m_PetAbilityTemplateDict, Formatting.Indented));
                writer.Flush();
            }
        }


        public static void dumpS5CardPack()
        {

            string filePath = Path.Combine(dumpPath, "S5_CardPack.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.S5CardPackData.GetInstance().CardPackDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "S5_Wand.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.WandData.GetInstance().m_WandDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "S5_WandComp.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.WandCompData.GetInstance().m_WandCompDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "S5_WandAbilityData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.WandAbilityData.GetInstance().wandAbilityDict, Formatting.Indented));
                writer.Flush();
            }

        }

       

        internal static void dumpDice()
        {
            string filePath = Path.Combine(dumpPath, "S6_DiceAbilityData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.S6DiceAbilityData.GetInstance().S6DiceDict, Formatting.Indented));
                writer.Flush();
            }

            filePath = Path.Combine(dumpPath, "S5_DiceSpecialItemData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.S6DiceSpecialItemData.GetInstance().SpecialItemDict, Formatting.Indented));
                writer.Flush();
            }

          
        }



        internal static void dumpEnhace()
        {
            string filePath = Path.Combine(dumpPath, "Enhance.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.EnhanceData.GetInstance().EnhancesData, Formatting.Indented));
                writer.Flush();
            }
        }


        internal static void dumpMonsterRelicData()
        {
            string filePath = Path.Combine(dumpPath, "MonsterRelicData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.MonsterRelicData.GetInstance().m_RelicDataDict, Formatting.Indented));
                writer.Flush();
            }
        }


        internal static void dumpNPC()
        {
            string filePath = Path.Combine(dumpPath, "FightNpcData.json");
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(JsonConvert.SerializeObject(DataHelper.FightNpcData.GetInstance().m_FightNpcDataDict, Formatting.Indented));
                writer.Flush();
            }

        }
    }
}
