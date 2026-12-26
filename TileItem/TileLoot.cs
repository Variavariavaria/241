using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAI.TileItem
{
    public class TileLoot //: iTileItem
    {
        string _name;
        public TileLoot(string name)
        {
            _name = name;
        }

        public string Name
        {
            get { return _name; }
            set { }
        }
    }
}
