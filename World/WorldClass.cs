using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZAI.TileItem;
using ZAI.ConsoleModule;

namespace ZAI.World
{
	public partial class WorldBase
	{
		public int width { get; }
		public int height { get; }
		private readonly TileContent[,] _worldtiles;
		private readonly WallContent[,] _horizontalWalls;
		private readonly WallContent[,] _verticalWalls;
		public WorldBase(int _width, int _height)
		{
			width = _width;
			height = _height;
			_worldtiles = new TileContent[width, height];
			_horizontalWalls = new WallContent[width, (height+1)];
			_verticalWalls = new WallContent[(width+1), height];
			ConsoleInstance.Instance.Log("WorldBase initialized with dimensions: " + width + "x" + height);
		}
		public TileContent GetCell(int x, int y)
		{
			ConsoleInstance.Instance.Log("attempting to access cell at (" + x + ", " + y + ")...");
			if (x < 0 || x >= width || y < 0 || y >= height)
			{
				ConsoleInstance.Instance.LogError($"Coordinates ({x}, {y}): Out of bounds");
				return null;
			}
			ConsoleInstance.Instance.Log("...successful");
			return _worldtiles[x, y];
		}
		public void SetCell(int x, int y, TileContent content)
		{
			ConsoleInstance.Instance.Log("attempting to set cell at (" + x + ", " + y + ")...");
			if (x < 0 || x >= width || y < 0 || y >= height)
			{
				ConsoleInstance.Instance.LogError($"Coordinates ({x}, {y}): Out of bounds");
				return;
			}
			_worldtiles[x, y] = content;
			ConsoleInstance.Instance.Log("...successful");
		}
		public WallContent GetEdge(Vector2I a, Vector2I b)
		{
			ConsoleInstance.Instance.Log("attempting to access wall between (" + a + ") and (" + b + ")");
			if (!AreAdjacent(a, b)) ConsoleInstance.Instance.LogError($"Cells ({a}), ({b}) are not adjacent");
			if (a.X == b.X) return _horizontalWalls[a.X, Math.Max(a.Y, b.Y)];
			ConsoleInstance.Instance.Log("Accessing vertical wall between (" + a + ") and (" + b + ") was successful");
			return _verticalWalls[Math.Max(a.X, b.X), a.Y];
		}

		public WallContent GetEdgeAlternative(bool isVertical, int x, int y)
		{
			WallContent item;
			if (isVertical)
			{
				item = _verticalWalls[x, y];

			}
			else
			{
				item = _horizontalWalls[x, y];
			}
			return item;
		}
		public void SetEdge(bool isVertical, int x, int y, WallContent wallcontent)
		{
			if (isVertical)
			{
				_verticalWalls[x, y] = wallcontent;
			}
			else
			{
				_horizontalWalls[x, y] = wallcontent;
			}
		}
		public bool CanMove(Vector2I from, Vector2I to)
		{
			ConsoleInstance.Instance.Log("Testing if movement from (" + from + ") to (" + to + ") is possible");
			if (!AreAdjacent(from, to)) { ConsoleInstance.Instance.Log("Cells are not adjacent"); return false; }
			ConsoleInstance.Instance.Log("Cells are adjacent!");
			return GetEdge(from, to).IsPassable;
		}

		public static bool AreAdjacent(Vector2I a, Vector2I b)
			=> Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y) == 1;
	}
	public partial class TileContent
	{
		public Node3D tileModel;
		public List<iTileItem> _TileItems { get; set; }
		public bool _revealed { get; set; }
		public TileContent(Node3D model, List<iTileItem> tileItems)
		{
			tileModel = model;
			_TileItems = tileItems;
			_revealed = false;
			ConsoleInstance.Instance.Log("TileContent initialized with model: " + model + ", items count: " + tileItems.Count + ", revealed: " + _revealed);
		}
	}
	public struct WallContent
	{
		public Node3D wallModel;
		public WallType WallType { get; }
		public bool barricadable => WallType is WallType.Door or WallType.Window or WallType.Breach;
		private bool barricaded { get; set; }
		public bool IsPassable => !barricaded && WallType switch
		{
			WallType.Solid => false,
			WallType.Fence => false,
			WallType.Door => true,
			WallType.Window => true,
			WallType.Breach => true,
			WallType.Escape => true,
			WallType.None => true,
			_ => false
		};
		public WallContent(Node3D model, WallType wallType)
		{
			wallModel = model;
			barricaded = false;
			WallType = wallType;
			ConsoleInstance.Instance.Log("WallContent initialized with type: " + wallType);
		}

		public void Barricade()
		{
			if (barricadable)
			{
				barricaded = true;
				ConsoleInstance.Instance.Log("Wall barricaded");
			}
			else
			{
				ConsoleInstance.Instance.LogError("Attempted to barricade a non-barricadable wall");
			}
		}
	}
	public enum WallType
	{
		Solid,
		Door,
		Window,
		Breach,
		Fence,
		Escape,
		None
	}
}
