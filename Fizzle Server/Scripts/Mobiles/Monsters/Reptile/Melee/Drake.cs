using System;
using Server.Items;
namespace Server.Mobiles
{
	[CorpseName( "a drake corpse" )]
	public class Drake : BaseCreature
	{
		private DateTime m_NextFireball;

		[Constructable]
		public Drake () : base( AIType.AI_SphereMelee, FightMode.Closest, 10, 1, 0.2, 0.4 )
		{
			Name = "Drake";
			Body = Utility.RandomList( 60, 61 );
			BaseSoundID = 362;

			SetStr( 401, 430 );
			SetDex( 133, 152 );
			SetInt( 101, 140 );

			SetHits( 281, 298 );

			SetDamage( 12, 17 );

			SetDamageType( ResistanceType.Physical, 80 );
			SetDamageType( ResistanceType.Fire, 20 );

			SetResistance( ResistanceType.Physical, 45, 50 );
			SetResistance( ResistanceType.Fire, 50, 60 );
			SetResistance( ResistanceType.Cold, 40, 50 );
			SetResistance( ResistanceType.Poison, 20, 30 );
			SetResistance( ResistanceType.Energy, 30, 40 );

			SetSkill( SkillName.MagicResist, 65.1, 80.0 );
			SetSkill( SkillName.Tactics, 65.1, 90.0 );
			SetSkill( SkillName.Wrestling, 65.1, 80.0 );

			Fame = 5500;

			VirtualArmor = 46;

			Tamable = true;
			ControlSlots = 2;
			MinTameSkill = 84.3;

			PackReg( 3 );

			m_NextFireball = DateTime.UtcNow;
		}

		public override void GenerateLoot()
		{
			AddLoot( LootPack.Rich );
            PackGold(500);
            AddLoot( LootPack.MedScrolls, 2);
            AddLoot(LootPack.HighScrolls, 1);
		}

		public override bool ReacquireOnMovement => true;
        public override bool HasBreath => true; // fire breath enabled
		public override int TreasureMapLevel => 2;
        public override int Meat => 10;
        public override int Hides => 15;

        public override HideType HideType
        {
            get
            {
                double roll = Utility.RandomDouble();

                if (roll <= 0.02)
                    return HideType.Barbed;
                if (roll <= 0.1)
                    return HideType.Horned;
                if (roll <= 0.25)
                    return HideType.Spined;

                return HideType.Regular;
            }
        }
		public override int Scales => 2;
        public override ScaleType ScaleType => ( Body == 60 ? ScaleType.Yellow : ScaleType.Red );
        public override FoodType FavoriteFood => FoodType.Meat | FoodType.Fish;

        public override void OnThink()
        {
            base.OnThink();

            if (Combatant != null && DateTime.UtcNow >= m_NextFireball)
            {
                Mobile target = Combatant;

                if (target != null && target.Alive && CanBeHarmful(target) && InLOS(target) && InRange(target, 12))
                {
                    ShootFireball(target);
                    m_NextFireball = DateTime.UtcNow + TimeSpan.FromSeconds(15.0 + Utility.Random(8)); // 15-23 seconds between fireballs
                }
            }
        }

        private void ShootFireball(Mobile target)
        {
            if (target == null || !target.Alive || !CanBeHarmful(target))
                return;

            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*shoots fire*");

            // Casting animation
            Animate(12, 5, 1, true, false, 0);

            // Small delay before fireball launches
            Timer.DelayCall(TimeSpan.FromMilliseconds(500), () =>
            {
                if (target != null && target.Alive && CanBeHarmful(target))
                {
                    MovingParticles(target, 0x36D4, 7, 0, false, true, 9502, 4019, 0x160);
                    PlaySound(Core.AOS ? 0x15E : 0x15f);

                    int damage = Utility.RandomMinMax(8, 20);
                    AOS.Damage(target, this, damage, 0, 100, 0, 0, 0);
                }
            });
        }

        public Drake( Serial serial ) : base( serial )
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
