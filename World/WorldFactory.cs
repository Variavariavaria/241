using Godot;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ZAI.ConsoleModule;
using ZAI.TileItem;
using ZAI.World;

namespace ZAI.World
{
	internal partial class WorldFactory : Node
	{
		private readonly Random ran = new Random();
		public WorldBase CreateWorld_Debug1(int width, int height)
		{
			WorldBase newworld = new WorldBase(width, height);

			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					Node3D defaultModel = null;
					switch (ran.Next(1, 4))
					{
						case 1:
							{
								var packed = GD.Load<PackedScene>("res://debugRes/tileMetal1.tscn");
								defaultModel = packed.Instantiate<Node3D>();
								break;
							}
						case 2:
							{
								var packed = GD.Load<PackedScene>("res://debugRes/tileNet1.tscn");
								defaultModel = packed.Instantiate<Node3D>();
								break;
							}
						case 3:
							{
								var packed = GD.Load<PackedScene>("res://debugRes/tileSheet1.tscn");
								defaultModel = packed.Instantiate<Node3D>();
								break;
							}
						default:
							{
								ConsoleInstance.Instance.LogError("Model was not created for tile (" + x + ", " + y + ")");
								break;
							}
					}
					List<iTileItem> defaultItems = new List<iTileItem>();
					TileContent tileContent = new TileContent(defaultModel, defaultItems);
					newworld.SetCell(x, y, tileContent);
				}
			}
			
			for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height+1; y++)
                {
					WallContent wall = GenerateWall();
					newworld.SetEdge(false, x, y, wall);
                }
            }

            for (int x = 0; x < width+1; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    WallContent wall = GenerateWall();
                    newworld.SetEdge(true, x, y, wall);
                }
            }

            return newworld;
		}
		public WallContent GenerateWall()
		{
			Node3D mdl;
            var walltypes = Enum.GetValues<WallType>();
            int indx = ran.Next(walltypes.Length);
            switch (walltypes[indx])
			{
				case (WallType.Solid):
					{
						var mmddll = GD.Load<PackedScene>("res://debugRes/wall1.tscn");
                        mdl = mmddll.Instantiate<Node3D>();
                        break;
					}
                case (WallType.Door):
                    {
                        var mmddll = GD.Load<PackedScene>("res://debugRes/door1.tscn");
                        mdl = mmddll.Instantiate<Node3D>();
                        break;
                    }
                case (WallType.Fence):
                    {
                        var mmddll = GD.Load<PackedScene>("res://debugRes/fence1.tscn");
                        mdl = mmddll.Instantiate<Node3D>();
                        break;
                    }
                case (WallType.Window):
                    {
                        var mmddll = GD.Load<PackedScene>("res://debugRes/window1.tscn");
                        mdl = mmddll.Instantiate<Node3D>();
                        break;
                    }
                default:
					{
						var mmddll = GD.Load<PackedScene>("res://debugRes/empty.tscn");
						mdl = mmddll.Instantiate<Node3D>();
                        break;
					}
			}
            WallContent wall = new WallContent(mdl, walltypes[indx]);
            return wall;
        }
	}
}
