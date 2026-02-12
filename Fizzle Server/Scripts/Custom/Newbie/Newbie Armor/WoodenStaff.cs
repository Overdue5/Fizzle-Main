namespace Server.Items
{
	[Flipable( 0xE89, 0xE8a )]
	public class WoodenStaff : BaseStaff
	{
		public override int AosStrengthReq => 10;
        public override int AosMinDamage => 4;
        public override int AosMaxDamage => 7;
        public override int AosSpeed => 48;

        public override int OldStrengthReq => 5;
        public override int OldMinDamage => 3;
        public override int OldMaxDamage => 8;
        public override int OldSpeed => 355;

        public override int InitMinHits => 20;
        public override int InitMaxHits => 30;

        [Constructable]
		public WoodenStaff() : base( 0xE89 )
		{
			Weight = 3.0;
			Name = "wooden staff";
			Hue = 1053;
		}

		public WoodenStaff( Serial serial ) : base( serial )
		{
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