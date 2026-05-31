using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishyStarterBag.Content.Items;

public class FishingBag : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanRightClick()
	{
		return true;
	}

	public override void RightClick(Player player)
	{
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2332, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 3197, 500);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2341, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2342, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2320, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 3196, 100);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2314, 60);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 50, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 3225, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 3200, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2423, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 2420, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 1241, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 8, 200);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 9, 200);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 5043, 1);
		player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), 3201, 1);
		ModItem modItem = default(ModItem);
		if (ModContent.TryFind<ModItem>("MagicStorage/StorageUnit", out modItem))
		{
			_ = modItem.Type;
			player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), modItem.Type, 6);
		}
		ModItem modItem2 = default(ModItem);
		if (ModContent.TryFind<ModItem>("MagicStorage/StorageHeart", out modItem2))
		{
			_ = modItem2.Type;
			player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), modItem2.Type, 1);
		}
		ModItem modItem3 = default(ModItem);
		if (ModContent.TryFind<ModItem>("MagicStorage/CraftingAccess", out modItem3))
		{
			_ = modItem3.Type;
			player.QuickSpawnItem(((Entity)player).GetSource_DropAsItem((string)null), modItem3.Type, 1);
		}
	}
}