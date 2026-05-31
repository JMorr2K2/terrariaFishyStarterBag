using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Items;
using Terraria.ModLoader;

namespace FishyStarterBag.Content.Items;

public class PlayerSpawn : ModPlayer
{
	public override IEnumerable<Item> AddStartingItems(bool classicCoreDeath)
	{
		Item starterItem = new Item();
		starterItem.SetDefaults(ModContent.ItemType<FishingBag>(), false, (ItemVariant)null);
		yield return starterItem;
	}
}