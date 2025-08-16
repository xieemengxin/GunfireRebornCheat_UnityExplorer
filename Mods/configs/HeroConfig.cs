using GuGuMod.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.configs
{
    class HeroConfig
    {

        public static Dictionary<int,IHeroPanel> heroContentPanels = new Dictionary<int,IHeroPanel>();

        //小玖导弹连发
        public static ConfigElement<bool> xiaoJiu_Missel_nocd;

        //ling无条件斩杀
        public static ConfigElement<bool> Ling_executeNoDemand;
        public static ConfigElement<bool> Ling_hitFlawNoDemand;
        public static ConfigElement<bool> Ling_FlawUp;
        public static ConfigElement<int> Ling_FlawSizeRate;
        public static ConfigElement<int> Ling_FlawHitCount;

        //紫鸮
        public static ConfigElement<bool> owlUp;
        public static ConfigElement<bool> owlTopE;
        public static ConfigElement<int> owlCardNum;
        public static ConfigElement<int> owlCardQuality;

        //璃
        public static ConfigElement<bool> liUp;
        public static ConfigElement<bool> liEnergy;

        //墨球增强
        public static ConfigElement<bool> moqiuUp;


        //猴子
        public static ConfigElement<bool> monkeyUp;
        public static ConfigElement<int> monkeySpreadNum;
        public static ConfigElement<int> monkeyRepeatNum;


        public static void CreateConfigElements()
        {
            xiaoJiu_Missel_nocd = new("小玖导弹连发", "小玖导弹连发", true);
            Ling_executeNoDemand = new("ling无条件斩杀", "ling无条件斩杀", true);
            Ling_hitFlawNoDemand = new("ling无条件命中弱点", "ling无条件命中弱点", true);
            Ling_FlawUp = new("ling弱点放大", "ling弱点放大", true);
            Ling_FlawSizeRate = new("ling弱点放大倍率", "ling弱点放大倍率", 1);
            Ling_FlawHitCount = new("ling弱点打击次数", "ling弱点打击次数", 10);


            owlUp = new("紫鸮强化", "紫鸮强化", true);
            owlTopE = new("紫鸮永远满E", "紫鸮永远满E", true);
            owlCardNum = new("紫鸮Q数量", "紫鸮Q数量", 0);
            owlCardQuality = new("紫鸮卡牌等级", "紫鸮卡牌等级", 0);


            liUp = new("璃强化", "璃强化", true);
            liEnergy = new("璃满E", "璃满E", true);

            moqiuUp = new("墨球", "墨球", true);

            monkeyUp = new("猴子增强", "猴子增强", true);
            monkeySpreadNum = new("猴子E目标数", "猴子E目标数", 4);
            monkeyRepeatNum = new("E重复次数", "E重复次数", 1);

        }
    }
}
