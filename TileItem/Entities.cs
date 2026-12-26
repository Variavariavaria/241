using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAI.TileItem
{
    internal partial class Entities : Node
    {
        public TileEntity DebugUnit1 = null;
        public void LoadEntities()
        {
            var packed = GD.Load<PackedScene>("res://debugRes/debugEntityModel1.tscn");
            Node3D model = packed.Instantiate<Node3D>();
            DebugUnit1 = new TileEntity("DebugUnit1", model);
        }
    }
}
