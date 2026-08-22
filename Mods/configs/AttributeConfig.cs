using GuGuMod.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.configs
{
    class AttributeConfig
    {
        //无线子弹
        public static ConfigElement<bool> infiniteAmmo;
        public static ConfigElement<bool> dashUp;
        public static ConfigElement<float> dashDis;
        public static ConfigElement<bool> radiusUp;
        public static ConfigElement<float> radius;

        public static ConfigElement<bool> damintervalUp;
        public static ConfigElement<int> daminterval;

        public static ConfigElement<bool> keepTimeUp;
        public static ConfigElement<int> keepTime;
        public static ConfigElement<bool> airJump;
        public static ConfigElement<float> attDis;
        public static ConfigElement<float> pickUpRadius;
        public static ConfigElement<bool> airWall;
        public static ConfigElement<bool> noCollider;
        public static ConfigElement<bool> shake;
        public static ConfigElement<bool> attSpeed;
        public static ConfigElement<float> attSpeedRatio;
        public static ConfigElement<bool> esp;

        public static ConfigElement<bool> bulletSpeedUp;
        public static ConfigElement<int> bulletSpeed;

        public static ConfigElement<float> moveSpeedRatio;

        public static ConfigElement<bool> debugSwitch;

        public static ConfigElement<bool> remoteServerSwitch;
        public static ConfigElement<string> serverrIp;
        public static ConfigElement<string> serverPort;



        public static void CreateConfigElements() {
            infiniteAmmo = new("无限子弹",
                "无限子弹",
                true);

            dashUp = new("冲刺增强", "冲刺增强", true);
            dashDis = new("冲刺距离", "冲刺距离", 3f);

            radiusUp = new("范围增强", "范围增强", true);
            radius = new("范围", "范围", 3f);


            damintervalUp = new("伤害间隔增强", "伤害间隔增强", true);
            daminterval = new("伤害间隔", "伤害间隔", 1);


            keepTimeUp = new("持续时间增强", "持续时间增强", true);
            keepTime = new("持续时间", "持续时间", 1);

            airJump = new("踏空跳", "踏空跳", true);
            attDis = new("攻击距离", "攻击距离", 30f);

            attSpeed = new("攻击速度", "攻击速度", true);
            attSpeedRatio = new("攻速倍率", "攻速倍率", 2f);

            pickUpRadius = new("拾取范围", "拾取范围", 5f);

            airWall = new("去除空气墙", "去除空气墙", true);
            noCollider = new("穿墙", "穿墙", true);



            esp = new("怪物透视", "怪物透视", true);
            shake = new("去除屏幕震动", "去除屏幕震动", true);

            bulletSpeedUp = new("自定义子弹速度", "自定义子弹速度", true);
            bulletSpeed = new("子弹速度", "子弹速度", 100);


            moveSpeedRatio = new("移速倍率", "移速倍率", 2f);



            debugSwitch = new("调试开关", "调试开关", false);

            remoteServerSwitch = new("自定义服务器", "自定义服务器", false);
            serverrIp = new("服务器地址", "服务器地址","127.0.0.1");
            serverPort = new("服务器端口", "服务器端口", "6357");
        }

    }
}
