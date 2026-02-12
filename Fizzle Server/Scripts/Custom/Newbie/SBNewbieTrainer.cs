using System.Collections.Generic;
using Server.Items;

namespace Server.Mobiles
{
	public class SBNewbieTrainer : SBInfo
	{
		private readonly List<GenericBuyInfo> m_BuyInfo = new InternalBuyInfo();
		private readonly IShopSellInfo m_SellInfo = new InternalSellInfo();

		public override IShopSellInfo SellInfo => m_SellInfo;
		public override List<GenericBuyInfo> BuyInfo => m_BuyInfo;

		public class InternalBuyInfo : List<GenericBuyInfo>
		{
			public InternalBuyInfo()
			{
				// Wooden weapons: prices between 21-51 gold, hue 1053
				Add(new GenericBuyInfo(typeof(WoodenSword), 25, Utility.RandomMinMax(10, 15), 0xF5E, 1053));
				Add(new GenericBuyInfo(typeof(WoodenClub), 21, Utility.RandomMinMax(10, 15), 0x13B4, 1053));
				Add(new GenericBuyInfo(typeof(WoodenStaff), 30, Utility.RandomMinMax(10, 15), 0xE89, 1053));

				// Other weapons
				Add(new GenericBuyInfo(typeof(WoodenCleaver), 15, Utility.RandomMinMax(10, 15), 0xEC3, 1053));
				Add(new GenericBuyInfo(typeof(WoodenDagger), 14, Utility.RandomMinMax(10, 15), 0xF52, 1053));
				Add(new GenericBuyInfo(typeof(WoodenPitchfork), 19, Utility.RandomMinMax(10, 15), 0xE87, 1053));

				// Shields
				Add(new GenericBuyInfo(typeof(WoodenShield), 30, Utility.RandomMinMax(5, 10), 0x1B7A, 1053));
				Add(new GenericBuyInfo(typeof(MetalShield), 50, Utility.RandomMinMax(5, 10), 0x1B7B, 1053));

				// Leather armor: prices between 50-80 gold, hue 1053
				Add(new GenericBuyInfo(typeof(NewbieLeatherChest), 55, Utility.RandomMinMax(5, 10), 0x13CC, 1053));
				Add(new GenericBuyInfo(typeof(NewbieLeatherArms), 60, Utility.RandomMinMax(5, 10), 0x13CD, 1053));
				Add(new GenericBuyInfo(typeof(NewbieLeatherLegs), 65, Utility.RandomMinMax(5, 10), 0x13CB, 1053));
				Add(new GenericBuyInfo(typeof(NewbieLeatherGloves), 50, Utility.RandomMinMax(5, 10), 0x13C6, 1053));
				Add(new GenericBuyInfo(typeof(NewbieLeatherCap), 70, Utility.RandomMinMax(5, 10), 0x1DB9, 1053));

				// Potions and bandages
				Add(new GenericBuyInfo(typeof(LesserHealPotion), 15, Utility.RandomMinMax(10, 20), 0xF0C, 548));
				Add(new GenericBuyInfo(typeof(Bandage), 2, Utility.RandomMinMax(20, 30), 0x0E21, 0));
			}
		}

		public class InternalSellInfo : GenericSellInfo
		{
			public InternalSellInfo()
			{
				// Sell back the items at lower prices
				Add(typeof(WoodenSword), 12);
				Add(typeof(WoodenClub), 10);
				Add(typeof(WoodenStaff), 15);
				Add(typeof(WoodenCleaver), 7);
				Add(typeof(WoodenDagger), 7);
				Add(typeof(WoodenPitchfork), 9);
				Add(typeof(WoodenShield), 15);
				Add(typeof(MetalShield), 25);
				Add(typeof(NewbieLeatherChest), 27);
				Add(typeof(NewbieLeatherArms), 30);
				Add(typeof(NewbieLeatherLegs), 32);
				Add(typeof(NewbieLeatherGloves), 25);
				Add(typeof(NewbieLeatherCap), 35);
			}
		}
	}
}