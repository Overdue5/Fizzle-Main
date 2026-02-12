using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Regions;
using Server.Commands;

namespace Server.Engines.WorldBoss
{

    public class TeleportToPedestalsCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("TeleportToPedestals", AccessLevel.GameMaster, new CommandEventHandler(TeleportToPedestals_OnCommand));
        }

        [Usage("TeleportToPedestals")]
        [Description("Teleports you to a random World Boss Pedestal.")]
        private static void TeleportToPedestals_OnCommand(CommandEventArgs e)
        {
            Mobile from = e.Mobile;

            // Get all active WorldBossPedestals
            List<WorldBossPedestal> pedestals = new List<WorldBossPedestal>();
            foreach (Item item in World.Items.Values)
            {
                if (item is WorldBossPedestal && !item.Deleted)
                {
                    pedestals.Add((WorldBossPedestal)item);
                }
            }

            if (pedestals.Count == 0)
            {
                from.SendMessage("No World Boss Pedestals found in the world.");
                return;
            }

            // Pick random pedestal
            WorldBossPedestal pedestal = pedestals[Utility.Random(pedestals.Count)];

            // Teleport to the pedestal location
            from.MoveToWorld(pedestal.Location, pedestal.Map);
            from.SendMessage($"Teleported to a World Boss Pedestal in {pedestal.GetDungeonName() ?? "an unknown location"}.");
        }
    }

    public class WorldBossPedestal : Item
    {
        private Timer m_SpawnTimer;
        private TimeSpan m_SpawnInterval;

        [CommandProperty(AccessLevel.GameMaster)]
        public TimeSpan SpawnInterval
        {
            get { return m_SpawnInterval; }
            set
            {
                m_SpawnInterval = value;
                InvalidateProperties();
            }
        }

        [Constructable]
        public WorldBossPedestal() : base(0xA2A) // Wooden stool item ID
        {
            Name = "World Boss Pedestal";
            Hue = 0; // Normal hue
            Movable = false; // Non-moveable
            Visible = false; // Make it invisible

            m_SpawnInterval = TimeSpan.FromMinutes(30); // Default 30 minutes

            StartSpawnTimer();
        }

        public WorldBossPedestal(Serial serial) : base(serial)
        {
        }

        public string GetDungeonName()
        {
            if (Map == null || Map == Map.Internal)
                return null;

            Region region = Region.Find(Location, Map);
            if (region is DungeonRegion dungeonRegion)
            {
                return dungeonRegion.Name;
            }

            return null;
        }

        private int CountPedestalsInDungeon(string dungeonName)
        {
            if (string.IsNullOrEmpty(dungeonName))
                return 0;

            int count = 0;
            foreach (Item item in World.Items.Values)
            {
                if (item is WorldBossPedestal && !item.Deleted)
                {
                    string itemDungeon = ((WorldBossPedestal)item).GetDungeonName();
                    if (itemDungeon != null && itemDungeon.ToLower() == dungeonName.ToLower())
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private void StartSpawnTimer()
        {
            if (m_SpawnTimer != null)
                m_SpawnTimer.Stop();

            // Random delay between 1 minute and SpawnInterval
            TimeSpan delay = TimeSpan.FromMinutes(Utility.RandomMinMax(1, (int)m_SpawnInterval.TotalMinutes));

            m_SpawnTimer = new SpawnTimer(this, delay);
            m_SpawnTimer.Start();
        }

        private void SpawnBoss()
        {
            if (Deleted || Map == null || Map == Map.Internal)
                return;

            string dungeonName = GetDungeonName();
            if (string.IsNullOrEmpty(dungeonName))
            {
                // Not in a dungeon, try again later
                StartSpawnTimer();
                return;
            }

            // Create a dummy mobile to trigger the spawn
            Mobile dummy = new Mobile();
            dummy.Location = Location;
            dummy.Map = Map;

            try
            {
                // Spawn the boss at this pedestal location
                if (WorldBossEvent.SummonWorldBossAtLocation(Location, Map))
                {
                    // Success, restart timer for next spawn
                    StartSpawnTimer();
                }
                else
                {
                    // Failed, try again later
                    StartSpawnTimer();
                }
            }
            catch
            {
                // Failed, try again later
                StartSpawnTimer();
            }
            finally
            {
                // Clean up the dummy mobile
                if (!dummy.Deleted)
                    dummy.Delete();
            }
        }

        public override void OnSingleClick(Mobile from)
        {
            base.OnSingleClick(from);

            string dungeonName = GetDungeonName();
            if (!string.IsNullOrEmpty(dungeonName))
            {
                int count = CountPedestalsInDungeon(dungeonName);
                LabelTo(from, $"There are {count} boss spawn{(count != 1 ? "s" : "")} for dungeon {dungeonName}.");
            }
            else
            {
                LabelTo(from, "Not placed in a dungeon.");
            }
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this, 3))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            string dungeonName = GetDungeonName();
            if (!string.IsNullOrEmpty(dungeonName))
            {
                int count = CountPedestalsInDungeon(dungeonName);
                from.SendMessage($"There are {count} boss spawn{(count != 1 ? "s" : "")} for dungeon {dungeonName}.");
            }
            else
            {
                from.SendMessage("This pedestal is not placed in a dungeon.");
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version

            writer.Write(m_SpawnInterval);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();

            m_SpawnInterval = reader.ReadTimeSpan();

            StartSpawnTimer();
        }

        public override void OnDelete()
        {
            if (m_SpawnTimer != null)
            {
                m_SpawnTimer.Stop();
                m_SpawnTimer = null;
            }

            base.OnDelete();
        }

        private class SpawnTimer : Timer
        {
            private readonly WorldBossPedestal m_Pedestal;

            public SpawnTimer(WorldBossPedestal pedestal, TimeSpan delay) : base(delay)
            {
                m_Pedestal = pedestal;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                m_Pedestal.SpawnBoss();
            }
        }
    }
}
