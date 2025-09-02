using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuGuMod.Mods.Utils
{
    class LayerBackUp
    {
      
        public static LayerMask bulletCrossWall = 1 << LayerMask.NameToLayer("Monster") | 1 << Layer.CanDestroy | 1 << Layer.PenetrateNPC | 1 << Layer.Powerball;


      



    }
}
