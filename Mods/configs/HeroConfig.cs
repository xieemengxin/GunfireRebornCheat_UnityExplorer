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
        public static ConfigElement<float> Ling_FlawSizeRate;
        public static ConfigElement<int> Ling_FlawHitCount;

        //紫鸮
        public static ConfigElement<bool> owlUp;
        public static ConfigElement<bool> owlTopE;
        public static ConfigElement<int> owlCardNum;
        public static ConfigElement<int> owlCardQuality;

        //璃
        public static ConfigElement<bool> liUp;
  

        //墨球增强
        public static ConfigElement<bool> moqiuUp;
        public static ConfigElement<float> moqiuWallRadius;

        //猴子
        public static ConfigElement<bool> monkeyUp;
        public static ConfigElement<int> monkeySpreadNum;
        public static ConfigElement<int> monkeyRepeatNum;

        // 仓绝
        public static ConfigElement<bool> lionUp;
        public static ConfigElement<bool> lionViewUp; 
        public static ConfigElement<bool> lionAdsorptionUp;
        public static ConfigElement<bool> lionHitUp;
        public static ConfigElement<float> cangJueAttSpeed;
        public static ConfigElement<int> lionChainTimes;
        public static ConfigElement<int> lionChainTimesUp;
        public static ConfigElement<float> cangJueAngle;
        public static ConfigElement<float> cangJueRadius;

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
       

            moqiuUp = new("墨球", "墨球", true);
            moqiuWallRadius = new("墨球墙大小倍数", "墨球墙大小", 2f);



            monkeyUp = new("猴子增强", "猴子增强", true);
            monkeySpreadNum = new("猴子E目标数", "猴子E目标数", 4);
            monkeyRepeatNum = new("E重复次数", "E重复次数", 1);


            lionUp = new("狮子增强", "狮子增强", true);
            cangJueAttSpeed = new("狮子攻速倍数", "狮子攻速倍数", 2f);
            lionViewUp = new("狮子操控优化", "狮子操控优化", true); 
            lionAdsorptionUp = new("狮子吸附增强", "狮子吸附增强", true); 
            lionHitUp = new("狮子命中优化", "狮子命中优化", true);
            lionChainTimes = new("狮子连击除数", "狮子连击除数", 4);
            lionChainTimesUp = new("狮子进阶式连击除数", "狮子进阶式连击除数", 2);
            cangJueAngle = new("狮子拳击角度", "狮子拳击角度", 90f);
            cangJueRadius = new("狮子拳击距离", "狮子拳击距离", 15f);
        }
    }
}
