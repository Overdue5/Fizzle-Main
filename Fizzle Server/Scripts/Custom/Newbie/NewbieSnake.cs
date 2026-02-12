using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "a baby snake corpse" )]
	public class NewbieSnake : BaseCreature
	{
		[Constructable]
		public NewbieSnake() : base( AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = "Baby Snake";
			Body = 52;
			BaseSoundID = 0xDB;

			SetStr( 8, 15 );
			SetDex( 25, 40 );
			SetInt( 5, 10 );

			SetHits( 5, 10 );
			SetMana( 0 );

			SetDamage( 1, 4 );

			SetDamageType( ResistanceType.Physical, 100 );
			SetDamageType( ResistanceType.Poison, 50 );

			SetResistance( ResistanceType.Physical, 5, 10 );
			SetResistance( ResistanceType.Poison, 15, 25 );

			SetSkill( SkillName.MagicResist, 5.0 );
			SetSkill( SkillName.Tactics, 5.0 );
			SetSkill( SkillName.Wrestling, 5.0 );

			Fame = 55;

			VirtualArmor = 4;

			// Snakes are not tamable by default
		}

		public override void GenerateLoot()
		{
			AddLoot( LootPack.Poor );
			
			// 15% chance to drop a Scroll of Combat
			if ( Utility.RandomDouble() < 0.15 )
			{
				PackItem( new ScrollofCombat() );
			}
		}

		public override int Meat => 1;
		public override FoodType FavoriteFood => FoodType.Fish | FoodType.Meat | FoodType.Eggs;

		public NewbieSnake( Serial serial ) : base( serial )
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
