using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI.Widgets.ScrollView;
using UniverseLib.UI;
using UniverseLib.UI.Widgets;
using UniverseLib.UI.Models;
using Dictionary =  Il2CppSystem.Collections.Generic;
using DataHelper;
using GuGuMod.Mods;
using GuGuMod.Mods.configs;


namespace GuGuMod.UI.Panels
{
    class HeroPanel:UEPanel
    {
        public HeroPanel(UIBase owner) : base(owner)
        {
        }

        public override UIManager.Panels PanelType => UIManager.Panels.Heros;

        public override string Name => "Heros";

        public override int MinWidth => 350;
        public override int MinHeight => 750;
        public override Vector2 DefaultAnchorMin => new(0.5f, 0.03f);
        public override Vector2 DefaultAnchorMax => new(0.9f, 0.2f);

        public static GameObject scrollContent;
        
        public static Dictionary<int, GameObject> heroContentPanels = new Dictionary<int, GameObject>();
        public static Dictionary<int, ButtonRef> heroExpandButtons = new Dictionary<int, ButtonRef>();




        protected override void ConstructPanelContent()
        {
            // 创建带滚动条的主容器
            GameObject herosScrollView = UIFactory.CreateScrollView(this.ContentRoot, "HerosScrollView", out scrollContent,out AutoSliderScrollbar autoSliderScrollbar);
            UIFactory.SetLayoutElement(herosScrollView, minWidth: 350, minHeight: 750);

            // 设置内容容器的垂直布局
            UIFactory.SetLayoutGroup<VerticalLayoutGroup>(scrollContent, false, false, true, true, 5, 5, 5, 5, 5);


           


            //在滚动容器中创建所有英雄的滑动视图
            RefreshAllHeroSection(null);

         

        }

        public void RefreshAllHeroSection( Il2CppSystem.Collections.Generic.Dictionary<int, herodataclass> m_HeroData)
        {
            if (m_HeroData == null)
                return;

            heroContentPanels.Clear();
            heroExpandButtons.Clear();
            // 先清除现有内容
            foreach (Transform child in scrollContent.transform)
            {
                GameObject.Destroy(child.gameObject);
            }

            //添加刷新按钮
            ButtonRef refreshButton = UIFactory.CreateButton(scrollContent, "RefreshButton", "加载英雄数据", new Color(0.2f, 0.2f, 0.2f));
            UIFactory.SetLayoutElement(refreshButton.Component.gameObject, minHeight: 25, minWidth: 60, flexibleWidth: 0);
            refreshButton.OnClick += () =>
            {
          
                //绘制英雄菜单
                foreach (KeyValuePair<int, GameObject> heroContent in heroContentPanels)
                {
                    IHeroPanel heroPanel = HeroConfig.heroContentPanels.GetValueOrDefault(heroContent.Key);
                    if (heroPanel == null)
                        continue;

                    heroPanel.ConstructHeroPanel();
                }
                // 强制刷新布局
                LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent.GetComponent<RectTransform>());

 
            };

            foreach (Il2CppSystem.Collections.Generic.KeyValuePair<int, herodataclass> hero in m_HeroData) {
                BepInPluginLoader.Log.LogWarning($"正在创建英雄UI: ID={hero.Value.Career}, 名称={hero.Value.Name}");
                // 创建英雄标题行
                GameObject headerObj = UIFactory.CreateUIObject($"Hero_Header_{hero.Value.Career}", scrollContent);
                UIFactory.SetLayoutElement(headerObj, minHeight: 30, flexibleWidth: 9999);
                UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(headerObj, false, false, true, true, 5, 2, 2, 2, 2);

                // 添加展开/折叠按钮
                ButtonRef expandButton = UIFactory.CreateButton(headerObj, $"Hero_ExpandButton_{hero.Value.Career}", "+", new Color(0.2f, 0.2f, 0.2f));
                UIFactory.SetLayoutElement(expandButton.Component.gameObject, minHeight: 25, minWidth: 25);
                heroExpandButtons[hero.value.Career] = expandButton;

                // 添加英雄名称
                Text nameLabel = UIFactory.CreateLabel(headerObj, $"Hero_NameLabel_{hero.Value.Career}", hero.Value.Name, TextAnchor.MiddleLeft, Color.white, true, 14);
                UIFactory.SetLayoutElement(nameLabel.gameObject, minHeight: 25, flexibleWidth: 9999);

                // 创建英雄内容区域（初始折叠）
                GameObject contentObj = UIFactory.CreateUIObject($"Hero_Content_{hero.Value.Career}", scrollContent);
                UIFactory.SetLayoutElement(contentObj, flexibleWidth: 9999);
                UIFactory.SetLayoutGroup<VerticalLayoutGroup>(contentObj, false, false, true, true, 2, 15, 2, 2, 2);
                contentObj.SetActive(false);
                heroContentPanels[hero.Value.Career] = contentObj;

                // 添加展开/折叠逻辑
                expandButton.OnClick += () => ToggleHeroContent(hero.Value.Career);
            }
            // 强制刷新布局
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContent.GetComponent<RectTransform>());
        }

        private void ToggleHeroContent(int heroId)
        {
            if (heroContentPanels.TryGetValue(heroId, out GameObject content) &&
                heroExpandButtons.TryGetValue(heroId, out ButtonRef button))
            {
                bool isExpanded = !content.activeInHierarchy;
                content.SetActive(isExpanded);

                // 更新按钮文本
                button.ButtonText.text = isExpanded ? "-" : "+";
            }
        }
    }
}
