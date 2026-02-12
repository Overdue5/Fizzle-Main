using System;
using Server.Items;
using Server.Network;

namespace Server.Gumps
{
    public class DuelPvPAdminGump : Gump
    {
        private Mobile m_From;
        private DuelPvPStone m_Stone;

        public void AddBlackAlpha( int x, int y, int width, int height )
        {
            AddImageTiled( x, y, width, height, 2624 );
            AddAlphaRegion( x, y, width, height );
        }

        public DuelPvPAdminGump(Mobile from, DuelPvPStone stone) : base(50, 40)
        {
            m_From = from;
            m_Stone = stone;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);
            AddBackground(0, 0, 400, 500, 5054);
            AddBlackAlpha(10, 10, 380, 480);

            AddLabel(20, 20, 0x480, "Duel PvP Admin Panel");

            AddLabel(20, 50, 0x480, "Queue Spawn:");
            AddLabel(150, 50, 0x480, $"{m_Stone.QueueSpawn} [{m_Stone.QueueMap}]");

            AddLabel(20, 80, 0x480, "Player 1 Spawn:");
            AddLabel(150, 80, 0x480, $"{m_Stone.Player1Spawn} [{m_Stone.Player1Map}]");

            AddLabel(20, 110, 0x480, "Player 2 Spawn:");
            AddLabel(150, 110, 0x480, $"{m_Stone.Player2Spawn} [{m_Stone.Player2Map}]");

            AddLabel(20, 140, 0x480, "Leave Spawn:");
            AddLabel(150, 140, 0x480, $"{m_Stone.LeaveSpawn} [{m_Stone.LeaveMap}]");

            AddButton(20, 180, 4005, 4007, 1, GumpButtonType.Reply, 0);
            AddLabel(60, 180, 0x480, "Set Queue Spawn to Current Location");

            AddButton(20, 200, 4005, 4007, 2, GumpButtonType.Reply, 0);
            AddLabel(60, 200, 0x480, "Set Player 1 Spawn to Current Location");

            AddButton(20, 220, 4005, 4007, 3, GumpButtonType.Reply, 0);
            AddLabel(60, 220, 0x480, "Set Player 2 Spawn to Current Location");

            AddButton(20, 240, 4005, 4007, 4, GumpButtonType.Reply, 0);
            AddLabel(60, 240, 0x480, "Set Leave Spawn to Current Location");

            AddButton(20, 260, 4005, 4007, 5, GumpButtonType.Reply, 0);
            AddLabel(60, 260, 0x480, "Start Countdown");

            AddButton(20, 280, 4005, 4007, 6, GumpButtonType.Reply, 0);
            AddLabel(60, 280, 0x480, "Stop Countdown");

            AddButton(20, 300, 4005, 4007, 7, GumpButtonType.Reply, 0);
            AddLabel(60, 300, 0x480, "Clear Queue");

            AddLabel(20, 400, 0x480, $"Queue: {m_Stone.Queue.Count} players");
            if (m_Stone.Queue.Count > 0)
            {
                string queueList = "";
                for (int i = 0; i < m_Stone.Queue.Count; i++)
                {
                    queueList += m_Stone.Queue[i].Name;
                    if (i < m_Stone.Queue.Count - 1)
                        queueList += ", ";
                }
                AddLabel(20, 420, 0x480, queueList);
            }
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;

            switch (info.ButtonID)
            {
                case 1: // Set Queue Spawn
                    m_Stone.QueueSpawn = from.Location;
                    m_Stone.QueueMap = from.Map;
                    from.SendMessage("Queue spawn set.");
                    break;
                case 2: // Set Player 1 Spawn
                    m_Stone.Player1Spawn = from.Location;
                    m_Stone.Player1Map = from.Map;
                    from.SendMessage("Player 1 spawn set.");
                    break;
                case 3: // Set Player 2 Spawn
                    m_Stone.Player2Spawn = from.Location;
                    m_Stone.Player2Map = from.Map;
                    from.SendMessage("Player 2 spawn set.");
                    break;
                case 4: // Set Leave Spawn
                    m_Stone.LeaveSpawn = from.Location;
                    m_Stone.LeaveMap = from.Map;
                    from.SendMessage("Leave spawn set.");
                    break;
                case 5: // Start Countdown
                    m_Stone.StartCountdown();
                    from.SendMessage("Countdown started.");
                    break;
                case 6: // Stop Countdown
                    m_Stone.StopCountdown();
                    from.SendMessage("Countdown stopped.");
                    break;
                case 7: // Clear Queue
                    m_Stone.Queue.Clear();
                    from.SendMessage("Queue cleared.");
                    break;
            }

            if (info.ButtonID > 0)
                from.SendGump(new DuelPvPAdminGump(from, m_Stone));
        }
    }
}
