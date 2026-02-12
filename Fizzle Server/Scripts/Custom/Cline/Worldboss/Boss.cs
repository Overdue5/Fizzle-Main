using System;
using Server;
using Server.Items;
using Server.Engines.WorldBoss;
using Server.Network;

namespace Server.Mobiles
{
    public class Boss : BaseWorldBoss
    {
        [Constructable]
        public Boss() : base("Boss", 400, 0) // Humanoid body, no sound
        {
            // Bright Yellow name
            NameHue = 0x35; // Bright Yellow name color

            // No title - just overhead [Dungeon Boss] display

            // Enhanced stats for a proper boss
            SetStr(1000);
            SetDex(100);
            SetInt(100);

            SetHits(5000);
            SetMana(1000);

            SetDamage(25, 35);

            SetDamageType(ResistanceType.Physical, 100);

            SetResistance(ResistanceType.Physical, 50);
            SetResistance(ResistanceType.Fire, 50);
            SetResistance(ResistanceType.Cold, 50);
            SetResistance(ResistanceType.Poison, 50);
            SetResistance(ResistanceType.Energy, 50);

            SetSkill(SkillName.Anatomy, 100.0);
            SetSkill(SkillName.MagicResist, 100.0);
            SetSkill(SkillName.Tactics, 100.0);
            SetSkill(SkillName.Wrestling, 100.0);

            Fame = 0; // No fame to avoid automatic titles like "Lord"
            Karma = -50000;

            VirtualArmor = 60;

            // Equip badass armor and weapons
            EquipBadassGear();
        }

        public Boss(Serial serial)
            : base(serial)
        {
        }

        public override void OnDeath(Container c)
        {
            // Store death location
            Point3D deathLoc = Location;
            Map deathMap = Map;

            // Call base OnDeath to handle normal death processing
            base.OnDeath(c);

            // Start the dramatic death sequence
            if (deathMap != null && deathMap != Map.Internal)
            {
                // Delay 1: Fizzle effects at feet (2 seconds after death)
                Timer.DelayCall(TimeSpan.FromSeconds(2.0), () =>
                {
                    if (deathMap != null)
                    {
                        // Fizzle effects at death location
                        Effects.SendLocationEffect(deathLoc, deathMap, 0x3735, 20, 10); // Sparkle effect
                        Effects.SendLocationEffect(deathLoc, deathMap, 0x374A, 20, 10); // Another fizzle effect
                        Effects.PlaySound(deathLoc, deathMap, 0x5C); // Magic sound
                    }
                });

                // Delay 2: Summon moongate (4 seconds after death)
                Timer.DelayCall(TimeSpan.FromSeconds(4.0), () =>
                {
                    if (deathMap != null)
                    {
                        try
                        {
                            // Create moongate at death location
                            Moongate moongate = new Moongate();
                            moongate.Target = new Point3D(1, 1, 0); // Dummy target
                            moongate.TargetMap = Map.Internal; // Will delete immediately
                            moongate.MoveToWorld(deathLoc, deathMap);

                            // Portal effects on moongate
                            Effects.SendLocationEffect(deathLoc, deathMap, 0x3728, 20, 10); // Portal effect
                            Effects.PlaySound(deathLoc, deathMap, 0x1FE); // Portal sound

                            // Delay 3: Spawn NPC walking out of moongate (2 seconds after moongate appears)
                            Timer.DelayCall(TimeSpan.FromSeconds(2.0), () =>
                            {
                                try
                                {
                                    WorldBossRewardNPC rewardNPC = new WorldBossRewardNPC();

                                    // Spawn NPC directly on the moongate location
                                    Point3D npcSpawnLoc = deathLoc;
                                    rewardNPC.MoveToWorld(npcSpawnLoc, deathMap);

                                    // Make NPC face toward players and do entrance animation
                                    rewardNPC.Animate(17, 5, 1, true, false, 0); // Spell casting animation

                                    // Additional entrance effects
                                    Effects.SendLocationEffect(npcSpawnLoc, deathMap, 0x373A, 20, 10, 0x835, 0); // Yellow sparkles

                                    // Recall sound when NPC is summoned
                                    Effects.PlaySound(npcSpawnLoc, deathMap, 0x1F8); // Recall sound

                                    Console.WriteLine($"World Boss reward NPC spawned at {npcSpawnLoc} after dramatic entrance");

                                    // Delay 4: Delete the moongate after NPC has arrived (3 seconds after NPC spawns)
                                    Timer.DelayCall(TimeSpan.FromSeconds(3.0), () =>
                                    {
                                        if (moongate != null && !moongate.Deleted)
                                        {
                                            moongate.Delete();
                                            Console.WriteLine("Moongate deleted after NPC entrance");
                                        }
                                    });
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error spawning World Boss reward NPC: {ex.Message}");
                                }
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error creating moongate: {ex.Message}");
                        }
                    }
                });
            }
        }

        private void EquipBadassGear()
        {
            // Equip badass armor and weapons for the boss
            // Dark/evil themed colors

            // Armor - full plate set
            AddItem(new PlateChest()); // Chest plate
            AddItem(new PlateArms());  // Arm plates
            AddItem(new PlateLegs());  // Leg plates
            AddItem(new PlateGloves()); // Gloves
            AddItem(new PlateGorget()); // Gorget

            // Helmet
            AddItem(new NorseHelm()); // Or PlateHelm, NorseHelm looks more badass

            // Weapon - something intimidating
            AddItem(new Halberd()); // Large polearm looks badass

            // Shield for extra defense
            AddItem(new MetalKiteShield());

            // Dark color scheme for evil boss look
            // Note: Individual items would need Hue set, but for now they'll be default
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            // Add [Dungeon Boss] in red to properties (similar to how blessed items show)
            list.Add("[Dungeon Boss]"); // This will appear in red as a custom property
        }

        public override void GenerateLoot()
        {
            // Simple loot for testing
            AddLoot(LootPack.Rich);
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
