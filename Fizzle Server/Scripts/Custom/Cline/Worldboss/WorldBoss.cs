using System;
using Server.Items;
using System.Collections.Generic;
using Server;
using Server.Network;
using Server.Spells;
using Server.Spells.Fifth;
using Server.Spells.Seventh;
using Server.Spells.Sixth;

namespace Server.Mobiles
{
    [CorpseName("a world boss corpse")]
    public abstract class BaseWorldBoss : BaseCreature
    {
        private DateTime m_LastSpecialAbility;
#pragma warning disable CS0414 // The field is assigned but its value is never used
        private bool m_IsImmuneToPoison;
#pragma warning restore CS0414
        private bool m_DeathProcessed;
        private string m_DungeonName;

        public string DungeonName
        {
            get => m_DungeonName;
            set => m_DungeonName = value;
        }

        public override bool IgnoreYoungProtection => true;
        public override bool DeleteCorpseOnDeath => true;

        protected BaseWorldBoss(string name, int body, int soundID) : base(AIType.AI_Mage, FightMode.Closest, 10, 1, 0.2, 0.4)
        {
            Name = name;
            Title = "[World Boss]";
            Body = body;
            BaseSoundID = soundID;

            Hue = Utility.RandomBrightHue(); // Random bright hue for variety

            SetStr(3000);
            SetDex(150);
            SetInt(2000);

            SetHits(75000);
            SetMana(15000);
            SetStam(500);

            SetDamage(35, 50);

            SetDamageType(ResistanceType.Physical, 25);
            SetDamageType(ResistanceType.Fire, 25);
            SetDamageType(ResistanceType.Cold, 25);
            SetDamageType(ResistanceType.Poison, 25);
            SetDamageType(ResistanceType.Energy, 25);

            SetResistance(ResistanceType.Physical, 65);
            SetResistance(ResistanceType.Fire, 65);
            SetResistance(ResistanceType.Cold, 65);
            SetResistance(ResistanceType.Poison, 75);
            SetResistance(ResistanceType.Energy, 65);

            SetSkill(SkillName.DetectHidden, 140.0);
            SetSkill(SkillName.EvalInt, 140.0);
            SetSkill(SkillName.Magery, 140.0);
            SetSkill(SkillName.Meditation, 140.0);
            SetSkill(SkillName.MagicResist, 180.0);
            SetSkill(SkillName.Tactics, 140.0);
            SetSkill(SkillName.Wrestling, 140.0);
            SetSkill(SkillName.Anatomy, 120.0);
            SetSkill(SkillName.Poisoning, 120.0);

            Fame = 75000;
            Karma = -75000;

            VirtualArmor = 100;

            m_LastSpecialAbility = DateTime.MinValue;
            m_IsImmuneToPoison = true;
        }

        public override void GenerateLoot()
        {
            AddLoot(LootPack.SuperBoss, 3);
            AddLoot(LootPack.HighScrolls, Utility.RandomMinMax(10, 30));
            PackGold(50000, 100000);
            AddLoot(LootPack.Gems, 20);
        }

        public override bool BardImmune => true;
        public override bool Unprovokable => true;
        public override bool AreaPeaceImmune => true;
        public override Poison PoisonImmune => Poison.Lethal;

        public override int TreasureMapLevel => 5;

        public override WeaponAbility GetWeaponAbility()
        {
            switch (Utility.Random(3))
            {
                default:
                case 0: return WeaponAbility.DoubleStrike;
                case 1: return WeaponAbility.WhirlwindAttack;
                case 2: return WeaponAbility.CrushingBlow;
            }
        }

        public override void OnThink()
        {
            base.OnThink();

            // Don't use special abilities if dead or death is being processed
            if (Deleted || !Alive || m_DeathProcessed)
                return;

            // Special ability every 20-45 seconds
            if (DateTime.UtcNow >= m_LastSpecialAbility + TimeSpan.FromSeconds(Utility.RandomMinMax(20, 45)))
            {
                UseSpecialAbility();
                m_LastSpecialAbility = DateTime.UtcNow;
            }
        }

