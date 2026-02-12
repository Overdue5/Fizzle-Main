using System;
using Server.Engines.Craft;

namespace Server.Items
{
    public class WisteriaOre : BaseOre
    {
        [Constructable]
        public WisteriaOre() : this(1)
        {
        }

        [Constructable]
        public WisteriaOre(int amount) : base(CraftResource.Wisteria, amount)
        {
        }

        public WisteriaOre(Serial serial) : base(serial)
        {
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
        }

        public override BaseIngot GetIngot()
        {
            return new WisteriaIngot();
        }
    }

    [Flipable(7151, 7152, 7153, 7154, 7155, 7156)]
    public class WisteriaIngot : BaseIngot
    {
        [Constructable]
        public WisteriaIngot() : this(1)
        {
        }

        [Constructable]
        public WisteriaIngot(int amount) : base(CraftResource.Wisteria, amount)
        {
            Name = "wisteria ingot";
        }

        public WisteriaIngot(Serial serial) : base(serial)
        {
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
        }
    }
}