using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;
using Server.Spells;

namespace Server.Engines.WorldBoss
{
    public class WorldBossRewardNPC : BaseCreature
    {
        private Timer m_SparkleTimer;
        private Timer m_RewardTimer;
        private Timer m_MessageTimer;
        private Timer m_WarningTimer;
        private Timer m_DepartureTimer;
        private bool m_RewardsGiven;
#pragma warning disable CS0414 // The field is assigned but its value is never used
		private bool m_GateOpened;
#pragma warning restore CS0414
        private bool m_IsLeaving;
        private int m_MessageIndex;
        private Container m_RewardBackpack;
        private Item m_RewardTable;
        private DateTime m_RewardsGivenTime;

        [Constructable]
        public WorldBossRewardNPC()
            : base(AIType.AI_Vendor, FightMode.None, 10, 1, 0.2, 0.4)
        {
            Name = "Mystical Herald";
            Title = "<basefont color=#FF0000>[Boss Conqueror]</basefont>"; // Red [Boss Conqueror] above name
            Body = 400; // Humanoid body
            NameHue = 0x35; // Bright Yellow name
            Hue = 0; // Normal/default hue

            // Can't walk or take damage
            CantWalk = true;
            Blessed = true;

            // Full gear setup
            EquipFullGear();

            // Start sparkle effects
            m_SparkleTimer = new SparkleEffectTimer(this);
            m_SparkleTimer.Start();

            // Start reward timer (1 minute)
            m_RewardTimer = new RewardTimer(this);
            m_RewardTimer.Start();

            // Start message timer (10 seconds)
            m_MessageTimer = new MessageTimer(this);
            m_MessageTimer.Start();

            m_RewardsGiven = false;
            m_MessageIndex = 0;

            // Initial message
            Timer.DelayCall(TimeSpan.FromSeconds(2.0), () =>
            {
                if (!Deleted)
                {
                    PublicOverheadMessage(MessageType.Regular, 0x35, true, "You have defeated the evil! Wait here for 1 minute and I will give thee a prize!");
                }
            });
        }

        private void EquipFullGear()
        {
            // Give the NPC full magical gear
            AddItem(new Robe(Utility.RandomBrightHue()));
            AddItem(new WizardsHat(Utility.RandomBrightHue()));
            AddItem(new Sandals(Utility.RandomBrightHue()));
            AddItem(new GoldBracelet());
            AddItem(new GoldNecklace());
            AddItem(new GoldRing());

            // Add a staff
            AddItem(new BlackStaff());
        }

        public override bool CanBeDamaged()
        {
            return false; // Can't take damage
        }

        public override void OnThink()
        {
            base.OnThink();

            // Face the closest player
            FaceClosestPlayer();
        }

        private void FaceClosestPlayer()
        {
            // Don't face players if we're leaving (walking to the gate)
            if (Deleted || Map == null || m_IsLeaving)
                return;

            try
            {
                Mobile closestPlayer = null;
                double closestDistance = double.MaxValue;

                // Find the closest player within 10 tiles
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 10);
                foreach (Mobile m in eable)
                {
                    if (m.Player && m != this)
                    {
                        double distance = GetDistanceToSqrt(m);
                        if (distance < closestDistance)
                        {
                            closestDistance = distance;
                            closestPlayer = m;
                        }
                    }
                }
                eable.Free();

                // Face the closest player
                if (closestPlayer != null)
                {
                    Direction = GetDirectionTo(closestPlayer);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in FaceClosestPlayer: {ex.Message}");
            }
        }

        private void CreateSparkleEffect()
        {
            if (Deleted || Map == null || Map == Map.Internal)
                return;

            try
            {
                // Create yellow sparkles randomly around the NPC
                int offsetX = Utility.RandomMinMax(-3, 3);
                int offsetY = Utility.RandomMinMax(-3, 3);
                int offsetZ = Utility.RandomMinMax(5, 15);

                Point3D sparkleLoc = new Point3D(X + offsetX, Y + offsetY, Z + offsetZ);

                // Yellow sparkle effect
                Effects.SendLocationEffect(sparkleLoc, Map, 0x373A, 20, 10, 0x835, 0); // Yellow sparkles
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating sparkle effect: {ex.Message}");
            }
        }

