using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "a baby ant corpse" )]
	public class NewbieAnt : BaseCreature
	{
		[Constructable]
		public NewbieAnt() : base( AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = "Baby Ant";
			Body = 738; // Ant body
			BaseSoundID = 0x21D;

			SetStr( 15, 25 );
			SetDex( 20, 30 );
			SetInt( 5, 10 );

			SetHits( 10, 18 );
			SetMana( 0 );

			SetDamage( 2, 6 );

			SetDamageType( ResistanceType.Physical, 100 );

			SetResistance( ResistanceType.Physical, 10, 20 );
			SetResistance( ResistanceType.Fire, 0, 5 );
			SetResistance( ResistanceType.Poison, 10, 20 );

			SetSkill( SkillName.MagicResist, 5.0 );
			SetSkill( SkillName.Tactics, 6.0 );
			SetSkill( SkillName.Wrestling, 6.0 );

			Fame = 65;

			VirtualArmor = 8;

			// Ants are not tamable by default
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
		public override int Hides => 3;
		public override FoodType FavoriteFood => FoodType.FruitsAndVegies | FoodType.GrainsAndHay;

		public NewbieAnt( Serial serial ) : base( serial )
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
