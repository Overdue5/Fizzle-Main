namespace Server.Items
{
	public class OreBag : Bag
	{
		[Constructable]
		public OreBag() : this( 10 )
		{
		}

		[Constructable]
		public OreBag( int amount )
		{
			DropItem( new IronOre( amount ) );
			DropItem( new DullCopperOre( amount ) );
			DropItem( new CopperOre( amount ) );
			//DropItem( new BronzeOre( amount ) );
			DropItem( new GoldOre( amount ) );
			DropItem( new AgapiteOre( amount ) );
			DropItem( new SilverOre( amount ) );
			DropItem( new BloodRockOre( amount ) );
			DropItem( new BlackRockOre( amount ) );
			DropItem( new JadeOre( amount ) );
			DropItem( new RubyOre( amount ) );
		}

		public OreBag( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 0 ); // version 
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}

	public class IngotBag : Bag
	{
		[Constructable]
		public IngotBag() : this( 10 )
		{
		}

		[Constructable]
		public IngotBag( int amount )
		{
			DropItem( new IronIngot( amount ) );
			DropItem( new DullCopperIngot( amount ) );
			DropItem( new CopperIngot( amount ) );
			//DropItem( new BronzeIngot( amount ) );
			DropItem( new GoldIngot( amount ) );
			DropItem( new AgapiteIngot( amount ) );
		}

		public IngotBag( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 0 ); // version 
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}

	public class GraniteBag : Bag
	{
		[Constructable]
		public GraniteBag() : this( 10 )
		{
		}

		[Constructable]
		public GraniteBag( int amount )
		{
			DropItem( new DullCopperGranite( amount ) );
			DropItem( new CopperGranite( amount ) );
			DropItem( new BronzeGranite( amount ) );
			DropItem( new GoldGranite( amount ) );
			DropItem( new AgapiteGranite( amount ) );
		}

		public GraniteBag( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 0 ); // version 
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
		}
	}
}
