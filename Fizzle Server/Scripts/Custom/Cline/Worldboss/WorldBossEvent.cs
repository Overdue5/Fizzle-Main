using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Regions;

namespace Server.Engines.WorldBoss
{
    public class WorldBossEvent
    {
        private static List<DungeonInfo> m_Dungeons;
        private static Server.Mobiles.BaseWorldBoss m_ActiveBoss;
        private static Timer m_RespawnTimer;

        public static void Initialize()
        {
            // Initialize Dungeon Mount System
            // Server.Cline.DungeonMountSystem.Initialize(); // Disabled for now

            m_Dungeons = new List<DungeonInfo>();

            // Populate dungeons from regions
            foreach (Region region in Region.Regions)
            {
                if (region is DungeonRegion dungeon && dungeon.Map != null && dungeon.Area.Length > 0)
                {
                    Rectangle3D area3D = dungeon.Area[0];
                    Rectangle2D area2D = new Rectangle2D(area3D.Start, area3D.End);
                    m_Dungeons.Add(new DungeonInfo(dungeon.Name, dungeon.Map, area2D));
                }
            }

            // Add manual dungeons if needed (fallback)
            if (m_Dungeons.Count == 0)
            {
                // Hardcoded major dungeons
                m_Dungeons.Add(new DungeonInfo("Covetous", Map.Felucca, new Rectangle2D(5376, 1793, 201, 255)));
                m_Dungeons.Add(new DungeonInfo("Despise", Map.Felucca, new Rectangle2D(5377, 516, 254, 506)));
                m_Dungeons.Add(new DungeonInfo("Destard", Map.Felucca, new Rectangle2D(5120, 770, 251, 258)));
                m_Dungeons.Add(new DungeonInfo("Hythloth", Map.Felucca, new Rectangle2D(5898, 2, 238, 244)));
                m_Dungeons.Add(new DungeonInfo("Shame", Map.Felucca, new Rectangle2D(5377, 2, 257, 260)));
                // m_Dungeons.Add(new DungeonInfo("Wrong", Map.Felucca, new Rectangle2D(5633, 511, 253, 510))); // Commented out as requested
            }
        }

        public static void OnBossDeath(Server.Mobiles.BaseWorldBoss boss)
        {
            if (m_ActiveBoss == boss)
            {
                m_ActiveBoss = null;

                // Schedule respawn after 30 minutes
                if (m_RespawnTimer != null)
                    m_RespawnTimer.Stop();

                m_RespawnTimer = new RespawnTimer();
                m_RespawnTimer.Start();
            }
        }

        public static void SummonWorldBoss(Mobile from)
        {
            // Check if a boss is already active
            if (m_ActiveBoss != null && !m_ActiveBoss.Deleted)
            {
                from.SendMessage("A World Boss is already active! Defeat it first before summoning another.");
                return;
            }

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
                from.SendMessage("No World Boss Pedestals found. Place some pedestals first.");
                return;
            }

            // Pick random pedestal
            WorldBossPedestal pedestal = pedestals[Utility.Random(pedestals.Count)];

            // Spawn the boss at the pedestal location
            if (SummonWorldBossAtLocation(pedestal.Location, pedestal.Map, pedestal.GetDungeonName()))
            {
                string dungeonName = pedestal.GetDungeonName() ?? "an unknown location";
                from.SendMessage($"World Boss spawned at pedestal in {dungeonName}");
            }
            else
            {
                from.SendMessage("Could not spawn World Boss at the selected pedestal location.");
            }
        }

        public static bool SummonWorldBossAtLocation(Point3D location, Map map, string dungeonName = null)
        {
            // Check if a boss is already active
            if (m_ActiveBoss != null && !m_ActiveBoss.Deleted)
            {
                return false;
            }

            // Check if the location is valid
            if (!map.CanSpawnMobile(location))
            {
                return false;
            }

            // Spawn the boss - use simple test boss
            Server.Mobiles.BaseWorldBoss boss = CreateRandomBoss();
            boss.DungeonName = dungeonName;
            boss.MoveToWorld(location, map);
            m_ActiveBoss = boss;

            // Broadcast with location
            string locationText = string.IsNullOrEmpty(dungeonName) ? "a dungeon" : dungeonName;
            World.Broadcast(0x35, true, $"A Boss has spawned in {locationText}!");

            return true;
        }

        public static void StopWorldBossEvent(Mobile from)
        {
            if (m_ActiveBoss == null || m_ActiveBoss.Deleted)
            {
                from.SendMessage("No active World Boss event to stop.");
                return;
            }

            // Kill the boss
            m_ActiveBoss.Kill();

            // Clear the active boss reference
            m_ActiveBoss = null;

            // Stop the respawn timer if it's running
            if (m_RespawnTimer != null)
            {
                m_RespawnTimer.Stop();
                m_RespawnTimer = null;
            }

            // Broadcast the event cancellation
            World.Broadcast(0x35, true, "The World Boss event has been forcibly stopped by an administrator!");

            from.SendMessage("World Boss event stopped successfully.");
        }

