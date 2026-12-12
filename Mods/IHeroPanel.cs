using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods
{
    interface IHeroPanel
    {
       int HeroId { get; set; }

        GameObject contentPanel { get; set; }
        void ConstructHeroPanel();
    }
}
