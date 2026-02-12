using System;
using Server.Items;

namespace Server.Mobiles
{
	[CorpseName( "a dragon corpse" )]
	public class Dragon : BaseCreature
	{
		private DateTime m_NextFireball;

		[Constructable]
        public Dragon()
            : base(AIType.AI_SphereMelee, FightMode.Closest, 10, 1, 0.2, 0.4)
		{
			Name = "Dragon";
			Body = Utility.RandomList( 12, 59 );
			BaseSoundID = 362;

			SetStr( 650, 700 );
			SetDex( 86, 105 );
			SetInt( 436, 475 );

			SetHits( 548, 575 );

			SetDamage( 16, 22 );

			SetDamageType( ResistanceType.Physical, 90 );

			SetResistance( ResistanceType.Physical, 55, 65 );
			SetResistance( ResistanceType.Fire, 60, 70 );
			SetResistance( ResistanceType.Cold, 30, 40 );
			SetResistance( ResistanceType.Poison, 25, 35 );
			SetResistance( ResistanceType.Energy, 35, 45 );

			SetSkill( SkillName.EvalInt, 30.1, 40.0 );
			SetSkill( SkillName.Magery, 30.1, 40.0 );
			SetSkill( SkillName.MagicResist, 99.1, 100.0 );
			SetSkill( SkillName.Tactics, 97.6, 100.0 );
			SetSkill( SkillName.Wrestling, 90.1, 92.5 );

            //AddItem(new DragonsBlood(Utility.RandomMinMax(4, 9)));

			Fame = 15000;
			Karma = -11000;

			VirtualArmor = 55;

			Tamable = true;
			ControlSlots = 3;
			MinTameSkill = 93.9;

			m_NextFireball = DateTime.UtcNow;
		}

		public override void GenerateLoot()
		{
			AddLoot( LootPack.FilthyRich );
			AddLoot( LootPack.Gems, 8 );
            AddLoot(LootPack.MedScrolls, 1);
            AddLoot(LootPack.HighScrolls, 1);
            PackGold(1000);
                
		}

	    public override bool ReacquireOnMovement => !Controlled;

        public override bool HasBreath => true; // fire breath enabled
//		public override bool AutoDispel{ get{ return !Controlled; } }
		public override int TreasureMapLevel => 4;
        public override int Meat => 19;
        public override int Hides => 20;

        public override HideType HideType
        {
            get
            {
                double roll = Utility.RandomDouble();

                if (roll <= 0.05)
                    return HideType.Barbed;
                if (roll <= 0.2)
                    return HideType.Horned;
                if (roll <= 0.5)
                    return HideType.Spined;

                return HideType.Regular;
            }
        }
		public override int Scales => 7;
        public override ScaleType ScaleType => ( Body == 12 ? ScaleType.Yellow : ScaleType.Red );
        public override FoodType FavoriteFood => FoodType.Meat;
        public override bool CanAngerOnTame => true;

        public override void OnThink()
        {
            base.OnThink();

            if (Combatant != null && DateTime.UtcNow >= m_NextFireball)
            {
                Mobile target = Combatant;

                if (target != null && target.Alive && CanBeHarmful(target) && InLOS(target) && InRange(target, 12))
                {
                    ShootFireball(target);
                    m_NextFireball = DateTime.UtcNow + TimeSpan.FromSeconds(12.0 + Utility.Random(6)); // 12-18 seconds between fireballs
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

        public Dragon( Serial serial ) : base( serial )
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
