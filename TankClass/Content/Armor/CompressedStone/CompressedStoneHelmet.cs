using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using TankClass.Content.Tiles;
using TankClass.Content.Items.Placeable;

namespace TankClass.Content.Armor.CompressedStone
{ 
	[AutoloadEquip(EquipType.Head)]

    public class CompressedStoneHelmet : ModItem {

        public override void SetDefaults()
		{
			Item.width = 70;
			Item.height = 70;
			Item.value = Item.buyPrice(silver: 20);
			Item.rare = ItemRarityID.Blue;
            Item.defense += 5;
		}

		public override void UpdateEquip(Player player)
        {
			player.endurance += 0.02f;
			player.jumpSpeedBoost -= 0.05f;
        }

		  public override bool IsArmorSet(Item head, Item body, Item legs)
        {
			return body.type == ModContent.ItemType<CompressedStoneChestplate>() && legs.type == ModContent.ItemType<CompressedStoneGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
			player.setBonus = "Take 10% less damage";
			player.endurance += 0.1f;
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
