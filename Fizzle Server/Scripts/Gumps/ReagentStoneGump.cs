using System;
using Server.Gumps;
using Server.Network;
using Server.Items;
using Server.Mobiles;
using Server.Menus.ItemLists;

namespace Server.Gumps
{
    public class ReagentStoneGump : ItemListMenu
    {
        private readonly Mobile m_From;
        private readonly ReagentStone m_Stone;

        public ReagentStoneGump(Mobile from, ReagentStone stone)
            : base("Select a reagent bag to purchase:", GetReagentOptions(from, stone))
        {
            m_From = from;
            m_Stone = stone;
        }

        private static ItemListEntry[] GetReagentOptions(Mobile from, ReagentStone stone)
        {
            return new ItemListEntry[]
            {
                new ItemListEntry($"25 Bag - {stone.GetPrice(25)} gold", 3702), // bag graphic
                new ItemListEntry($"50 Bag - {stone.GetPrice(50)} gold", 3702),
                new ItemListEntry($"100 Bag - {stone.GetPrice(100)} gold", 3702)
            };
        }

        public override void OnResponse(NetState state, int index)
        {
            if (index < 0 || index > 2)
                return;

            int amount = index == 0 ? 25 : index == 1 ? 50 : 100;
            int price = m_Stone.GetPrice(amount);

            if (Mobiles.BaseVendor.ConsumeBackpackAndBankGold(m_From, price))
            {
                Bag regBag = new Bag();
                regBag.Hue = 0;

                regBag.DropItem(new EyesOfNewt(amount));
                regBag.DropItem(new BlackPearl(amount));
                regBag.DropItem(new Bloodmoss(amount));
                regBag.DropItem(new Nightshade(amount));
                regBag.DropItem(new SulfurousAsh(amount));
                regBag.DropItem(new Garlic(amount));
                regBag.DropItem(new Ginseng(amount));
                regBag.DropItem(new SpidersSilk(amount));
                regBag.DropItem(new MandrakeRoot(amount));

                m_From.Backpack.DropItem(regBag);
                m_From.SendAsciiMessage($"You've bought a {amount} reagent bag.");
                m_From.PlaySound(247);
            }
            else
            {
                m_From.SendAsciiMessage("You do not have enough money!");
            }
        }
    }
}
