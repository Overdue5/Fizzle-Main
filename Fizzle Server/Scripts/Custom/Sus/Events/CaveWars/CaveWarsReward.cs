using System;
using Server;
using Server.Items;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWarsReward : Item
    {
        [Constructable]
        public CaveWarsReward() : base(0x14F0) // Gold coin graphic
        {
            Name = "CaveWars Champion Trophy";
            Hue = 1153; // Purple hue to match event theme
            LootType = LootType.Blessed;
            Weight = 1.0;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this.GetWorldLocation(), 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            from.SendMessage("Congratulations on winning CaveWars!");
            from.SendMessage("You have proven yourself as a true warrior!");
            from.PlaySound(0x5B4); // Victory sound
        }

        public CaveWarsReward(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
