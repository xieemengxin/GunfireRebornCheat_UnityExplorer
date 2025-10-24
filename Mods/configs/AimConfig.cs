using GuGuMod.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.configs
{
    class AimConfig
    {
        //静默追踪
        public static ConfigElement<bool> slientAim;
        public static ConfigElement<bool> muzzleAim;
        public static ConfigElement<bool> bulletNoCollider;
        public static ConfigElement<bool> shuriken;
        public static ConfigElement<bool> espSwitch;


        //弱点放大
        public static ConfigElement<bool> weakReSize;
        public static ConfigElement<float> weakSizeRate;

        // 搜索范围
        public static ConfigElement<float> searchAngle;
        public static ConfigElement<float> searchDis;



        // 状态过滤
        public static ConfigElement<bool> lockPetrochemical;
        public static ConfigElement<bool> isCheckMonsterWeakness;
        public static ConfigElement<bool> isBlocked;




        /**
        float searchAngle, 
        float searchDis, 
        bool lockHideDoor,
        Vector3 startPos = default(Vector3),
        Vector3 forward = default(Vector3),
        bool lockSumm = false,
        bool isBlocked = false, 
        bool lockPetrochemical = true, 
        bool isCheckMonsterCenter = false, 
        bool isCheckHeight = false, 
        float heightThreshold = 0f, 
        bool searchByDistance = false,
        bool lockCanDestroy = false, 
        int perform = 0,
        bool isIgnoreWudi = false, 
        bool isMonsterFirst = false, 
        bool lockExplode = false, 
        float canDesLockAngle = 0f, 
        bool isCheckMonsterWeakness = false, 
        bool chargeMask = false
         */

        public static void CreateConfigElements()
        {
            slientAim = new("静默追踪",
                "静默追踪",
                true);

            bulletNoCollider = new("子弹穿墙", "穿墙", true);
            muzzleAim = new("路飞",
               "子弹堵脸",
               true);

            shuriken = new("手里剑",
              "飞镖会在怪之间反弹，而非建筑",
              true);

            espSwitch = new("透视",
             "透视开关",
             true);

            weakReSize = new("弱点放大",
                "弱点放大",
                true);

            weakSizeRate = new("弱点放大倍率",
                "弱点放大倍率",
                1f);


            // 搜索范围
            searchAngle = new ConfigElement<float>("搜索角度", "定义检测的扇形角度范围", 45.0f);
            searchDis = new ConfigElement<float>("搜索距离", "定义检测的最大水平距离", 100.0f);


            // 状态过滤
            lockPetrochemical = new ConfigElement<bool>("锁石化", "是否过滤石化状态目标", true);
            isCheckMonsterWeakness = new ConfigElement<bool>("优先弱点", "优先瞄准弱点", true);
            isBlocked = new ConfigElement<bool>("过滤掩体", "是否过滤掩体", true);

        }
    }
}