        private void SetupRewards()
        {
            if (m_RewardsGiven || Deleted)
                return;

            m_RewardsGiven = true;
            m_RewardsGivenTime = DateTime.UtcNow;

            try
            {
                // Create reward backpack
                m_RewardBackpack = new Backpack();
                m_RewardBackpack.Name = "World Boss Rewards";

                // Get all nearby players (within 10 tiles)
                IPooledEnumerable eable = Map.GetMobilesInRange(Location, 10);
                foreach (Mobile m in eable)
                {
                    if (m is PlayerMobile player && player.InRange(this, 10))
                    {
                        // Give rewards to each player
                        AddRewardToBackpack(player);
                    }
                }
                eable.Free();

                // Make NPC face south
                Direction = Direction.South;

                // Spawn reward table directly in front of NPC (south)
                Point3D tableLocation = new Point3D(X, Y + 2, Z); // 2 tiles south

                // Check if the location is valid, if not try 1 tile south
                if (!Map.CanSpawnMobile(tableLocation))
                {
                    tableLocation = new Point3D(X, Y + 1, Z); // 1 tile south
                }

                // If still not valid, try southeast/east positions
                if (!Map.CanSpawnMobile(tableLocation))
                {
                    tableLocation = new Point3D(X + 1, Y + 1, Z); // southeast
                }

                if (!Map.CanSpawnMobile(tableLocation))
                {
                    tableLocation = new Point3D(X + 1, Y + 2, Z); // 2 tiles southeast
                }

                // Create the reward table
                m_RewardTable = new RewardTable();
                m_RewardTable.Name = "Reward Table";
                m_RewardTable.MoveToWorld(tableLocation, Map);

                // Place the backpack on top of the table (higher Z)
                if (m_RewardBackpack != null)
                {
                    Point3D backpackLocation = new Point3D(tableLocation.X, tableLocation.Y, tableLocation.Z + 10);
                    m_RewardBackpack.MoveToWorld(backpackLocation, Map);
                    m_RewardBackpack.Movable = true; // Make backpack movable so players can pick it up
                }

                // Add cool summoning effects
                Effects.SendLocationEffect(tableLocation, Map, 0x3728, 20, 10); // Portal effect
                Effects.SendLocationEffect(tableLocation, Map, 0x373A, 20, 10, 0x835, 0); // Yellow sparkles
                Effects.PlaySound(tableLocation, Map, 0x1FE); // Portal sound

                // Start warning timer (30 seconds before final departure)
                if (m_WarningTimer != null)
                    m_WarningTimer.Stop();
                m_WarningTimer = new WarningTimer(this);
                m_WarningTimer.Start();

                // Start departure timer (60 seconds after rewards given)
                if (m_DepartureTimer != null)
                    m_DepartureTimer.Stop();
                m_DepartureTimer = new DepartureTimer(this);
                m_DepartureTimer.Start();

                PublicOverheadMessage(MessageType.Regular, 0x35, true, "Behold! The reward table appears beside me!");
                PublicOverheadMessage(MessageType.Regular, 0x35, true, "Double-click the backpack on the table to claim your prizes!");
                PublicOverheadMessage(MessageType.Regular, 0x35, true, "You have 1 minute to take your rewards before I leave!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SetupRewards: {ex.Message}");
            }
        }

        private void GiveRewardsAndDisappear()
        {
            if (Deleted)
                return;

            try
            {
                // Check if backpack is empty
                bool hasItems = false;
                if (m_RewardBackpack != null && !m_RewardBackpack.Deleted)
                {
                    foreach (Item item in m_RewardBackpack.Items)
                    {
                        if (!item.Deleted)
                        {
                            hasItems = true;
                            break;
                        }
                    }
                }

                if (hasItems)
                {
                    PublicOverheadMessage(MessageType.Regular, 0x21, true, "I still have rewards to give you! Take them quickly!");
                    PublicOverheadMessage(MessageType.Regular, 0x21, true, "You have 30 seconds remaining!");
                    return; // Don't leave yet
                }

                // No items left, time to leave
                ForceDeparture();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GiveRewardsAndDisappear: {ex.Message}");
                if (!Deleted)
                {
                    Delete();
                }
            }
        }

