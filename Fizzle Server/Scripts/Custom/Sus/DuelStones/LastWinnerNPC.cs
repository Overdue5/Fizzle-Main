using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class LastWinnerNPC : PlayerMobile
    {
        private static LastWinnerNPC m_Instance;

        public static LastWinnerNPC Instance => m_Instance;

        [Constructable]
        public LastWinnerNPC() : base()
        {
            m_Instance = this;

            Name = "Last Winner: None";
            NameHue = 0x35; // Bright yellow
            Body = 0x190; // Default male body
            Hue = 0x47E; // Bright white
            CantWalk = true;
        }

        public override bool CanBeDamaged() => false;

        public void SetWinnerAppearance(Mobile winner)
        {
            if (winner == null)
                return;

            // Copy basic appearance
            Name = $"Last Winner: {winner.Name}!";
            Body = winner.Body;
            Female = winner.Female;
            Hue = winner.Hue;

            // Copy hair and beard
            if (winner is PlayerMobile pm)
            {
                HairItemID = pm.HairItemID;
                HairHue = pm.HairHue;
                FacialHairItemID = pm.FacialHairItemID;
                FacialHairHue = pm.FacialHairHue;
            }

            // Copy equipment
            ClearEquipment();

            // Copy all equipped items
            for (int layer = 0; layer < 25; ++layer)
            {
                Item item = winner.FindItemOnLayer((Layer)layer);
                if (item != null && item != winner.Backpack)
                {
                    // Create a copy of the item
                    Item copy = Activator.CreateInstance(item.GetType()) as Item;
                    if (copy != null)
                    {
                        copy.Hue = item.Hue;
                        copy.Name = item.Name;
                        // Note: This is a basic copy, more complex items might need deeper copying
                        EquipItem(copy);
                    }
                }
            }

            // Update appearance
            InvalidateProperties();

            // Effects and animation
            Animate(17, 5, 1, true, false, 0); // Different victory animation
            Effects.SendLocationEffect(Location, Map, 0x376A, 16, 10); // Sparkle effect
            PlaySound(0x1F7); // Cheer sound

            // Say congrats message
            PublicOverheadMessage(MessageType.Regular, 0x35, false, $"Congrats {winner.Name} has won the duel!");
        }

        private void ClearEquipment()
        {
            Item[] items = new Item[Items.Count];
            Items.CopyTo(items);

            for (int i = 0; i < items.Length; ++i)
            {
                Item item = items[i];
                if (item != null && item != Backpack)
                    item.Delete();
            }
        }

        public LastWinnerNPC(Serial serial) : base(serial)
        {
            m_Instance = this;
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();

            m_Instance = this;
        }
    }
}
