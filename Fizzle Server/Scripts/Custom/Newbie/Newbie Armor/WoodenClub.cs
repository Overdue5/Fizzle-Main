namespace Server.Items
{
	[Flipable( 0x13b4, 0x13b3 )]
	public class WoodenClub : BaseBashing
	{
		public override int AosStrengthReq => 10;
        public override int AosMinDamage => 5;
        public override int AosMaxDamage => 8;
        public override int AosSpeed => 44;

        public override int OldStrengthReq => 5;
        public override int OldMinDamage => 4;
        public override int OldMaxDamage => 10;
        public override int OldSpeed => 302;

        public override int InitMinHits => 20;
        public override int InitMaxHits => 30;

        [Constructable]
		public WoodenClub() : base( 0x13B4 )
		{
			Weight = 2.0;
			Name = "wooden club";
			Hue = 1053;
		}

		public WoodenClub( Serial serial ) : base( serial )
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