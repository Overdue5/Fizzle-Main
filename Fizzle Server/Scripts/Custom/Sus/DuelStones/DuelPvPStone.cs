using System;
using System.Collections.Generic;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class DuelPvPStone : Item
    {
        private const int MaxQueueSize = 20;
        private const int CountdownSeconds = 10;
        private List<Mobile> m_Queue = new List<Mobile>();
        private Point3D m_QueueSpawn = new Point3D(0, 0, 0);
        private Map m_QueueMap = null;
        private Point3D m_Player1Spawn = new Point3D(0, 0, 0);
        private Map m_Player1Map = null;
        private Point3D m_Player2Spawn = new Point3D(0, 0, 0);
        private Map m_Player2Map = null;
        private Point3D m_LeaveSpawn = new Point3D(0, 0, 0);
        private Map m_LeaveMap = null;
        private bool m_CountdownActive = false;
        private Timer m_CountdownTimer;
        private int m_CountdownRemaining = CountdownSeconds; // in seconds
        private bool m_DuelInProgress = false;
        private Mobile m_Dueler1 = null;
        private Mobile m_Dueler2 = null;

        [CommandProperty(AccessLevel.GameMaster)]
        public Point3D QueueSpawn
        {
            get => m_QueueSpawn;
            set => m_QueueSpawn = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Map QueueMap
        {
            get => m_QueueMap;
            set => m_QueueMap = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Point3D Player1Spawn
        {
            get => m_Player1Spawn;
            set => m_Player1Spawn = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Map Player1Map
        {
            get => m_Player1Map;
            set => m_Player1Map = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Point3D Player2Spawn
        {
            get => m_Player2Spawn;
            set => m_Player2Spawn = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Map Player2Map
        {
            get => m_Player2Map;
            set => m_Player2Map = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Point3D LeaveSpawn
        {
            get => m_LeaveSpawn;
            set => m_LeaveSpawn = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Map LeaveMap
        {
            get => m_LeaveMap;
            set => m_LeaveMap = value;
        }



        public List<Mobile> Queue => m_Queue;

        [Constructable]
        public DuelPvPStone() : base(0xED4)
        {
            Name = "Duel PvP Stone";
            Hue = 0x47E;
            Movable = false;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.AccessLevel >= AccessLevel.Administrator)
            {
                from.SendGump(new DuelPvPAdminGump(from, this));
            }
            else if (from.Player)
            {
                if (m_Queue.Contains(from))
                {
                    from.SendMessage("You are already in the queue.");
                    return;
                }

                if (m_Queue.Count >= MaxQueueSize)
                {
                    from.SendMessage("The duel queue is full (max 20 players).");
                    return;
                }

                m_Queue.Add(from);
                from.SendMessage($"You have joined the duel queue. Position: {m_Queue.Count}");

                if (m_QueueSpawn != Point3D.Zero && m_QueueMap != null)
                {
                    from.MoveToWorld(m_QueueSpawn, m_QueueMap);
                    from.SendMessage("You have been teleported to the queue area.");
                }

                // Auto-start countdown if we have 2+ players and no duel in progress
                if (m_Queue.Count >= 2 && !m_DuelInProgress && !m_CountdownActive)
                {
                    StartCountdown();
                }
            }
        }

        public void StartCountdown()
        {
            if (m_CountdownActive || m_Queue.Count < 2 || m_DuelInProgress)
                return;

            m_CountdownActive = true;
            m_CountdownRemaining = CountdownSeconds;

            m_CountdownTimer = new CountdownTimer(this);
            m_CountdownTimer.Start();
        }

        public void StopCountdown()
        {
            if (m_CountdownTimer != null)
            {
                m_CountdownTimer.Stop();
                m_CountdownTimer = null;
            }
            m_CountdownActive = false;
        }

        public void TeleportPlayers()
        {
            if (m_Queue.Count >= 2 && !m_DuelInProgress)
            {
                m_DuelInProgress = true; // Mark duel as in progress

                m_Dueler1 = m_Queue[0];
                m_Dueler2 = m_Queue[1];

                if (m_Player1Spawn != Point3D.Zero && m_Player1Map != null)
                {
                    m_Dueler1.MoveToWorld(m_Player1Spawn, m_Player1Map);
                    m_Dueler1.Hits = m_Dueler1.HitsMax;
                    m_Dueler1.Stam = m_Dueler1.StamMax;
                    m_Dueler1.Mana = m_Dueler1.ManaMax;
                }

                if (m_Player2Spawn != Point3D.Zero && m_Player2Map != null)
                {
                    m_Dueler2.MoveToWorld(m_Player2Spawn, m_Player2Map);
                    m_Dueler2.Hits = m_Dueler2.HitsMax;
                    m_Dueler2.Stam = m_Dueler2.StamMax;
                    m_Dueler2.Mana = m_Dueler2.ManaMax;
                }

                // Announce the duel start
                foreach (Mobile m in m_Queue)
                {
                    if (m != null && m.NetState != null)
                    {
                        m.SendMessage($"Duel starting between {m_Dueler1.Name} and {m_Dueler2.Name}!");
                    }
                }

                // Have LastWinnerNPC announce duel begins
                if (LastWinnerNPC.Instance != null)
                {
                    LastWinnerNPC.Instance.PublicOverheadMessage(MessageType.Regular, 0x21, false, $"{m_Dueler1.Name} and {m_Dueler2.Name} duel begins!");
                }

                m_Queue.RemoveAt(0);
                m_Queue.RemoveAt(0);

                // Start checking for duel end (simplified - end after 10 minutes or when players die)
                Timer.DelayCall(TimeSpan.FromMinutes(10), () => EndDuel());
            }
        }

        public void EndDuel()
        {
            m_DuelInProgress = false;
            m_Dueler1 = null;
            m_Dueler2 = null;

            // If there are still players in queue, start next duel
            if (m_Queue.Count >= 2 && !m_CountdownActive)
            {
                StartCountdown();
            }
        }

        public static void HandlePlayerDeath(Mobile deadPlayer)
        {
            // Find the DuelPvPStone that has this player in a duel
            foreach (Item item in World.Items.Values)
            {
                if (item is DuelPvPStone stone && stone.m_DuelInProgress && (deadPlayer == stone.m_Dueler1 || deadPlayer == stone.m_Dueler2))
                {
                    Mobile winner = (deadPlayer == stone.m_Dueler1) ? stone.m_Dueler2 : stone.m_Dueler1;

                    // Resurrect both players if dead
                    if (deadPlayer is PlayerMobile pmDead)
                    {
                        pmDead.ForceResurrect();
                        pmDead.DuelLosses++;
                    }
                    if (winner is PlayerMobile pmWinner)
                    {
                        if (!pmWinner.Alive)
                            pmWinner.ForceResurrect();
                        pmWinner.DuelWins++;
                    }

                    // Teleport both to leave spawn
                    if (stone.m_LeaveSpawn != Point3D.Zero && stone.m_LeaveMap != null)
                    {
                        deadPlayer.MoveToWorld(stone.m_LeaveSpawn, stone.m_LeaveMap);
                        winner.MoveToWorld(stone.m_LeaveSpawn, stone.m_LeaveMap);
                        deadPlayer.Hits = deadPlayer.HitsMax;
                        deadPlayer.Stam = deadPlayer.StamMax;
                        deadPlayer.Mana = deadPlayer.ManaMax;
                        winner.Hits = winner.HitsMax;
                        winner.Stam = winner.StamMax;
                        winner.Mana = winner.ManaMax;
                    }

                    // Announce winner to all players in queue
                    foreach (Mobile m in stone.m_Queue)
                    {
                        if (m != null && m.NetState != null)
                        {
                            m.SendMessage($"{winner.Name} has won the duel!");
                        }
                    }

                    // Update last winner NPC
                    if (LastWinnerNPC.Instance != null)
                    {
                        LastWinnerNPC.Instance.SetWinnerAppearance(winner);
                    }

                    // End duel for this stone
                    stone.EndDuel();
                    break; // Only one stone can have this player in a duel
                }
            }
        }

        public override void OnSingleClick(Mobile from)
        {
            base.OnSingleClick(from);
            PublicOverheadMessage(MessageType.Regular, 0x35, false, $"{m_Queue.Count} people are in queue! Join Now!!!");
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add($"Queue: {m_Queue.Count} players");
        }

        public DuelPvPStone(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(1); // version

            // Serialize static fields
            writer.Write(m_QueueSpawn);
            writer.Write(m_QueueMap);
            writer.Write(m_Player1Spawn);
            writer.Write(m_Player1Map);
            writer.Write(m_Player2Spawn);
            writer.Write(m_Player2Map);
            writer.Write(m_LeaveSpawn);
            writer.Write(m_LeaveMap);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();

            if (version >= 1)
            {
                m_QueueSpawn = reader.ReadPoint3D();
                m_QueueMap = reader.ReadMap();
                m_Player1Spawn = reader.ReadPoint3D();
                m_Player1Map = reader.ReadMap();
                m_Player2Spawn = reader.ReadPoint3D();
                m_Player2Map = reader.ReadMap();
                m_LeaveSpawn = reader.ReadPoint3D();
                m_LeaveMap = reader.ReadMap();
            }
        }

        private class CountdownTimer : Timer
        {
            private readonly DuelPvPStone m_Stone;

            public CountdownTimer(DuelPvPStone stone) : base(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1))
            {
                m_Stone = stone;
            }

            protected override void OnTick()
            {
                if (m_Stone.m_CountdownRemaining > 0)
                {
                    // Show countdown for the last 10 seconds
                    string timeString = $"{m_Stone.m_CountdownRemaining}s";

                    foreach (Mobile m in m_Stone.m_Queue)
                    {
                        if (m != null && m.NetState != null)
                        {
                            m.PublicOverheadMessage(MessageType.Regular, 0x35, false, $"Duel in {timeString}!");
                        }
                    }

                    m_Stone.m_CountdownRemaining--;
                }
                else
                {
                    m_Stone.TeleportPlayers();
                    m_Stone.StopCountdown();
                }
            }
        }
    }
}
