namespace Server.Items
{
	public class ReagentStone : Item
	{
        private int m_Price = 4600;

        [CommandProperty(AccessLevel.Seer)]
        public int Price
        {
            get => m_Price;
            set => m_Price = value;
        }

        public int GetPrice(int amount)
        {
            // Define prices: 25 bag = 1000, 50 = 2000, 100 = 4000
            if (amount == 25) return 1000;
            if (amount == 50) return 2000;
            if (amount == 100) return 4000;
            return 0;
        }

		[Constructable]
		public ReagentStone() : base( 0xED5 )
		{
			Name = "Regant Device";
			Movable = false;
			Hue = 18;
		}

		public ReagentStone( Serial serial ) : base( serial )
		{
		}

		public override void OnDoubleClick( Mobile from )
		{
            from.SendMenu(new Server.Gumps.ReagentStoneGump(from, this));
		}

        public override void OnSingleClick(Mobile from)
        {
            LabelTo(from, Name);
        }

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 1 ); // version 

            writer.Write(m_Price);
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();

            if (version == 1)
                m_Price = reader.ReadInt();
		}
	}
}
