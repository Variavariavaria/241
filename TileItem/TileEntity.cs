using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAI.TileItem
{
    public class TileEntity : iTileItem
    {
        Node3D _model;
        string _name;
        public TileEntity(string name, Node3D model)
        {
            _name = name;
            _model = model;
        }
        public string Name
        {
            get { return _name; }
            set {}
        }
        public Node3D Model
        {
            get { return _model; }
            set {}
        }
    }
}
