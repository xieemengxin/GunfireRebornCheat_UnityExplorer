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

        //弱点放大
        public static ConfigElement<bool> weakReSize;
        public static ConfigElement<float> weakSizeRate;

        // 搜索范围
        public static ConfigElement<float> searchAngle;
        public static ConfigElement<float> searchDis;

        // 锁定相关
        public static ConfigElement<bool> lockHideDoor;
        public static ConfigElement<bool> lockSumm;
        public static ConfigElement<bool> isBlocked;

        // 状态过滤
        public static ConfigElement<bool> lockPetrochemical;

        // 检测模式
        public static ConfigElement<bool> isCheckMonsterCenter;
        public static ConfigElement<bool> isCheckHeight;
        public static ConfigElement<float> heightThreshold;
        public static ConfigElement<bool> searchByDistance;

        // 特殊目标
        public static ConfigElement<bool> lockCanDestroy;
        public static ConfigElement<int> perform;

        // 战斗规则
        public static ConfigElement<bool> isIgnoreWudi;
        public static ConfigElement<bool> isMonsterFirst;
        public static ConfigElement<bool> lockExplode;
        public static ConfigElement<float> canDesLockAngle;
        public static ConfigElement<bool> isCheckMonsterWeakness;
        public static ConfigElement<int> chargeMask;

    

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

            weakReSize = new("弱点放大",
                "弱点放大",
                true);

            weakSizeRate = new("弱点放大倍率",
                "弱点放大倍率",
                1f);


            // 搜索范围
            searchAngle = new ConfigElement<float>("搜索角度", "定义检测的扇形角度范围", 45.0f);
            searchDis = new ConfigElement<float>("搜索距离", "定义检测的最大水平距离", 100.0f);

            // 锁定相关
            lockHideDoor = new ConfigElement<bool>("锁门", "是否锁定隐藏门对象", true);
            lockSumm = new ConfigElement<bool>("锁召唤物", "是否锁定召唤生物", true);
            isBlocked = new ConfigElement<bool>("遮挡检测", "是否检查物理遮挡", true);

            // 状态过滤
            lockPetrochemical = new ConfigElement<bool>("锁石化", "是否过滤石化状态目标", true);

            // 检测模式
            isCheckMonsterCenter = new ConfigElement<bool>("中心检测", "是否检测怪物中心点", false);
            isCheckHeight = new ConfigElement<bool>("高度检测", "启用垂直高度过滤", false);
            heightThreshold = new ConfigElement<float>("高度阈值", "允许的最大垂直高度差", 0f);
            searchByDistance = new ConfigElement<bool>("距离优先", "true=按距离排序 false=按角度排序", false);

            // 特殊目标
            lockCanDestroy = new ConfigElement<bool>("锁可破坏物", "是否锁定可破坏物体", true);
            perform = new ConfigElement<int>("执行标记", "特殊行为标记位", 0);

            // 战斗规则
            isIgnoreWudi = new ConfigElement<bool>("无视无敌", "是否忽略无敌状态目标", true);
            isMonsterFirst = new ConfigElement<bool>("怪物优先", "强制怪物在排序中优先", true);
            lockExplode = new ConfigElement<bool>("锁爆炸物", "是否锁定爆炸类目标", true);
            canDesLockAngle = new ConfigElement<float>("破坏物范围", "可破坏物锁定角度容差", 0f);
            isCheckMonsterWeakness = new ConfigElement<bool>("弱点检测", "是否检测怪物弱点部位", true);
            chargeMask = new ConfigElement<int>("充能遮罩", "使用充能层级遮罩检测", 0);

        }
    }
}
