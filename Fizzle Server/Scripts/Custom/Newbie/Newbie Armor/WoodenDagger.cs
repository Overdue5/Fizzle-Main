namespace Server.Items
{
	public class WoodenDagger : Dagger
	{
		[Constructable]
		public WoodenDagger() : base()
		{
			Name = "wooden dagger";
			Hue = 1053;
		}

		public WoodenDagger( Serial serial ) : base( serial )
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