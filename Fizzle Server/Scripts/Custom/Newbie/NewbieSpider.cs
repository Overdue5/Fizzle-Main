using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "a baby spider corpse" )]
	public class NewbieSpider : BaseCreature
	{
		[Constructable]
		public NewbieSpider() : base( AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = "Baby Spider";
			Body = 28;
			BaseSoundID = 0x185;

			SetStr( 12, 20 );
			SetDex( 30, 45 );
			SetInt( 5, 12 );

			SetHits( 6, 12 );
			SetMana( 0 );

			SetDamage( 2, 5 );

			SetDamageType( ResistanceType.Physical, 100 );
			SetDamageType( ResistanceType.Poison, 50 );

			SetResistance( ResistanceType.Physical, 5, 15 );
			SetResistance( ResistanceType.Poison, 20, 35 );

			SetSkill( SkillName.MagicResist, 5.0 );
			SetSkill( SkillName.Tactics, 6.0 );
			SetSkill( SkillName.Wrestling, 6.0 );

			Fame = 60;

			VirtualArmor = 6;

			// Spiders are not tamable by default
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
		public override int Hides => 2;
		public override FoodType FavoriteFood => FoodType.Meat;

		public NewbieSpider( Serial serial ) : base( serial )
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
