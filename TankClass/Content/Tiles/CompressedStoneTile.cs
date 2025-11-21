using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace TankClass.Content.Tiles
{ 

	public class CompressedStoneTile : ModTile
	{

		public override void SetStaticDefaults()
		{
            Main.tileFrameImportant[Type] = true;
			Main.tileSolidTop[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(150, 150, 150), CreateMapEntryName());
		}
	}
}