        private void ForceDeparture()
        {
            if (Deleted)
                return;

            try
            {
                // Time to leave - force cleanup
                m_GateOpened = true;
                PublicOverheadMessage(MessageType.Regular, 0x35, true, "Time is up! The rewards are leaving!");
                PublicOverheadMessage(MessageType.Regular, 0x35, true, "All rewards have been claimed. Farewell, brave heroes!");

                // NPC hand effect before summoning gate
                Animate(17, 5, 1, true, false, 0); // Spell casting animation
                Effects.SendLocationEffect(Location, Map, 0x375A, 20, 10); // Magic effect around NPC
                Effects.PlaySound(Location, Map, 0x1EB); // Magic casting sound

                // Clean up the reward table and backpack
                if (m_RewardTable != null && !m_RewardTable.Deleted)
                {
                    m_RewardTable.Delete();
                    m_RewardTable = null;
                }

                if (m_RewardBackpack != null && !m_RewardBackpack.Deleted)
                {
                    m_RewardBackpack.Delete();
                    m_RewardBackpack = null;
                }

                // Open moongate 5 tiles away (try multiple directions to find valid spot)
                Point3D gateLocation = Location;
                bool foundGateSpot = false;

                // Try different directions and distances
                Direction[] directions = { Direction.North, Direction.South, Direction.East, Direction.West };
                foreach (Direction dir in directions)
                {
                    for (int distance = 4; distance <= 6; distance++)
                    {
                        Point3D testLocation = Location;
                        switch (dir)
                        {
                            case Direction.North: testLocation.Y -= distance; break;
                            case Direction.South: testLocation.Y += distance; break;
                            case Direction.East: testLocation.X += distance; break;
                            case Direction.West: testLocation.X -= distance; break;
                        }

                        if (Map.CanSpawnMobile(testLocation))
                        {
                            gateLocation = testLocation;
                            foundGateSpot = true;
                            break;
                        }
                    }
                    if (foundGateSpot) break;
                }

                // If no valid location found, use a default far location
                if (!foundGateSpot)
                {
                    gateLocation = new Point3D(X, Y - 5, Z);
                }

                Moongate moongate = new Moongate();
                moongate.Target = new Point3D(1, 1, 0); // Dummy target, will delete anyway
                moongate.TargetMap = Map.Internal; // Will delete immediately
                moongate.MoveToWorld(gateLocation, Map);

                // Set leaving flag to stop facing players
                m_IsLeaving = true;

                // Temporarily allow walking
                CantWalk = false;

                // Walk to the moongate
                StartWalkingToGate(moongate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ForceDeparture: {ex.Message}");
                if (!Deleted)
                {
                    Delete();
                }
            }
        }

        private void StartWalkingToGate(Moongate moongate)
        {
            if (Deleted || moongate == null || moongate.Deleted)
                return;

            // Calculate the number of steps needed to reach the gate
            int distance = (int)Math.Sqrt(GetDistanceToSqrt(moongate));
            int maxSteps = Math.Min(distance + 2, 15); // Allow more steps to ensure reaching the gate

            // Walking messages
            string[] walkingMessages = {
                "*walks slowly towards the gate*",
                "Farewell, brave heroes...",
                "*continues walking*",
                "May the rewards serve you well...",
                "*approaches the gate*"
            };

            // Walk step by step towards the gate (slower pace)
            for (int step = 0; step < maxSteps; step++)
            {
                int messageIndex = step % walkingMessages.Length;
                Timer.DelayCall(TimeSpan.FromSeconds(step * 1.2), () => // Slower: 1.2 seconds per step
                {
                    if (!Deleted && moongate != null && !moongate.Deleted)
                    {
                        // Check if we're close enough to the gate to enter it
                        if (GetDistanceToSqrt(moongate) <= 1)
                        {
                            // We've reached the gate - enter it
                            PublicOverheadMessage(MessageType.Regular, 0x35, true, "*steps into the gate*");

                            // Create dramatic portal entry effect
                            Effects.SendLocationEffect(Location, Map, 0x3728, 20, 10); // Portal effect
                            Effects.PlaySound(Location, Map, 0x1FE); // Portal sound

                            // Delete the moongate
                            if (moongate != null && !moongate.Deleted)
                                moongate.Delete();

                            // Delete the NPC after a brief delay
                            Timer.DelayCall(TimeSpan.FromSeconds(1.0), () =>
                            {
                                if (!Deleted)
                                    Delete();
                            });
                            return;
                        }

                        // Move towards the gate
                        Direction dir = GetDirectionTo(moongate.Location);
                        if (Move(dir))
                        {
                            // Small sparkle effect on each step
                            Effects.SendLocationEffect(Location, Map, 0x3735, 10, 10);

                            // Occasional walking message
                            if (step % 3 == 0) // Show messages throughout the walk
                            {
                                PublicOverheadMessage(MessageType.Regular, 0x3B2, true, walkingMessages[messageIndex]);
                            }
                        }
                    }
                });
            }

            // Failsafe: If we haven't reached the gate after all steps, force entry
            Timer.DelayCall(TimeSpan.FromSeconds(maxSteps * 1.2 + 2.0), () =>
            {
                if (!Deleted && moongate != null && !moongate.Deleted)
                {
                    PublicOverheadMessage(MessageType.Regular, 0x35, true, "*steps into the gate*");

                    // Move to gate location if not already there
                    if (GetDistanceToSqrt(moongate) > 1)
                    {
                        MoveToWorld(moongate.Location, moongate.Map);
                    }

                    // Create dramatic portal entry effect
                    Effects.SendLocationEffect(Location, Map, 0x3728, 20, 10); // Portal effect
                    Effects.PlaySound(Location, Map, 0x1FE); // Portal sound

                    // Delete the moongate
                    if (moongate != null && !moongate.Deleted)
                        moongate.Delete();

                    // Delete the NPC after a brief delay
                    Timer.DelayCall(TimeSpan.FromSeconds(1.0), () =>
                    {
                        if (!Deleted)
                            Delete();
                    });
                }
            });
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this, 3))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            if (m_RewardsGiven)
            {
                // Calculate time remaining (90 seconds total from rewards given)
                TimeSpan elapsed = DateTime.UtcNow - m_RewardsGivenTime;
                int secondsRemaining = Math.Max(0, 90 - (int)elapsed.TotalSeconds);
                int minutesRemaining = secondsRemaining / 60;
                int remainingSeconds = secondsRemaining % 60;

                if (secondsRemaining > 60)
                {
                    from.SendMessage($"Time remaining: {minutesRemaining} minute{(minutesRemaining != 1 ? "s" : "")} {remainingSeconds} second{(remainingSeconds != 1 ? "s" : "")}!");
                    from.SendMessage("The reward table beside me contains your prizes!");
                }
                else if (secondsRemaining > 30)
                {
                    from.SendMessage($"Time remaining: {secondsRemaining} seconds!");
                    from.SendMessage("Hurry! Double-click the backpack on the reward table!");
                }
                else if (secondsRemaining > 0)
                {
                    from.SendMessage($"WARNING: Only {secondsRemaining} seconds left to claim rewards!");
                    from.SendMessage("The reward table will vanish soon!");
                }
                else
                {
                    from.SendMessage("Time is up! The rewards are leaving!");
                    from.SendMessage("The table and remaining rewards will disappear!");
                }
            }
            else
            {
                from.SendMessage("The rewards are not ready yet. Please wait.");
            }
        }

