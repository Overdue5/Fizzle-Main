using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "a baby slime corpse" )]
	public class NewbieSlime : BaseCreature
	{
		[Constructable]
		public NewbieSlime() : base( AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = "Baby Slime";
			Body = 51;
			BaseSoundID = 456;

			SetStr( 10, 18 );
			SetDex( 15, 25 );
			SetInt( 5, 10 );

			SetHits( 8, 15 );
			SetMana( 0 );

			SetDamage( 2, 5 );

			SetDamageType( ResistanceType.Physical, 100 );

			SetResistance( ResistanceType.Physical, 10, 20 );
			SetResistance( ResistanceType.Poison, 20, 30 );

			SetSkill( SkillName.MagicResist, 5.0 );
			SetSkill( SkillName.Tactics, 5.0 );
			SetSkill( SkillName.Wrestling, 5.0 );

			Fame = 75;

			VirtualArmor = 6;

			// Slimes are not tamable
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
		public override FoodType FavoriteFood => FoodType.Fish | FoodType.Meat;

		public NewbieSlime( Serial serial ) : base( serial )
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
