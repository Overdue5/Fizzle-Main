namespace Server.Items
{
	public class WoodenPitchfork : Pitchfork
	{
		[Constructable]
		public WoodenPitchfork() : base()
		{
			Name = "wooden pitchfork";
			Hue = 1053;
		}

		public WoodenPitchfork( Serial serial ) : base( serial )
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