        private void AddRewardToBackpack(PlayerMobile player)
        {
            try
            {
                // Give a random valuable reward
                Item reward = null;

                switch (Utility.Random(10))
                {
                    case 0: reward = new Aegis(); break;
                    case 1: reward = new BladeOfInsanity(); break;
                    case 2: reward = new Frostbringer(); break;
                    case 3: reward = new StaffOfTheMagi(); break;
                    case 4: reward = new DivineCountenance(); break;
                    case 5: reward = new BagOfReagents(100); break;
                    case 6: reward = new Gold(5000); break;
                    case 7: reward = new SpellScroll(678, 0x1F6D); break; // Resurrection scroll
                    case 8: reward = new Bandage(50); break;
                    case 9: reward = new GreaterHealPotion(); break;
                }

                if (reward != null && m_RewardBackpack != null)
                {
                    reward.Movable = true; // Ensure the reward item is movable
                    m_RewardBackpack.AddItem(reward);
                    Console.WriteLine($"Added {reward.Name} to reward backpack for {player.Name}");
                }

                // Additional gold reward
                int goldAmount = Utility.RandomMinMax(1000, 3000);
                Gold gold = new Gold(goldAmount);
                if (gold != null && m_RewardBackpack != null)
                {
                    gold.Movable = true; // Ensure the gold is movable
                    m_RewardBackpack.AddItem(gold);
                    Console.WriteLine($"Added {goldAmount} gold to reward backpack for {player.Name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding reward to backpack for player {player.Name}: {ex.Message}");
            }
        }

        public override void OnDelete()
        {
            base.OnDelete();

            // Clean up timers
            if (m_SparkleTimer != null)
            {
                m_SparkleTimer.Stop();
                m_SparkleTimer = null;
            }

            if (m_RewardTimer != null)
            {
                m_RewardTimer.Stop();
                m_RewardTimer = null;
            }

            if (m_MessageTimer != null)
            {
                m_MessageTimer.Stop();
                m_MessageTimer = null;
            }
        }

        public WorldBossRewardNPC(Serial serial)
            : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
            writer.Write(m_RewardsGiven);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_RewardsGiven = reader.ReadBool();

            // Restart timers if not rewards given yet
            if (!m_RewardsGiven)
            {
                m_SparkleTimer = new SparkleEffectTimer(this);
                m_SparkleTimer.Start();

                m_RewardTimer = new RewardTimer(this);
                m_RewardTimer.Start();
            }
        }

