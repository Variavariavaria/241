using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAI.TileItem
{
    public interface iTileItem
    {
        string Name { get; set; }
        Node3D Model { get; set; }
    }
}
