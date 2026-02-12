using System;
using Server;
using Server.Items;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWarsBag : Bag
    {
        [Constructable]
        public CaveWarsBag() : base()
        {
            Name = "CaveWars Equipment Storage";
            Hue = 1153; // Purple hue to match moongate
            LootType = LootType.Blessed; // Prevent accidental deletion
        }

        public CaveWarsBag(Serial serial) : base(serial)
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