        private class SparkleEffectTimer : Timer
        {
            private WorldBossRewardNPC m_NPC;

            public SparkleEffectTimer(WorldBossRewardNPC npc)
                : base(TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(Utility.RandomMinMax(2, 4)))
            {
                m_NPC = npc;
                Priority = TimerPriority.FiveSeconds;
            }

            protected override void OnTick()
            {
                if (m_NPC != null && !m_NPC.Deleted)
                {
                    m_NPC.CreateSparkleEffect();
                }
                else
                {
                    Stop();
                }
            }
        }

        private class MessageTimer : Timer
        {
            private WorldBossRewardNPC m_NPC;

            public MessageTimer(WorldBossRewardNPC npc)
                : base(TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.0))
            {
                m_NPC = npc;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                if (m_NPC != null && !m_NPC.Deleted && !m_NPC.m_RewardsGiven)
                {
                    string[] messages = new string[]
                    {
                        "The forces of darkness have been vanquished!",
                        "Your bravery shines like a beacon!",
                        "The world is safer thanks to your valor!",
                        "Wait patiently, heroes...",
                        "The prize approaches..."
                    };

                    // Cycle through messages
                    if (m_NPC.m_MessageIndex >= messages.Length)
                        m_NPC.m_MessageIndex = 0;

                    m_NPC.PublicOverheadMessage(MessageType.Regular, 0x3B2, true, messages[m_NPC.m_MessageIndex]);
                    m_NPC.m_MessageIndex++;
                }
                else
                {
                    Stop();
                }
            }
        }

        private class WarningTimer : Timer
        {
            private WorldBossRewardNPC m_NPC;

            public WarningTimer(WorldBossRewardNPC npc)
                : base(TimeSpan.FromSeconds(30.0))
            {
                m_NPC = npc;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                if (m_NPC != null && !m_NPC.Deleted && m_NPC.m_RewardsGiven)
                {
                    // Silent warning - no message displayed
                }
            }
        }

        private class RewardTimer : Timer
        {
            private WorldBossRewardNPC m_NPC;

            public RewardTimer(WorldBossRewardNPC npc)
                : base(TimeSpan.FromMinutes(1.0))
            {
                m_NPC = npc;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                if (m_NPC != null && !m_NPC.Deleted)
                {
                    m_NPC.SetupRewards();
                }
            }
        }

        private class DepartureTimer : Timer
        {
            private WorldBossRewardNPC m_NPC;
            private int m_Attempts;
            private DateTime m_StartTime;

            public DepartureTimer(WorldBossRewardNPC npc)
                : base(TimeSpan.FromSeconds(30.0), TimeSpan.FromSeconds(10.0)) // Initial 30 seconds, then every 10 seconds
            {
                m_NPC = npc;
                m_Attempts = 0;
                m_StartTime = DateTime.UtcNow;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                if (m_NPC != null && !m_NPC.Deleted && m_NPC.m_RewardsGiven)
                {
                    m_Attempts++;
                    TimeSpan elapsed = DateTime.UtcNow - m_StartTime;

                    // Force departure after 3 attempts (50 seconds) or 90 seconds total elapsed
                    // or if no backpack/table exists anymore
                    bool forceLeave = m_Attempts >= 3 ||
                                     elapsed.TotalSeconds >= 90 ||
                                     m_NPC.m_RewardBackpack == null || m_NPC.m_RewardBackpack.Deleted ||
                                     m_NPC.m_RewardTable == null || m_NPC.m_RewardTable.Deleted;

                    if (forceLeave)
                    {
                        Console.WriteLine($"WorldBoss NPC forcing departure - Attempts: {m_Attempts}, Elapsed: {elapsed.TotalSeconds}s");
                        // Force departure - clean up and leave
                        m_NPC.ForceDeparture();
                        Stop();
                    }
                    else
                    {
                        // Try normal departure
                        m_NPC.GiveRewardsAndDisappear();
                    }
                }
                else
                {
                    Stop();
                }
            }
        }
    }

    // Reward Table Item
    [Furniture]
    public class RewardTable : Item
    {
        [Constructable]
        public RewardTable() : base(0x118F)
        {
            Weight = 1.0;
            Movable = false; // Make table not movable
        }

        public RewardTable(Serial serial) : base(serial)
        {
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
