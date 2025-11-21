using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TankClass.Content.Tiles;
using TankClass.Content.Items.Placeable;

namespace TankClass.Content.Armor.CompressedStone
{ 
	[AutoloadEquip(EquipType.Body)]

    public class CompressedStoneChestplate : ModItem {

        public override void SetDefaults()
		{
			Item.width = 70;
			Item.height = 70;
			Item.value = Item.buyPrice(silver: 20);
			Item.rare = ItemRarityID.Blue;
            Item.defense += 6;
		}

		public override void UpdateEquip(Player player)
        {
			player.endurance += 0.02f;
			player.jumpSpeedBoost -= 0.05f;
        }

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ModContent.ItemType<CompressedStoneBlock>(), 12);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}

    }
	
}
