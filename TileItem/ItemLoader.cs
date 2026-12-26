using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using ZAI.World;

namespace ZAI.TileItem
{
    internal partial class ItemLoader : Node3D
    {
        public void summonItem(iTileItem item, WorldBase world, int x, int y)
        {
            TileContent tile = world.GetCell(x, y);
            tile._TileItems.Add(item);
        }
    }
}
