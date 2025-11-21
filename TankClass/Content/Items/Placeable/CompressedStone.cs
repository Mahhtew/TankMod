using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TankClass.Content.Tiles;

namespace TankClass.Content.Items.Placeable
{ 

	public class CompressedStoneBlock : ModItem
	{

		public override void SetDefaults()
		{
			Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<CompressedStoneTile>();
		}

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.StoneBlock, 16);
			recipe.AddTile(ModContent.TileType<CompressorTile>());
			recipe.Register();
		}
	}
}
