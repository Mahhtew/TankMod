using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TankClass.Content.Tiles;
using TankClass.Content.Items.Placeable;

namespace TankClass.Content.Items
{ 

	public class CompressedStoneKanabō : ModItem
	{

		public override void SetDefaults()
		{
			Item.damage = 14;
			Item.DamageType = DamageClass.Melee;
			Item.width = 70;
			Item.height = 70;
			Item.useTime = 45;
			Item.useAnimation = 45;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 12;
			Item.value = Item.buyPrice(silver: 1);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ModContent.ItemType<CompressedStoneBlock>(), 10);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
