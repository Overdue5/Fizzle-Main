using System;
using System.Collections.Generic;
using Server.Logging;
using Server.Multis;
using Xanthos.ShrinkSystem;

namespace Server.Items
{
	public class MiniRewardCan : Item
	{	
        private Item m_TrashedItem;
	    private int trashedReward;

	    public Item trashedItem => m_TrashedItem;

        [Constructable]
		public MiniRewardCan() : base( 0xE7A )
		{
			Name = "reward trash can";
		    LootType = LootType.Blessed;
			Movable = true;
			Hue = 2997;	
		}
		public override bool OnDragDrop( Mobile from, Item dropped )
		{
			if (dropped.LootType == LootType.Blessed || dropped.LootType == LootType.Newbied || dropped is Gold || dropped is TrTokens /*|| dropped is BoardingVoucher || dropped is ChaosCoin || dropped is OrderCoin || dropped is GauntletToken || dropped is StarWarToken*/ || dropped is BankCheck /*|| dropped is ImagineNickel*/ || dropped is ShrinkItem || dropped is Key || dropped is Container && TotalItems >= 1)
			{
				from.SendMessage( 38,"You can not trash that for a reward!");
				return false;
			}

            int prize = GetSellPriceFor( dropped );
            int totalPrize = prize;

            while (prize > 65000)
            {
                from.AddToBackpack(new TrTokens(65000));
                prize -= 65000;
            }

			from.AddToBackpack( new TrTokens( prize ) );
			from.SendMessage( 53, "You got {0} silver coins for your trash!", totalPrize);
			dropped.Internalize();
            if (m_TrashedItem != null)
                m_TrashedItem.Delete();
            m_TrashedItem = dropped;
            trashedReward = totalPrize;
			return true;
		}

		public int GetSellPriceFor( Item item )
		{
			int price = 1;

            if (item.Amount >= 2)
            {
                price = price * item.Amount;
            }
            if (item is BaseWeapon) //add a way to increase value for custom weps
            {
                BaseWeapon weapon = (BaseWeapon)item;

                //price += 49 * (int)weapon.DurabilityLevel;     // lower number = less reward coins
                price += 65 * (int)weapon.DamageLevel;         // gives roughly 98% of what a vendor would give
                price += 35 * (int)weapon.AccuracyLevel;

                if (weapon.Quality == WeaponQuality.Low)
                    price = (int)(price * 0.60);
                else if (weapon.Quality == WeaponQuality.Exceptional)
                    price = (int)(price * 1.15);
                else if (weapon.Hue != 0)
                    price = (int) (price*1.20);

                if (price < 2)
                    price = 2;
            }
            if (item is BaseArmor) //add a way to add for resource type, ie: sapphire
            {
                BaseArmor armor = (BaseArmor)item;

                price += 30 * (int)armor.Durability;           // lower number = less reward coins
                price += 52 * (int)armor.ProtectionLevel;      // lower number = less reward coins

                if (armor.Quality == ArmorQuality.Low)
                    price = (int)(price * 0.60);
                else if (armor.Quality == ArmorQuality.Exceptional)
                    price = (int)(price * 1.15);
                // Removed custom resource bonuses as resources were removed

                if (price < 2)
                    price = 2;
            }
			return price;
		}

		public MiniRewardCan( Serial serial ) : base( serial )
		{
		}

        public override void OnDoubleClick(Mobile from)
        {
            if (from.Backpack == null)
                return;

            if (m_TrashedItem != null && !m_TrashedItem.Deleted)
            {
                List<TrTokens> silverPiles = new List<TrTokens>();
                int totalSilver = 0;
                
                for (int i = 0; i < from.Backpack.Items.Count; i++ )
                {
                    if (from.Backpack.Items[i] is TrTokens)
                    {
                        silverPiles.Add(from.Backpack.Items[i] as TrTokens);
                        totalSilver += from.Backpack.Items[i].Amount;
                    }
                }

                if (totalSilver >= trashedReward)
                {
                    int leftToPay = trashedReward;

                    while (leftToPay > 0)
                    {
                        for (int i = 0; i < silverPiles.Count; i++)
                        {
                            TrTokens silver = silverPiles[i];

                            if (leftToPay > silver.Amount)
                            {
                                leftToPay -= silver.Amount;
                                silver.Delete();
                            }
                            else
                            {
                                try
                                {
                                    silver.Consume(leftToPay);
                                    leftToPay = 0;
                                    if (from.AddToBackpack(m_TrashedItem))
                                        from.SendAsciiMessage("You put the trashed item in your backpack");

                                    from.SendAsciiMessage("You get your trashed item back for {0} silver", trashedReward);
                                    m_TrashedItem = null;
                                }
                                catch (Exception e)
                                {
                                    ConsoleLog.Write.Warning(String.Format("Trashcan error:" + e));
                                }
                            }
                        }
                    }
                }
                else
                {
                    from.SendAsciiMessage("You need more silver to get your item back");
                    return;
                }
            }
            else
                from.SendAsciiMessage("Cannot find a trashed item");
        }

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}
