using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZAI.ConsoleModule;
using ZAI.TileItem;
using ZAI.World;

namespace ZAI
{
	internal partial class Core : Node
	{
		public WorldLoader LoaderInstance;
		public WorldFactory worldFactoryInstance;
		public Entities entityInstance;
		public ItemLoader itemLoadInstance;
        public override void _Ready()
		{
            worldFactoryInstance = new WorldFactory();
            WorldBase newWorld = worldFactoryInstance.CreateWorld_Debug1(10, 10);
            
			LoaderInstance = new WorldLoader();
			this.AddChild(LoaderInstance);
			LoaderInstance.LoadWorld(newWorld);

			entityInstance = new Entities();
			this.AddChild(entityInstance);
			entityInstance.LoadEntities();

			itemLoadInstance = new ItemLoader();
			this.AddChild(itemLoadInstance);
			itemLoadInstance.summonItem(entityInstance.DebugUnit1, newWorld, 3, 3);
        }
	}
}