        public static void TeleportToWorldBoss(Mobile from)
        {
            if (m_ActiveBoss == null || m_ActiveBoss.Deleted)
            {
                from.SendMessage("No active World Boss to teleport to.");
                return;
            }

            // Teleport the player to the boss
            from.MoveToWorld(m_ActiveBoss.Location, m_ActiveBoss.Map);
            from.SendMessage($"Teleported to the World Boss: {m_ActiveBoss.Name}");
        }

        private static Server.Mobiles.BaseWorldBoss CreateRandomBoss()
        {
            // Use the proper boss
            return new Boss();
        }

        private static void SendDiscordWebhook(string message)
        {
            try
            {
                string webhookUrl = "https://discord.com/api/webhooks/1444708125801320530/JXqDQiVgDSvtbd2m8n6ms4gNcLOtpyyfgWcCiDvsqN3mEe1PekyCGCO6s5GLDGll76Af";

                if (string.IsNullOrEmpty(webhookUrl))
                    return;

                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string payload = $"{{\"content\": \"{message}\"}}";
                    client.UploadString(webhookUrl, "POST", payload);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending Discord webhook: {ex.Message}");
            }
        }

        public static void SendDeathDiscordWebhook(string message)
        {
            try
            {
                string webhookUrl = "https://discord.com/api/webhooks/1445474744097964144/dXSDbMSX3SHJ3Tlc9oO_o1VGRaG5ydMqksyKz8UlYgdphz0tO1txDqDO-SCkd9adsvve";

                if (string.IsNullOrEmpty(webhookUrl))
                    return;

                using (WebClient client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string payload = $"{{\"content\": \"{message}\"}}";
                    client.UploadString(webhookUrl, "POST", payload);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending death Discord webhook: {ex.Message}");
            }
        }

        private static Point3D GetValidSpawnLocation(DungeonInfo dungeon)
        {
            Map map = dungeon.Map;
            Rectangle2D area = dungeon.Area;

            for (int attempts = 0; attempts < 50; attempts++)
            {
                int x = Utility.Random(area.X, area.Width);
                int y = Utility.Random(area.Y, area.Height);
                int z = map.GetAverageZ(x, y);

                Point3D loc = new Point3D(x, y, z);

                if (map.CanSpawnMobile(loc))
                {
                    return loc;
                }
            }

            return Point3D.Zero;
        }

        private class DungeonInfo
        {
            public string Name { get; }
            public Map Map { get; }
            public Rectangle2D Area { get; }

            public DungeonInfo(string name, Map map, Rectangle2D area)
            {
                Name = name;
                Map = map;
                Area = area;
            }
        }

        private class RespawnTimer : Timer
        {
            public RespawnTimer() : base(TimeSpan.FromHours(6.0))
            {
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                // Auto-spawn a new boss after 6 hours
                if (m_ActiveBoss == null || m_ActiveBoss.Deleted)
                {
                    // Get all active WorldBossPedestals
                    List<WorldBossPedestal> pedestals = new List<WorldBossPedestal>();
                    foreach (Item item in World.Items.Values)
                    {
                        if (item is WorldBossPedestal && !item.Deleted)
                        {
                            pedestals.Add((WorldBossPedestal)item);
                        }
                    }

                    if (pedestals.Count > 0)
                    {
                        // Pick random pedestal
                        WorldBossPedestal pedestal = pedestals[Utility.Random(pedestals.Count)];
                        string dungeonName = pedestal.GetDungeonName() ?? "an unknown dungeon";

                        // Spawn the boss at the pedestal location
                        if (SummonWorldBossAtLocation(pedestal.Location, pedestal.Map, dungeonName))
                        {
                            // Random broadcast messages
                            string[] broadcastMessages = new string[]
                            {
                                $"A terrifying World Boss has emerged in {dungeonName}! Heroes, assemble!",
                                $"Beware! A World Boss has appeared in {dungeonName}! Can you defeat it?",
                                $"The depths of {dungeonName} now harbor a mighty World Boss! Seek glory!",
                                $"A World Boss has risen in {dungeonName}! Test your skills against this behemoth!",
                                $"Epic battle awaits! A World Boss has spawned in {dungeonName}!"
                            };

                            string broadcastMessage = broadcastMessages[Utility.Random(broadcastMessages.Length)];
                            World.Broadcast(0x35, true, broadcastMessage);

                            // Send Discord webhook message
                            string[] discordMessages = new string[]
                            {
                                $"A terrifying World Boss has emerged in {dungeonName}! Time to hunt!",
                                $"Beware! A World Boss has appeared in {dungeonName}! Can you defeat it?",
                                $"The depths of {dungeonName} now harbor a mighty World Boss! Seek glory!",
                                $"A World Boss has risen in {dungeonName}! Test your skills against this behemoth!",
                                $"Epic battle awaits! A World Boss has spawned in {dungeonName}!"
                            };

                            string discordMessage = discordMessages[Utility.Random(discordMessages.Length)];
                            SendDiscordWebhook(discordMessage);
                        }
                    }
                }

                m_RespawnTimer = null;
            }
        }
    }
}
