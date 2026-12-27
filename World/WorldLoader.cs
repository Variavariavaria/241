using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using ZAI.ConsoleModule;
using ZAI.TileItem;

namespace ZAI.World
{
    internal partial class WorldLoader : Node3D //make sure this script is applied to a Node3D in the scene tree, or change the base class accordingly
    {
        private float tileSize = 1.375f; // Adjust this value based on your tile size in the 3D world
        public void LoadWorld(WorldBase world)
        {
            ConsoleInstance.Instance.Log("Loading world...");
            // Clear existing children
            foreach (Node child in GetChildren())
            {
                child.QueueFree();
            }
            // Iterate through the tiles and instantiate their models
            for (int x = 0; x < world.width; x++)
            {
                for (int y = 0; y < world.height; y++)
                {
                    ConsoleInstance.Instance.Log("Trying to load tile at: " + x + ", " + y);
                    TileContent tileContent = world.GetCell(x, y);

                    if (tileContent != null && tileContent.tileModel != null)
                    {
                        Node3D modelInstance = tileContent.tileModel.Duplicate() as Node3D;
                        if (modelInstance != null)
                        {
                            modelInstance.Position = new Vector3(x*tileSize, 0, y*tileSize); // Adjust position based on your grid layout
                            AddChild(modelInstance);
                            ConsoleInstance.Instance.Log("Loaded tile at: " + x + ", " + y);
                        }
                        else
                        {
                            ConsoleInstance.Instance.LogError("Failed to duplicate tile model at: " + x + ", " + y);
                        }
                    }

                    else
                    {
                        ConsoleInstance.Instance.LogError("No tile content or model found at: " + x + ", " + y);
                    }
                }
            }

            for (int x = 0; x < world.width+1; x++)
            {
                for (int y = 0; y < world.height; y++)
                {
                    WallContent edge = world.GetEdgeAlternative(true, x, y);
                    Node3D modelInstance = edge.wallModel.Duplicate() as Node3D;
                    modelInstance.Position = new Vector3((x - 0.5f) * tileSize, 0, (y) * tileSize);
                    modelInstance.RotationDegrees = new Vector3(0, 90, 0);
                    AddChild(modelInstance);
                }
            }

            for (int x = 0; x < world.width; x++)
            {
                for (int y = 0; y < world.height+1; y++)
                {
                    WallContent edge = world.GetEdgeAlternative(false, x, y);
                    Node3D modelInstance = edge.wallModel.Duplicate() as Node3D;
                    modelInstance.Position = new Vector3((x) * tileSize, 0, (y - 0.5f) * tileSize);
                    modelInstance.RotationDegrees = new Vector3(0, 0, 0);
                    AddChild(modelInstance);
                }
            }
            ConsoleInstance.Instance.Log("World finished loading.");
        }
    }
}
