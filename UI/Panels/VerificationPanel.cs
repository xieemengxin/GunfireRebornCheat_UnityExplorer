using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniverseLib.UI;

namespace GuGuMod.UI.Panels
{
    class VerificationPanel : UEPanel
    {
        public VerificationPanel(UIBase owner) : base(owner)
        {
        }

        public override UIManager.Panels PanelType => UIManager.Panels.Verification;

        public override string Name => "Verification";

        public override int MinWidth => 350;
        public override int MinHeight => 750;
        public override Vector2 DefaultAnchorMin => new(0.5f, 0.03f);
        public override Vector2 DefaultAnchorMax => new(0.9f, 0.2f);

        protected override void ConstructPanelContent()
        {
            GameObject optionsRow = UIFactory.CreateUIObject("OptionsRow", this.ContentRoot);
            UIFactory.SetLayoutElement(optionsRow, minHeight: 25, flexibleWidth: 9999);
            UIFactory.SetLayoutGroup<HorizontalLayoutGroup>(optionsRow, false, false, true, true, 5, 2, 2, 2, 2);



        }
    }
}
