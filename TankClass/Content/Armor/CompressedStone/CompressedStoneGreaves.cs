using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TankClass.Content.Tiles;
using TankClass.Content.Items.Placeable;

namespace TankClass.Content.Armor.CompressedStone
{ 
	[AutoloadEquip(EquipType.Legs)]

    public class CompressedStoneGreaves : ModItem {

        public override void SetDefaults()
		{
			Item.width = 70;
			Item.height = 70;
			Item.value = Item.buyPrice(silver: 20);
			Item.rare = ItemRarityID.Blue;
            Item.defense += 4;
			
		}

		public override void UpdateEquip(Player player)
        {
			player.maxRunSpeed -= 0.1f;
			player.endurance += 0.02f;
			player.jumpSpeedBoost -= 0.1f;

			player.accRunSpeed = 0f;
			player.armorEffectDrawShadow = false;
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
