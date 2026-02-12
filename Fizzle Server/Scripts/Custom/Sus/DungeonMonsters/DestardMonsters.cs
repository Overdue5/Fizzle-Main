using System;
using Server;
using Server.Items;
using Server.Spells;

namespace Server.Mobiles
{
    // ===== WEAK MONSTERS =====

    [CorpseName("a fire imp corpse")]
    public class FireImp : BaseCreature
    {
        [Constructable]
        public FireImp() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Fire Imp";
            Body = 74; // Imp body
            BaseSoundID = 422;
            Hue = 1357; // Red hue

            SetStr(45, 65);
            SetDex(50, 70);
            SetInt(30, 50);

            SetHits(35, 45);
            SetMana(30, 50);

            SetDamage(3, 5);

            SetDamageType(ResistanceType.Physical, 50);
            SetDamageType(ResistanceType.Fire, 50);

            SetResistance(ResistanceType.Physical, 15, 25);
            SetResistance(ResistanceType.Fire, 30, 40);
            SetResistance(ResistanceType.Cold, 5, 10);
            SetResistance(ResistanceType.Poison, 10, 20);
            SetResistance(ResistanceType.Energy, 10, 20);

            SetSkill(SkillName.MagicResist, 20.0, 30.0);
            SetSkill(SkillName.Tactics, 25.0, 35.0);
            SetSkill(SkillName.Wrestling, 25.0, 35.0);
            SetSkill(SkillName.Magery, 15.0, 25.0);

            Fame = 1500;
            Karma = -1500;

            VirtualArmor = 20;

