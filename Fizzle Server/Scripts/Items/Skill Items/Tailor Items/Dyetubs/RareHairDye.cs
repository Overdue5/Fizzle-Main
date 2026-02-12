namespace Server.Items
{
    public class RareHairDye : Item
    {
        [Constructable]
        public RareHairDye()
            : base(0x183B)
        {
            Weight = 1.0;
            Name = "Rare Hair Dye";
            Hue = Utility.RandomMinMax(1150, 1200); // Random rare hue

        }

        public RareHairDye(Serial serial)
            : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                return;
            }

            from.HairHue = Hue;
            from.SendMessage("You dye your hair with the rare dye.");
            from.PlaySound(0x23E);
            Delete();
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
