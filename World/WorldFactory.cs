using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Godot;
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
					// Create a new TileContent with a default model and an empty list of items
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
			return newworld;
		}

	}
}