            PackItem(new SulfurousAsh(2));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Poor);
            AddLoot(LootPack.LowScrolls);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*fiery swipe*");
        }

        public FireImp(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a lava sprite corpse")]
    public class LavaSprite : BaseCreature
    {
        [Constructable]
        public LavaSprite() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Lava Sprite";
            Body = 128; // Sprite body
            BaseSoundID = 0x451;
            Hue = 1359; // Bright red hue

            SetStr(25, 35);
            SetDex(60, 80);
            SetInt(40, 60);

            SetHits(20, 30);
            SetMana(40, 60);

            SetDamage(2, 4);

            SetDamageType(ResistanceType.Fire, 100);

            SetResistance(ResistanceType.Physical, 10, 15);
            SetResistance(ResistanceType.Fire, 40, 50);
            SetResistance(ResistanceType.Cold, 0, 5);
            SetResistance(ResistanceType.Poison, 15, 25);
            SetResistance(ResistanceType.Energy, 15, 25);

            SetSkill(SkillName.MagicResist, 25.0, 35.0);
            SetSkill(SkillName.Tactics, 20.0, 30.0);
            SetSkill(SkillName.Wrestling, 20.0, 30.0);
            SetSkill(SkillName.Magery, 30.0, 40.0);

            Fame = 1000;
            Karma = -1000;

            VirtualArmor = 15;
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Poor);
            AddLoot(LootPack.LowScrolls);
        }

        public override bool CanRummageCorpses => true;

        public LavaSprite(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("an ash crawler corpse")]
    public class AshCrawler : BaseCreature
    {
        [Constructable]
        public AshCrawler() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Ash Crawler";
            Body = 173; // Spider-like body
            BaseSoundID = 0x388;
            Hue = 1109; // Dark gray hue

            SetStr(30, 40);
            SetDex(35, 45);
            SetInt(15, 25);

            SetHits(25, 35);

            SetDamage(2, 4);

            SetDamageType(ResistanceType.Physical, 60);
            SetDamageType(ResistanceType.Fire, 40);

            SetResistance(ResistanceType.Physical, 20, 30);
            SetResistance(ResistanceType.Fire, 25, 35);
            SetResistance(ResistanceType.Cold, 10, 15);
            SetResistance(ResistanceType.Poison, 20, 30);
            SetResistance(ResistanceType.Energy, 5, 10);

            SetSkill(SkillName.MagicResist, 15.0, 25.0);
            SetSkill(SkillName.Tactics, 25.0, 35.0);
            SetSkill(SkillName.Wrestling, 25.0, 35.0);

            Fame = 800;
            Karma = -800;

            VirtualArmor = 18;

            PackItem(new SulfurousAsh(1));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Poor);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*ashy bite*");
        }

        public AshCrawler(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a flame bat corpse")]
    public class FlameBat : BaseCreature
    {
        [Constructable]
        public FlameBat() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Flame Bat";
            Body = 317; // Bat body
            BaseSoundID = 0x8E;
            Hue = 1355; // Orange-red hue

            SetStr(20, 30);
            SetDex(50, 70);
            SetInt(10, 20);

            SetHits(15, 25);

            SetDamage(1, 3);

            SetDamageType(ResistanceType.Physical, 40);
            SetDamageType(ResistanceType.Fire, 60);

            SetResistance(ResistanceType.Physical, 5, 10);
            SetResistance(ResistanceType.Fire, 30, 40);
            SetResistance(ResistanceType.Cold, 0, 5);
            SetResistance(ResistanceType.Poison, 10, 20);
            SetResistance(ResistanceType.Energy, 10, 20);

            SetSkill(SkillName.MagicResist, 10.0, 20.0);
            SetSkill(SkillName.Tactics, 20.0, 30.0);
            SetSkill(SkillName.Wrestling, 20.0, 30.0);

            Fame = 500;
            Karma = -500;

            VirtualArmor = 10;
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Poor);
        }

        public FlameBat(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a magma slug corpse")]
    public class MagmaSlug : BaseCreature
    {
        [Constructable]
        public MagmaSlug() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Magma Slug";
            Body = 315; // Slug-like body
            BaseSoundID = 0xDB;
            Hue = 1358; // Red-orange hue

            SetStr(35, 45);
            SetDex(20, 30);
            SetInt(5, 15);

            SetHits(30, 40);

            SetDamage(3, 5);

            SetDamageType(ResistanceType.Physical, 30);
            SetDamageType(ResistanceType.Fire, 70);

            SetResistance(ResistanceType.Physical, 25, 35);
            SetResistance(ResistanceType.Fire, 35, 45);
            SetResistance(ResistanceType.Cold, 5, 10);
            SetResistance(ResistanceType.Poison, 15, 25);
            SetResistance(ResistanceType.Energy, 5, 10);

            SetSkill(SkillName.MagicResist, 10.0, 20.0);
            SetSkill(SkillName.Tactics, 20.0, 30.0);
            SetSkill(SkillName.Wrestling, 25.0, 35.0);

            Fame = 600;
            Karma = -600;

            VirtualArmor = 22;

            PackItem(new SulfurousAsh(1));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Poor);
        }

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*slimy burn*");
        }

        public MagmaSlug(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // ===== MEDIUM MONSTERS =====

    [CorpseName("a flame elemental corpse")]
    public class FlameElemental : BaseCreature
    {
        [Constructable]
        public FlameElemental() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Flame Elemental";
            Body = 15; // Elemental body
            BaseSoundID = 838;
            Hue = 1356; // Bright red hue

            SetStr(80, 100);
            SetDex(60, 80);
            SetInt(60, 80);

            SetHits(60, 80);
            SetMana(60, 80);

            SetDamage(6, 10);

            SetDamageType(ResistanceType.Fire, 100);

            SetResistance(ResistanceType.Physical, 30, 40);
            SetResistance(ResistanceType.Fire, 60, 70);
            SetResistance(ResistanceType.Cold, 10, 20);
            SetResistance(ResistanceType.Poison, 20, 30);
            SetResistance(ResistanceType.Energy, 20, 30);

            SetSkill(SkillName.MagicResist, 40.0, 50.0);
            SetSkill(SkillName.Tactics, 40.0, 50.0);
            SetSkill(SkillName.Wrestling, 40.0, 50.0);
            SetSkill(SkillName.Magery, 40.0, 50.0);

            Fame = 3000;
            Karma = -3000;

            VirtualArmor = 30;

            PackItem(new SulfurousAsh(3));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Average);
            AddLoot(LootPack.MedScrolls);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*flaming punch*");

            // Small chance for fire effect
            if (Utility.RandomDouble() < 0.3)
            {
                defender.FixedParticles(0x3709, 10, 30, 5052, EffectLayer.LeftFoot);
                defender.PlaySound(0x208);
                AOS.Damage(defender, this, Utility.Random(3, 5), 0, 100, 0, 0, 0);
            }
        }

        public FlameElemental(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a magma beast corpse")]
    public class MagmaBeast : BaseCreature
    {
        [Constructable]
        public MagmaBeast() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Magma Beast";
            Body = 277; // Beast body
            BaseSoundID = 0xA8;
            Hue = 1357; // Red hue

            SetStr(90, 110);
            SetDex(40, 60);
            SetInt(20, 40);

            SetHits(70, 90);

            SetDamage(7, 12);

            SetDamageType(ResistanceType.Physical, 40);
            SetDamageType(ResistanceType.Fire, 60);

            SetResistance(ResistanceType.Physical, 35, 45);
            SetResistance(ResistanceType.Fire, 50, 60);
            SetResistance(ResistanceType.Cold, 15, 25);
            SetResistance(ResistanceType.Poison, 25, 35);
            SetResistance(ResistanceType.Energy, 15, 25);

            SetSkill(SkillName.MagicResist, 30.0, 40.0);
            SetSkill(SkillName.Tactics, 45.0, 55.0);
            SetSkill(SkillName.Wrestling, 45.0, 55.0);

            Fame = 2500;
            Karma = -2500;

            VirtualArmor = 32;

            PackItem(new SulfurousAsh(2));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Average);
            AddLoot(LootPack.LowScrolls);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*magma claw*");

            // Chance to leave burning ground effect
            if (Utility.RandomDouble() < 0.2)
            {
                defender.FixedParticles(0x376A, 9, 32, 5005, EffectLayer.Waist);
                defender.PlaySound(0x1DD);
            }
        }

        public MagmaBeast(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a fire golem corpse")]
    public class FireGolem : BaseCreature
    {
        [Constructable]
        public FireGolem() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Fire Golem";
            Body = 752; // Golem body
            BaseSoundID = 268;
            Hue = 1360; // Dark red hue

            SetStr(100, 120);
            SetDex(30, 40);
            SetInt(10, 20);

            SetHits(80, 100);

            SetDamage(8, 14);

            SetDamageType(ResistanceType.Physical, 50);
            SetDamageType(ResistanceType.Fire, 50);

            SetResistance(ResistanceType.Physical, 40, 50);
            SetResistance(ResistanceType.Fire, 55, 65);
            SetResistance(ResistanceType.Cold, 20, 30);
            SetResistance(ResistanceType.Poison, 30, 40);
            SetResistance(ResistanceType.Energy, 20, 30);

            SetSkill(SkillName.MagicResist, 35.0, 45.0);
            SetSkill(SkillName.Tactics, 50.0, 60.0);
            SetSkill(SkillName.Wrestling, 50.0, 60.0);

            Fame = 3500;
            Karma = -3500;

            VirtualArmor = 35;

            PackItem(new SulfurousAsh(4));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Average);
            AddLoot(LootPack.Gems, 2);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*fiery smash*");

            // Explosion effect on hit
            if (Utility.RandomDouble() < 0.25)
            {
                defender.FixedParticles(0x36BD, 20, 10, 5044, EffectLayer.Head);
                defender.PlaySound(0x307);
                AOS.Damage(defender, this, Utility.Random(4, 8), 0, 100, 0, 0, 0);
            }
        }

        public FireGolem(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a volcanic hound corpse")]
    public class VolcanicHound : BaseCreature
    {
        [Constructable]
        public VolcanicHound() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Volcanic Hound";
            Body = 225; // Hound body
            BaseSoundID = 0x85;
            Hue = 1359; // Bright red hue

            SetStr(70, 90);
            SetDex(60, 80);
            SetInt(30, 50);

            SetHits(50, 70);

            SetDamage(5, 9);

            SetDamageType(ResistanceType.Physical, 30);
            SetDamageType(ResistanceType.Fire, 70);

            SetResistance(ResistanceType.Physical, 25, 35);
            SetResistance(ResistanceType.Fire, 45, 55);
            SetResistance(ResistanceType.Cold, 10, 20);
            SetResistance(ResistanceType.Poison, 20, 30);
            SetResistance(ResistanceType.Energy, 15, 25);

            SetSkill(SkillName.MagicResist, 25.0, 35.0);
            SetSkill(SkillName.Tactics, 35.0, 45.0);
            SetSkill(SkillName.Wrestling, 35.0, 45.0);

            Fame = 2000;
            Karma = -2000;

            VirtualArmor = 28;

            PackItem(new SulfurousAsh(2));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Average);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*burning bite*");
        }

        public VolcanicHound(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("an ember sprite corpse")]
    public class EmberSprite : BaseCreature
    {
        [Constructable]
        public EmberSprite() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Ember Sprite";
            Body = 128; // Sprite body
            BaseSoundID = 0x451;
            Hue = 1361; // Orange hue

            SetStr(40, 60);
            SetDex(70, 90);
            SetInt(50, 70);

            SetHits(35, 55);
            SetMana(50, 70);

            SetDamage(4, 8);

            SetDamageType(ResistanceType.Fire, 100);

            SetResistance(ResistanceType.Physical, 15, 25);
            SetResistance(ResistanceType.Fire, 50, 60);
            SetResistance(ResistanceType.Cold, 5, 15);
            SetResistance(ResistanceType.Poison, 25, 35);
            SetResistance(ResistanceType.Energy, 20, 30);

            SetSkill(SkillName.MagicResist, 30.0, 40.0);
            SetSkill(SkillName.Tactics, 25.0, 35.0);
            SetSkill(SkillName.Wrestling, 25.0, 35.0);
            SetSkill(SkillName.Magery, 35.0, 45.0);

            Fame = 1800;
            Karma = -1800;

            VirtualArmor = 25;
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Average);
            AddLoot(LootPack.LowScrolls);
        }

        public override bool CanRummageCorpses => true;

        public EmberSprite(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // ===== STRONG MONSTERS =====

    [CorpseName("an inferno dragon corpse")]
    public class InfernoDragon : BaseCreature
    {
        private DateTime m_NextFireBreath;

        [Constructable]
        public InfernoDragon() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Inferno Dragon";
            Body = Utility.RandomList(12, 59);
            BaseSoundID = 362;
            Hue = 1362; // Deep red hue

            SetStr(150, 200);
            SetDex(50, 70);
            SetInt(80, 120);

            SetHits(120, 160);
            SetMana(80, 120);

            SetDamage(12, 18);

            SetDamageType(ResistanceType.Physical, 50);
            SetDamageType(ResistanceType.Fire, 50);

            SetResistance(ResistanceType.Physical, 50, 60);
            SetResistance(ResistanceType.Fire, 70, 80);
            SetResistance(ResistanceType.Cold, 20, 30);
            SetResistance(ResistanceType.Poison, 30, 40);
            SetResistance(ResistanceType.Energy, 30, 40);

            SetSkill(SkillName.MagicResist, 60.0, 70.0);
            SetSkill(SkillName.Tactics, 60.0, 70.0);
            SetSkill(SkillName.Wrestling, 60.0, 70.0);
            SetSkill(SkillName.Magery, 50.0, 60.0);

            Fame = 8000;
            Karma = -8000;

            VirtualArmor = 50;

            m_NextFireBreath = DateTime.UtcNow;
            PackItem(new SulfurousAsh(5));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.HighScrolls);
            AddLoot(LootPack.Gems, 3);
        }

        public override bool CanRummageCorpses => true;
        public override bool HasBreath => true;

        public override void OnThink()
        {
            base.OnThink();

            if (Combatant != null && DateTime.UtcNow >= m_NextFireBreath)
            {
                Mobile target = Combatant;

                if (target != null && target.Alive && CanBeHarmful(target) && InLOS(target) && InRange(target, 8))
                {
                    if (Utility.Random(100) < 20)
                    {
                        FireBreath(target);
                        m_NextFireBreath = DateTime.UtcNow + TimeSpan.FromSeconds(8.0 + Utility.Random(4));
                    }
                }
            }
        }

        private void FireBreath(Mobile target)
        {
            if (target == null || !target.Alive || !CanBeHarmful(target))
                return;

            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*inferno breath*");
            Animate(12, 5, 1, true, false, 0);

            Timer.DelayCall(TimeSpan.FromMilliseconds(500), () =>
            {
                if (target != null && target.Alive && CanBeHarmful(target))
                {
                    MovingParticles(target, 0x36D4, 7, 0, false, true, 9502, 4019, 0x160);
                    PlaySound(0x227);

                    foreach (Mobile m in target.GetMobilesInRange(2))
                    {
                        if (m != this && CanBeHarmful(m))
                        {
                            AOS.Damage(m, this, Utility.Random(15, 25), 0, 100, 0, 0, 0);
                            m.FixedParticles(0x3709, 10, 30, 5052, EffectLayer.LeftFoot);
                        }
                    }
                }
            });
        }

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*dragon claw*");
        }

        public InfernoDragon(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_NextFireBreath = DateTime.UtcNow;
        }
    }

    [CorpseName("a volcanic behemoth corpse")]
    public class VolcanicBehemoth : BaseCreature
    {
        [Constructable]
        public VolcanicBehemoth() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Volcanic Behemoth";
            Body = 788; // Behemoth body
            BaseSoundID = 0x4F5;
            Hue = 1363; // Dark red hue

            SetStr(180, 220);
            SetDex(30, 50);
            SetInt(20, 40);

            SetHits(150, 200);

            SetDamage(15, 22);

            SetDamageType(ResistanceType.Physical, 40);
            SetDamageType(ResistanceType.Fire, 60);

            SetResistance(ResistanceType.Physical, 55, 65);
            SetResistance(ResistanceType.Fire, 65, 75);
            SetResistance(ResistanceType.Cold, 25, 35);
            SetResistance(ResistanceType.Poison, 35, 45);
            SetResistance(ResistanceType.Energy, 25, 35);

            SetSkill(SkillName.MagicResist, 50.0, 60.0);
            SetSkill(SkillName.Tactics, 70.0, 80.0);
            SetSkill(SkillName.Wrestling, 70.0, 80.0);

            Fame = 7000;
            Karma = -7000;

            VirtualArmor = 55;

            PackItem(new SulfurousAsh(6));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.Gems, 3);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*earth-shaking stomp*");

            // Ground shake effect
            if (Utility.RandomDouble() < 0.3)
            {
                FixedParticles(0x3822, 20, 10, 0x13A7, 0, 0, EffectLayer.Head);
                PlaySound(0x65A);

                foreach (Mobile m in GetMobilesInRange(3))
                {
                    if (m != this && CanBeHarmful(m))
                    {
                        m.SendMessage("The ground shakes beneath your feet!");
                        // Small chance to knock back
                        if (Utility.RandomDouble() < 0.5)
                        {
                            m.FixedParticles(0x3728, 10, 15, 9955, EffectLayer.Waist);
                        }
                    }
                }
            }
        }

        public VolcanicBehemoth(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("an infernal lord corpse")]
    public class InfernalLord : BaseCreature
    {
        [Constructable]
        public InfernalLord() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Fire Lord";
            Body = 9; // Human-like body
            BaseSoundID = 0x47D;
            Hue = 1364; // Bright orange hue

            SetStr(120, 150);
            SetDex(70, 90);
            SetInt(100, 130);

            SetHits(100, 130);
            SetMana(100, 130);

            SetDamage(10, 16);

            SetDamageType(ResistanceType.Physical, 30);
            SetDamageType(ResistanceType.Fire, 70);

            SetResistance(ResistanceType.Physical, 45, 55);
            SetResistance(ResistanceType.Fire, 75, 85);
            SetResistance(ResistanceType.Cold, 25, 35);
            SetResistance(ResistanceType.Poison, 40, 50);
            SetResistance(ResistanceType.Energy, 35, 45);

            SetSkill(SkillName.MagicResist, 70.0, 80.0);
            SetSkill(SkillName.Tactics, 55.0, 65.0);
            SetSkill(SkillName.Wrestling, 55.0, 65.0);
            SetSkill(SkillName.Magery, 70.0, 80.0);

            Fame = 6000;
            Karma = -6000;

            VirtualArmor = 45;

            PackItem(new SulfurousAsh(4));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.HighScrolls);
            AddLoot(LootPack.Gems, 2);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*blazing strike*");

            // Fire nova effect
            if (Utility.RandomDouble() < 0.4)
            {
                FixedParticles(0x36CB, 20, 10, 5044, EffectLayer.Head);
                PlaySound(0x208);

                foreach (Mobile m in GetMobilesInRange(2))
                {
                    if (m != this && CanBeHarmful(m))
                    {
                        AOS.Damage(m, this, Utility.Random(8, 12), 0, 100, 0, 0, 0);
                        m.FixedParticles(0x3709, 10, 30, 5052, EffectLayer.LeftFoot);
                    }
                }
            }
        }

        public InfernalLord(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a lava titan corpse")]
    public class LavaTitan : BaseCreature
    {
        [Constructable]
        public LavaTitan() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Lava Titan";
            Body = 76; // Titan body
            BaseSoundID = 609;
            Hue = 1365; // Deep orange hue

            SetStr(160, 190);
            SetDex(40, 60);
            SetInt(30, 50);

            SetHits(130, 170);

            SetDamage(13, 20);

            SetDamageType(ResistanceType.Physical, 45);
            SetDamageType(ResistanceType.Fire, 55);

            SetResistance(ResistanceType.Physical, 50, 60);
            SetResistance(ResistanceType.Fire, 60, 70);
            SetResistance(ResistanceType.Cold, 20, 30);
            SetResistance(ResistanceType.Poison, 30, 40);
            SetResistance(ResistanceType.Energy, 25, 35);

            SetSkill(SkillName.MagicResist, 45.0, 55.0);
            SetSkill(SkillName.Tactics, 65.0, 75.0);
            SetSkill(SkillName.Wrestling, 65.0, 75.0);

            Fame = 5500;
            Karma = -5500;

            VirtualArmor = 48;

            PackItem(new SulfurousAsh(5));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.Gems, 2);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*molten fist*");

            // Lava splash effect
            if (Utility.RandomDouble() < 0.35)
            {
                defender.FixedParticles(0x36B0, 20, 10, 5044, EffectLayer.Head);
                defender.PlaySound(0x346);

                AOS.Damage(defender, this, Utility.Random(6, 10), 0, 100, 0, 0, 0);
            }
        }

        public LavaTitan(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a blaze phoenix corpse")]
    public class BlazePhoenix : BaseCreature
    {
        [Constructable]
        public BlazePhoenix() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Blaze Phoenix";
            Body = 5; // Bird body
            BaseSoundID = 0x8F;
            Hue = 1366; // Fiery orange hue

            SetStr(100, 130);
            SetDex(80, 100);
            SetInt(90, 120);

            SetHits(90, 120);
            SetMana(90, 120);

            SetDamage(8, 14);

            SetDamageType(ResistanceType.Fire, 100);

            SetResistance(ResistanceType.Physical, 35, 45);
            SetResistance(ResistanceType.Fire, 80, 90);
            SetResistance(ResistanceType.Cold, 15, 25);
            SetResistance(ResistanceType.Poison, 35, 45);
            SetResistance(ResistanceType.Energy, 40, 50);

            SetSkill(SkillName.MagicResist, 65.0, 75.0);
            SetSkill(SkillName.Tactics, 50.0, 60.0);
            SetSkill(SkillName.Wrestling, 50.0, 60.0);
            SetSkill(SkillName.Magery, 65.0, 75.0);

            Fame = 5000;
            Karma = -5000;

            VirtualArmor = 40;

            PackItem(new SulfurousAsh(3));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.MedScrolls);
            AddLoot(LootPack.Gems, 2);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*wing of flame*");
        }

        public BlazePhoenix(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a crimson overlord corpse")]
    public class CrimsonOverlord : BaseCreature
    {
        [Constructable]
        public CrimsonOverlord() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Crimson Overlord";
            Body = 9; // Human-like body
            BaseSoundID = 0x47D;
            Hue = 1367; // Blood red hue

            SetStr(140, 170);
            SetDex(60, 80);
            SetInt(110, 140);

            SetHits(110, 150);
            SetMana(110, 140);

            SetDamage(11, 17);

            SetDamageType(ResistanceType.Physical, 35);
            SetDamageType(ResistanceType.Fire, 65);

            SetResistance(ResistanceType.Physical, 50, 60);
            SetResistance(ResistanceType.Fire, 70, 80);
            SetResistance(ResistanceType.Cold, 30, 40);
            SetResistance(ResistanceType.Poison, 45, 55);
            SetResistance(ResistanceType.Energy, 40, 50);

            SetSkill(SkillName.MagicResist, 75.0, 85.0);
            SetSkill(SkillName.Tactics, 60.0, 70.0);
            SetSkill(SkillName.Wrestling, 60.0, 70.0);
            SetSkill(SkillName.Magery, 75.0, 85.0);

            Fame = 7500;
            Karma = -7500;

            VirtualArmor = 52;

            PackItem(new SulfurousAsh(6));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.HighScrolls);
            AddLoot(LootPack.Gems, 3);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*infernal command*");

            // Command effect - forces nearby weak monsters to attack
            if (Utility.RandomDouble() < 0.25)
            {
                FixedParticles(0x375A, 10, 15, 5037, EffectLayer.Head);
                PlaySound(0x1E5);

                foreach (Mobile m in GetMobilesInRange(5))
                {
                    if (m is BaseCreature && !(m is CrimsonOverlord) && CanBeHarmful(m))
                    {
                        BaseCreature bc = (BaseCreature)m;
                        if (bc.Combatant == null)
                        {
                            bc.Combatant = defender;
                            bc.PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*answering the call*");
                        }
                    }
                }
            }
        }

        public CrimsonOverlord(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a molten giant corpse")]
    public class MoltenGiant : BaseCreature
    {
        [Constructable]
        public MoltenGiant() : base(AIType.AI_Melee, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = "Molten Giant";
            Body = 485; // Giant body
            BaseSoundID = 0x4F5;
            Hue = 1368; // Lava orange hue

            SetStr(200, 240);
            SetDex(25, 40);
            SetInt(15, 30);

            SetHits(180, 230);

            SetDamage(16, 24);

            SetDamageType(ResistanceType.Physical, 50);
            SetDamageType(ResistanceType.Fire, 50);

            SetResistance(ResistanceType.Physical, 60, 70);
            SetResistance(ResistanceType.Fire, 70, 80);
            SetResistance(ResistanceType.Cold, 30, 40);
            SetResistance(ResistanceType.Poison, 40, 50);
            SetResistance(ResistanceType.Energy, 30, 40);

            SetSkill(SkillName.MagicResist, 55.0, 65.0);
            SetSkill(SkillName.Tactics, 75.0, 85.0);
            SetSkill(SkillName.Wrestling, 75.0, 85.0);

            Fame = 8500;
            Karma = -8500;

            VirtualArmor = 60;

            PackItem(new SulfurousAsh(7));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.Gems, 4);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*volcanic rage*");

            // Massive eruption effect
            if (Utility.RandomDouble() < 0.2)
            {
                FixedParticles(0x36BD, 20, 10, 5044, EffectLayer.Head);
                PlaySound(0x307);

                foreach (Mobile m in GetMobilesInRange(4))
                {
                    if (m != this && CanBeHarmful(m))
                    {
                        AOS.Damage(m, this, Utility.Random(10, 20), 0, 100, 0, 0, 0);
                        m.FixedParticles(0x3709, 10, 30, 5052, EffectLayer.LeftFoot);
                    }
                }
            }
        }

        public MoltenGiant(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    [CorpseName("a hellfire drake corpse")]
    public class HellfireDrake : BaseCreature
    {
        private DateTime m_NextHellfire;

        [Constructable]
        public HellfireDrake() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Hellfire Drake";
            Body = Utility.RandomList(60, 61);
            BaseSoundID = 362;
            Hue = 1369; // Hellish red hue

            SetStr(130, 160);
            SetDex(60, 80);
            SetInt(70, 100);

            SetHits(100, 140);
            SetMana(70, 100);

            SetDamage(10, 16);

            SetDamageType(ResistanceType.Physical, 40);
            SetDamageType(ResistanceType.Fire, 60);

            SetResistance(ResistanceType.Physical, 45, 55);
            SetResistance(ResistanceType.Fire, 65, 75);
            SetResistance(ResistanceType.Cold, 25, 35);
            SetResistance(ResistanceType.Poison, 35, 45);
            SetResistance(ResistanceType.Energy, 30, 40);

            SetSkill(SkillName.MagicResist, 55.0, 65.0);
            SetSkill(SkillName.Tactics, 55.0, 65.0);
            SetSkill(SkillName.Wrestling, 55.0, 65.0);
            SetSkill(SkillName.Magery, 55.0, 65.0);

            Fame = 6500;
            Karma = -6500;

            VirtualArmor = 45;

            m_NextHellfire = DateTime.UtcNow;
            PackItem(new SulfurousAsh(4));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.HighScrolls);
            AddLoot(LootPack.Gems, 2);
        }

        public override bool CanRummageCorpses => true;

        public override void OnThink()
        {
            base.OnThink();

            if (Combatant != null && DateTime.UtcNow >= m_NextHellfire)
            {
                Mobile target = Combatant;

                if (target != null && target.Alive && CanBeHarmful(target) && InLOS(target) && InRange(target, 10))
                {
                    if (Utility.Random(100) < 15)
                    {
                        HellfireBlast(target);
                        m_NextHellfire = DateTime.UtcNow + TimeSpan.FromSeconds(10.0 + Utility.Random(5));
                    }
                }
            }
        }

        private void HellfireBlast(Mobile target)
        {
            if (target == null || !target.Alive || !CanBeHarmful(target))
                return;

            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*hellfire blast*");
            Animate(12, 5, 1, true, false, 0);

            Timer.DelayCall(TimeSpan.FromMilliseconds(600), () =>
            {
                if (target != null && target.Alive && CanBeHarmful(target))
                {
                    MovingParticles(target, 0x36D4, 7, 0, false, true, 9502, 4019, 0x160);
                    PlaySound(0x44B);

                    // Area effect damage
                    foreach (Mobile m in target.GetMobilesInRange(3))
                    {
                        if (m != this && CanBeHarmful(m))
                        {
                            AOS.Damage(m, this, Utility.Random(12, 20), 0, 100, 0, 0, 0);
                            m.FixedParticles(0x3709, 10, 30, 5052, EffectLayer.LeftFoot);
                        }
                    }
                }
            });
        }

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*drake bite*");
        }

        public HellfireDrake(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_NextHellfire = DateTime.UtcNow;
        }
    }

    [CorpseName("a pyroclastic horror corpse")]
    public class PyroclasticHorror : BaseCreature
    {
        [Constructable]
        public PyroclasticHorror() : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.3, 0.5)
        {
            Name = "Pyroclastic Horror";
            Body = 780; // Horror body
            BaseSoundID = 0x4FB;
            Hue = 1370; // Ashy red hue

            SetStr(110, 140);
            SetDex(50, 70);
            SetInt(80, 110);

            SetHits(85, 115);
            SetMana(80, 110);

            SetDamage(9, 15);

            SetDamageType(ResistanceType.Physical, 25);
            SetDamageType(ResistanceType.Fire, 75);

            SetResistance(ResistanceType.Physical, 40, 50);
            SetResistance(ResistanceType.Fire, 60, 70);
            SetResistance(ResistanceType.Cold, 20, 30);
            SetResistance(ResistanceType.Poison, 50, 60);
            SetResistance(ResistanceType.Energy, 35, 45);

            SetSkill(SkillName.MagicResist, 60.0, 70.0);
            SetSkill(SkillName.Tactics, 45.0, 55.0);
            SetSkill(SkillName.Wrestling, 45.0, 55.0);
            SetSkill(SkillName.Magery, 60.0, 70.0);

            Fame = 4500;
            Karma = -4500;

            VirtualArmor = 38;

            PackItem(new SulfurousAsh(3));
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.Rich);
            AddLoot(LootPack.MedScrolls);
            AddLoot(LootPack.Gems, 1);
        }

        public override bool CanRummageCorpses => true;

        public override void OnGaveMeleeAttack(Mobile defender)
        {
            base.OnGaveMeleeAttack(defender);
            PublicOverheadMessage(Network.MessageType.Regular, 0x3B2, false, "*ash cloud*");

            // Poison ash effect
            if (Utility.RandomDouble() < 0.3)
            {
                defender.FixedParticles(0x36B0, 20, 10, 5044, 0x48D, 0, EffectLayer.Head);
                defender.PlaySound(0x1E5);

                defender.ApplyPoison(this, Poison.Regular);
            }
        }

        public PyroclasticHorror(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
