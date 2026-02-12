namespace Server.Items
{
	[Flipable( 0xF5E, 0xF5F )]
	public class WoodenSword : BaseSword
	{
		public override int AosStrengthReq => 10;
        public override int AosMinDamage => 5;
        public override int AosMaxDamage => 10;
        public override int AosSpeed => 33;

        public override int OldStrengthReq => 5;
        public override int OldMinDamage => 3;
        public override int OldMaxDamage => 12;
        public override int OldSpeed => 334;

        public override int InitMinHits => 20;
        public override int InitMaxHits => 30;

        [Constructable]
		public WoodenSword() : base( 0xF5E )
		{
			Weight = 4.0;
			Name = "wooden sword";
			Hue = 1053;
		}

		public WoodenSword( Serial serial ) : base( serial )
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