        protected virtual void UseSpecialAbility()
        {
            // Base implementation - can be overridden
            // Random area effect
            if (Combatant != null && Utility.RandomDouble() < 0.7)
            {
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 8);
                foreach (Mobile m in eable)
                {
                    if (m != this && CanBeHarmful(m) && InLOS(m))
                    {
                        DoHarmful(m);
                        Effects.SendBoltEffect(m, true, Utility.RandomBrightHue());
                        AOS.Damage(m, this, Utility.RandomMinMax(50, 100), 0, 100, 0, 0, 0);
                        m.SendMessage("You are struck by a powerful energy bolt!");
                    }
                }
                eable.Free();
            }
        }

        public override void OnDeath(Container c)
        {
            // Prevent multiple death processing
            if (m_DeathProcessed)
                return;

            m_DeathProcessed = true;

            // Call base death processing first (handles looting rights, fame/karma, etc.)
            base.OnDeath(c);

            // Now do our custom death handling after base processing is complete

            // Broadcast defeat
            World.Broadcast(0x35, true, $"The Boss has been defeated in {Region?.Name ?? "the depths"} depths!");

            // Manually delete the corpse immediately to prevent lingering bodies
            if (c != null && !c.Deleted)
            {
                // Use a timer to ensure corpse deletion happens after all processing
                Timer.DelayCall(TimeSpan.Zero, () =>
                {
                    if (c != null && !c.Deleted)
                    {
                        c.Delete();
                        Console.WriteLine($"World Boss corpse deleted: {Name}");
                    }
                });
            }

            // Spawn smoking chest instead of corpse
            try
            {
                if (Map != null && Map != Map.Internal)
                {
                    // Find a valid location near the boss's death location
                    Point3D chestLoc = Location;
                    bool validLocation = false;

                    // Try the exact location first
                    if (Map.CanFit(chestLoc, 1, false, false))
                    {
                        validLocation = true;
                    }
                    else
                    {
                        // Try nearby locations
                        for (int attempts = 0; attempts < 10 && !validLocation; attempts++)
                        {
                            int offsetX = Utility.RandomMinMax(-2, 2);
                            int offsetY = Utility.RandomMinMax(-2, 2);
                            chestLoc = new Point3D(X + offsetX, Y + offsetY, Z);

                            if (Map.CanFit(chestLoc, 1, false, false))
                            {
                                validLocation = true;
                            }
                        }
                    }

                    if (validLocation)
                    {
                        SmokingMetalChest chest = new SmokingMetalChest();
                        chest.MoveToWorld(chestLoc, Map);
                        Console.WriteLine($"World Boss chest spawned at {chestLoc} on {Map.Name}");
                    }
                    else
                    {
                        Console.WriteLine($"Could not find valid location for World Boss chest near {Location} on {Map.Name}");
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid map for World Boss chest spawn: {Map}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error spawning World Boss chest: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }

            // Reward top damagers
            DistributeRewards();

            // Notify the event system
            Server.Engines.WorldBoss.WorldBossEvent.OnBossDeath(this);

            // Send death message to Discord
            string dungeonText = string.IsNullOrEmpty(DungeonName) ? "a dungeon" : DungeonName;
            string deathMessage = $"{Name} has been defeated in {dungeonText}! The battle is over.";
            Server.Engines.WorldBoss.WorldBossEvent.SendDeathDiscordWebhook(deathMessage);
        }

        private void DistributeRewards()
        {
            // Sort damagers by damage dealt
            List<DamageEntry> sortedDamagers = new List<DamageEntry>();
            foreach (DamageEntry de in DamageEntries)
            {
                if (!de.HasExpired && de.Damager.Player)
                    sortedDamagers.Add(de);
            }

            sortedDamagers.Sort((a, b) => b.DamageGiven.CompareTo(a.DamageGiven));

            if (sortedDamagers.Count == 0)
                return;

            // Top 3 damagers get special rewards
            int rewardCount = Math.Min(3, sortedDamagers.Count);

            for (int i = 0; i < rewardCount; i++)
            {
                Mobile player = sortedDamagers[i].Damager;
                int damageDealt = sortedDamagers[i].DamageGiven;

                // Gold reward based on damage and position
                int goldAmount = (damageDealt / 10) + ((3 - i) * 5000); // More gold for higher position
                player.AddToBackpack(new Gold(goldAmount));

                // Position-based artifact chance
                double artifactChance = 0.8 - (i * 0.2); // 80%, 60%, 40% chance for positions 1, 2, 3
                if (Utility.RandomDouble() < artifactChance)
                {
                    Item artifact = CreateRandomArtifact();
                    if (artifact != null)
                    {
                        player.AddToBackpack(artifact);
                        player.SendMessage($"For your {GetOrdinal(i + 1)} place finish in defeating the World Boss, you have been awarded a special artifact!");
                    }
                }
                else
                {
                    // Give high-level scrolls instead
                    Item scroll = CreateRandomScroll();
                    if (scroll != null)
                    {
                        player.AddToBackpack(scroll);
                        player.SendMessage($"For your {GetOrdinal(i + 1)} place finish, you have been awarded a powerful scroll!");
                    }
                }

                // Broadcast top performers
                if (i == 0)
                    World.Broadcast(0x482, true, $"{player.Name} dealt the most damage to the World Boss and claims victory!");

                // Personal message with stats
                player.SendMessage($"You dealt {damageDealt} damage to the World Boss and earned {goldAmount} gold!");
            }

            // Small participation reward for others
            for (int i = rewardCount; i < sortedDamagers.Count; i++)
            {
                Mobile player = sortedDamagers[i].Damager;
                int goldAmount = Math.Max(100, sortedDamagers[i].DamageGiven / 50);
                player.AddToBackpack(new Gold(goldAmount));
                player.SendMessage($"For participating in the World Boss battle, you receive {goldAmount} gold!");
            }
        }

        private string GetOrdinal(int number)
        {
            if (number == 1) return "1st";
            if (number == 2) return "2nd";
            if (number == 3) return "3rd";
            return number + "th";
        }

        private Item CreateRandomArtifact()
        {
            // Simple artifact creation - can be expanded
            switch (Utility.Random(5))
            {
                case 0: return new Aegis();
                case 1: return new BladeOfInsanity();
                case 2: return new Frostbringer();
                case 3: return new StaffOfTheMagi();
                case 4: return new DivineCountenance();
                default: return null;
            }
        }

        private Item CreateRandomScroll()
        {
            // Create high-level spell scrolls
            switch (Utility.Random(8))
            {
                case 0: return new SpellScroll(678, 0x1F6D); // Resurrection
                case 1: return new SpellScroll(687, 0x1F6E); // Earthquake
                case 2: return new SpellScroll(689, 0x1F6F); // Energy Vortex
                case 3: return new SpellScroll(682, 0x1F6A); // Summon Air Elemental
                case 4: return new SpellScroll(683, 0x1F6B); // Summon Daemon
                case 5: return new SpellScroll(684, 0x1F6C); // Summon Earth Elemental
                case 6: return new SpellScroll(685, 0x1F6D); // Summon Fire Elemental
                case 7: return new SpellScroll(686, 0x1F6E); // Summon Water Elemental
                default: return new SpellScroll(678, 0x1F6D); // Resurrection fallback
            }
        }

        public BaseWorldBoss(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)1);
            writer.Write(m_DungeonName);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            if (version >= 1)
                m_DungeonName = reader.ReadString();
        }
    }

    public class AncientTerror : BaseWorldBoss
    {
        [Constructable]
        public AncientTerror() : base("Ancient Terror", 318, 0x165) // Demon body
        {
        }

        protected override void UseSpecialAbility()
        {
            // Summon demonic minions
            if (Utility.RandomDouble() < 0.6)
            {
                for (int i = 0; i < Utility.RandomMinMax(2, 4); i++)
                {
                    Point3D loc = new Point3D(X + Utility.RandomMinMax(-3, 3), Y + Utility.RandomMinMax(-3, 3), Z);
                    if (Map.CanSpawnMobile(loc))
                    {
                        BaseCreature minion = new Daemon();
                        minion.MoveToWorld(loc, Map);
                        minion.Combatant = Combatant;
                        minion.Say("The Ancient Terror commands me to destroy you!");
                    }
                }
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*summons demonic minions*");
            }
            else
            {
                base.UseSpecialAbility();
            }
        }

        public AncientTerror(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class ShadowOverlord : BaseWorldBoss
    {
        [Constructable]
        public ShadowOverlord() : base("Shadow Overlord", 146, 0x4B0) // Shadow body
        {
        }

        protected override void UseSpecialAbility()
        {
            // Shadow teleport and ambush
            if (Utility.RandomDouble() < 0.5)
            {
                if (Combatant != null)
                {
                    Point3D newLoc = Combatant.Location;
                    newLoc.X += Utility.RandomMinMax(-2, 2);
                    newLoc.Y += Utility.RandomMinMax(-2, 2);

                    if (Map.CanSpawnMobile(newLoc))
                    {
                        MoveToWorld(newLoc, Map);
                        PublicOverheadMessage(MessageType.Regular, 0x21, true, "*teleports behind you*");
                        Effects.SendLocationEffect(Location, Map, 0x3728, 10, 10); // Shadow effect

                        // Ambush attack
                        if (Combatant != null && InRange(Combatant, 1))
                        {
                            AOS.Damage(Combatant, this, Utility.RandomMinMax(150, 250), 0, 0, 100, 0, 0);
                            Combatant.SendMessage("The Shadow Overlord ambushes you from behind!");
                        }
                    }
                }
            }
            else
            {
                // Shadow clones
                for (int i = 0; i < Utility.RandomMinMax(1, 3); i++)
                {
                    Point3D loc = new Point3D(X + Utility.RandomMinMax(-5, 5), Y + Utility.RandomMinMax(-5, 5), Z);
                    if (Map.CanSpawnMobile(loc))
                    {
                        Effects.SendLocationEffect(loc, Map, 0x3728, 10, 10);
                        // Create shadow clone effect (visual only for now)
                    }
                }
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*creates shadow clones*");
            }
        }

        public ShadowOverlord(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class FlameTyrant : BaseWorldBoss
    {
        [Constructable]
        public FlameTyrant() : base("Flame Tyrant", 15, 0x44) // Fire elemental body
        {
        }

        protected override void UseSpecialAbility()
        {
            // Fire breath and meteor shower
            if (Utility.RandomDouble() < 0.5)
            {
                // Fire breath
                if (Combatant != null && InRange(Combatant, 10))
                {
                    PublicOverheadMessage(MessageType.Regular, 0x21, true, "*breathes fire*");
                    Effects.SendMovingEffect(this, Combatant, 0x36D4, 5, 0, false, false, 0, 0);

                    Timer.DelayCall(TimeSpan.FromSeconds(1.0), () =>
                    {
                        if (Combatant != null && InRange(Combatant, 12))
                        {
                            AOS.Damage(Combatant, this, Utility.RandomMinMax(200, 300), 100, 0, 0, 0, 0);
                            Combatant.SendMessage("You are engulfed in flames!");
                        }
                    });
                }
            }
            else
            {
                // Meteor shower
                for (int i = 0; i < Utility.RandomMinMax(3, 6); i++)
                {
                    Point3D targetLoc = new Point3D(
                        X + Utility.RandomMinMax(-8, 8),
                        Y + Utility.RandomMinMax(-8, 8),
                        Z);

                    Effects.SendLocationEffect(targetLoc, Map, 0x36BD, 20, 10);
                    Timer.DelayCall(TimeSpan.FromSeconds(0.5), () =>
                    {
                        Effects.SendLocationEffect(targetLoc, Map, 0x36BD, 20, 10);
                        IPooledEnumerable eable = Map.GetMobilesInRange(targetLoc, 2);
                        foreach (Mobile m in eable)
                        {
                            if (m != this && CanBeHarmful(m))
                            {
                                AOS.Damage(m, this, Utility.RandomMinMax(80, 120), 100, 0, 0, 0, 0);
                                m.SendMessage("A meteor crashes down upon you!");
                            }
                        }
                        eable.Free();
                    });
                }
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*summons meteors from the heavens*");
            }
        }

        public FlameTyrant(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class IceWraith : BaseWorldBoss
    {
        [Constructable]
        public IceWraith() : base("Ice Wraith", 26, 0x482) // Wraith body
        {
        }

        protected override void UseSpecialAbility()
        {
            // Ice blast and freeze
            if (Utility.RandomDouble() < 0.6)
            {
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 6);
                foreach (Mobile m in eable)
                {
                    if (m != this && CanBeHarmful(m) && InLOS(m))
                    {
                        Effects.SendBoltEffect(m, true, 0x481);
                        AOS.Damage(m, this, Utility.RandomMinMax(100, 150), 0, 100, 0, 0, 0);
                        m.SendMessage("An icy blast freezes your very soul!");
                        m.Freeze(TimeSpan.FromSeconds(3.0));
                    }
                }
                eable.Free();
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*unleashes an icy blast*");
            }
            else
            {
                // Summon ice elementals
                for (int i = 0; i < Utility.RandomMinMax(1, 3); i++)
                {
                    Point3D loc = new Point3D(X + Utility.RandomMinMax(-4, 4), Y + Utility.RandomMinMax(-4, 4), Z);
                    if (Map.CanSpawnMobile(loc))
                    {
                        BaseCreature minion = new SnowElemental();
                        minion.MoveToWorld(loc, Map);
                        minion.Combatant = Combatant;
                        Effects.SendLocationEffect(loc, Map, 0x913, 20, 10);
                    }
                }
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*summons ice elementals*");
            }
        }

        public IceWraith(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class VoidBehemoth : BaseWorldBoss
    {
        [Constructable]
        public VoidBehemoth() : base("Void Behemoth", 21, 0x16C) // Behemoth body
        {
        }

        protected override void UseSpecialAbility()
        {
            // Void rift and tentacle attack
            if (Utility.RandomDouble() < 0.4)
            {
                // Void rift - teleport nearby players
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 10);
                foreach (Mobile m in eable)
                {
                    if (m.Player && CanBeHarmful(m) && Utility.RandomDouble() < 0.3)
                    {
                        Point3D newLoc = new Point3D(
                            X + Utility.RandomMinMax(-5, 5),
                            Y + Utility.RandomMinMax(-5, 5),
                            Z);

                        if (Map.CanSpawnMobile(newLoc))
                        {
                            m.MoveToWorld(newLoc, Map);
                            Effects.SendLocationEffect(m.Location, Map, 0x3728, 10, 10);
                            m.SendMessage("The void pulls you through a rift!");
                        }
                    }
                }
                eable.Free();
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*tears open a void rift*");
            }
            else
            {
                // Earth-shaking stomp
                Effects.SendLocationEffect(Location, Map, 0x36BD, 20, 10);
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 5);
                foreach (Mobile m in eable)
                {
                    if (m != this && CanBeHarmful(m))
                    {
                        AOS.Damage(m, this, Utility.RandomMinMax(120, 180), 50, 50, 0, 0, 0);
                        m.SendMessage("The ground shakes violently beneath you!");
                        // Knockback effect
                        if (Utility.RandomDouble() < 0.5)
                        {
                            int dx = m.X - X;
                            int dy = m.Y - Y;
                            int distance = (int)Math.Sqrt(dx * dx + dy * dy);

                            if (distance > 0)
                            {
                                dx = (dx * 2) / distance;
                                dy = (dy * 2) / distance;

                                Point3D newLoc = new Point3D(m.X + dx, m.Y + dy, m.Z);
                                if (Map.CanSpawnMobile(newLoc))
                                    m.MoveToWorld(newLoc, Map);
                            }
                        }
                    }
                }
                eable.Free();
                PublicOverheadMessage(MessageType.Regular, 0x21, true, "*stomps the ground with earth-shaking force*");
            }
        }

        public VoidBehemoth(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class SmokingMetalChest : MetalChest
    {
        private Timer m_UnlockTimer;
        private Timer m_SmokeTimer;
        private List<Static> m_SmokeEffects;

        [Constructable]
        public SmokingMetalChest() : base()
        {
            Name = "Smoking Metal Chest";
            Hue = 0x455; // Dark metal hue
            Locked = true;
            LockLevel = 100;
            MaxLockLevel = 100;
            RequiredSkill = 100;
            Movable = false; // Make chest non-movable

            m_SmokeEffects = new List<Static>();

            // Start smoke effects timer
            m_SmokeTimer = new SmokeEffectTimer(this);
            m_SmokeTimer.Start();

            // Timer to unlock after 1 minute
            m_UnlockTimer = new UnlockTimer(this);
            m_UnlockTimer.Start();
        }

        private void CreateRandomSmokeEffect()
        {
            if (Deleted || Map == null || Map == Map.Internal)
                return;

            try
            {
                // Create smoke at random positions around the chest
                int offsetX = Utility.RandomMinMax(-3, 3);
                int offsetY = Utility.RandomMinMax(-3, 3);
                int offsetZ = Utility.RandomMinMax(5, 15);

                Point3D smokeLoc = new Point3D(X + offsetX, Y + offsetY, Z + offsetZ);

                // Only create if the location is valid
                if (Map.CanFit(smokeLoc, 1, false, false))
                {
                    Static smoke = new Static(0x3914); // Smoke effect item ID
                    smoke.Hue = Utility.RandomList(0x96D, 0x97A, 0x96C); // Random smoke hues
                    smoke.MoveToWorld(smokeLoc, Map);

                    // Add to effects list for cleanup
                    m_SmokeEffects.Add(smoke);

                    // Remove the smoke after a few seconds
                    Timer.DelayCall(TimeSpan.FromSeconds(Utility.RandomMinMax(3, 8)), () =>
                    {
                        if (smoke != null && !smoke.Deleted)
                        {
                            smoke.Delete();
                            m_SmokeEffects.Remove(smoke);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating smoke effect: {ex.Message}");
            }
        }

        public override void OnItemLifted(Mobile from, Item item)
        {
            // Chest opened, remove effects
            ClearAllEffects();
            base.OnItemLifted(from, item);
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (Locked)
            {
                from.SendMessage("The chest is locked and will open in 1 minute.");
                return;
            }

            // Chest opened, remove effects
            ClearAllEffects();
            base.OnDoubleClick(from);
        }

        private void ClearAllEffects()
        {
            // Clear smoke effects
            foreach (Static smoke in m_SmokeEffects)
            {
                if (smoke != null && !smoke.Deleted)
                    smoke.Delete();
            }
            m_SmokeEffects.Clear();

            // Stop timers
            if (m_SmokeTimer != null)
            {
                m_SmokeTimer.Stop();
                m_SmokeTimer = null;
            }
        }

        public override void OnAfterDelete()
        {
            base.OnAfterDelete();
            ClearAllEffects();
            if (m_UnlockTimer != null)
            {
                m_UnlockTimer.Stop();
                m_UnlockTimer = null;
            }
        }

        private class UnlockTimer : Timer
        {
            private SmokingMetalChest m_Chest;

            public UnlockTimer(SmokingMetalChest chest) : base(TimeSpan.FromMinutes(1.0))
            {
                m_Chest = chest;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                try
                {
                    if (m_Chest != null && !m_Chest.Deleted && m_Chest.Map != null && m_Chest.Map != Map.Internal)
                    {
                        m_Chest.Locked = false;

                        // Notify nearby players
                        IPooledEnumerable eable = m_Chest.Map.GetMobilesInRange(m_Chest.Location, 8);
                        foreach (Mobile m in eable)
                        {
                            if (m != null && m.Player)
                                m.SendMessage("The chest unlocks with a click.");
                        }
                        eable.Free();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SmokingMetalChest UnlockTimer: {ex.Message}");
                }
                finally
                {
                    // Clean up the timer
                    m_Chest?.ClearAllEffects();
                }
            }
        }

        private class SmokeEffectTimer : Timer
        {
            private SmokingMetalChest m_Chest;

            public SmokeEffectTimer(SmokingMetalChest chest) : base(TimeSpan.FromSeconds(2.0), TimeSpan.FromSeconds(Utility.RandomMinMax(3, 6)))
            {
                m_Chest = chest;
                Priority = TimerPriority.FiveSeconds;
            }

            protected override void OnTick()
            {
                try
                {
                    if (m_Chest != null && !m_Chest.Deleted && m_Chest.Map != null && m_Chest.Map != Map.Internal)
                    {
                        m_Chest.CreateRandomSmokeEffect();
                    }
                    else
                    {
                        // Stop the timer if chest is invalid
                        Stop();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in SmokingMetalChest SmokeEffectTimer: {ex.Message}");
                    Stop();
                }
            }
        }

        public SmokingMetalChest(Serial serial) : base(serial)
        {
        }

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
