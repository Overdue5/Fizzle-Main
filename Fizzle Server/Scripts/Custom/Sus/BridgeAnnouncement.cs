using System;
using System.Collections.Generic;
using System.Net;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Misc;
using Server.Network;
using Server.Gumps;
using Server.Commands;

namespace Server.Items
{
    public class BridgeAnnouncementEntry
    {
        public string PlayerName { get; set; }
        public string Type { get; set; }
        public DateTime Time { get; set; }
        public string BridgeName { get; set; }

        public BridgeAnnouncementEntry(string playerName, string type, DateTime time, string bridgeName)
        {
            PlayerName = playerName;
            Type = type;
            Time = time;
            BridgeName = bridgeName;
        }
    }

    public class BridgeIndicator : Item
    {
        private static readonly Dictionary<Mobile, DateTime> m_LastWelcome = new Dictionary<Mobile, DateTime>();
        private static readonly List<BridgeAnnouncementEntry> m_RecentAnnouncements = new List<BridgeAnnouncementEntry>();
        private CheckTimer m_CheckTimer;

        [Constructable]
        public BridgeIndicator() : base(0x1B7A) // wooden shield
        {
            Movable = false;
            Name = "Bridge Indicator";
            m_CheckTimer = new CheckTimer(this);
            m_CheckTimer.Start();
        }

        public BridgeIndicator(Serial serial) : base(serial)
        {
        }

        public override void OnAfterDelete()
        {
            base.OnAfterDelete();
            m_CheckTimer?.Stop();
            m_CheckTimer = null;
        }

        private class CheckTimer : Timer
        {
            private readonly BridgeIndicator m_Item;

            public CheckTimer(BridgeIndicator item) : base(TimeSpan.Zero, TimeSpan.FromSeconds(1))
            {
                m_Item = item;
                Priority = TimerPriority.OneSecond;
            }

            protected override void OnTick()
            {
                if (m_Item.Deleted)
                {
                    Stop();
                    return;
                }
                m_Item.CheckForCriminals();
            }
        }

        private void CheckForCriminals()
        {
            if (Deleted)
                return;

            foreach (Mobile m in GetMobilesInRange(10))
            {
                if (m is PlayerMobile pm && (pm.Kills >= 5 || NotorietyHandlers.IsGuardCandidate(pm)))
                {
                    // check if in 7x3 square
                    int rangeX = 7;
                    int rangeY = 3;
                    if (Math.Abs(m.X - X) <= rangeX && Math.Abs(m.Y - Y) <= rangeY && m.Map == Map)
                    {
                        if (m_LastWelcome.TryGetValue(pm, out DateTime last) && (DateTime.UtcNow - last).TotalSeconds < 600)
                            continue;

                        // trigger
                        BroadcastAnnouncement(pm);
                        LightBraziers();
                        m_LastWelcome[pm] = DateTime.UtcNow;
                    }
                }
            }
        }

        private void BroadcastAnnouncement(Mobile m)
        {
            string bridgeName = GetBridgeName();
            string type = m.Kills >= 5 ? "Murderer" : "Criminal";
            string message;
            if (m.Kills >= 5)
            {
                message = $"Hark! A vile murderer doth tread upon {bridgeName}! Beware, good folk!";
            }
            else
            {
                message = $"Hear ye! A criminal approaches {bridgeName}! Guards, attend!";
            }
            World.Broadcast(0x35, true, message);
            SendToDiscord(message);

            // Add to recent announcements
            m_RecentAnnouncements.Add(new BridgeAnnouncementEntry(m.Name, type, DateTime.UtcNow, bridgeName));
            // Keep only last 50 entries
            if (m_RecentAnnouncements.Count > 50)
                m_RecentAnnouncements.RemoveAt(0);
        }

        public static List<BridgeAnnouncementEntry> GetRecentAnnouncements()
        {
            return new List<BridgeAnnouncementEntry>(m_RecentAnnouncements);
        }

        private string GetBridgeName()
        {
            Region region = Region.Find(Location, Map);
            if (region != null && !string.IsNullOrEmpty(region.Name))
            {
                return $"{region.Name}'s bridge";
            }
            return "the bridge";
        }

        private void SendToDiscord(string message)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    var data = new System.Collections.Specialized.NameValueCollection();
                    data["content"] = message;
                    client.UploadValues("https://discord.com/api/webhooks/1454309074022699018/T-9F147aXTegNkGPwxeWGhZIjnU3QyD39fFFQ5-drOQFeR_0aGuIz242bYPlnplQZimq", "POST", data);
                }
            }
            catch { }
        }

        private void LightBraziers()
        {
            // find nearby braziers within 10 tiles
            foreach (Item item in GetItemsInRange(10))
            {
                if (item is IndicatorBrazier brazier)
                {
                    brazier.Light();
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(m_RecentAnnouncements.Count);
            foreach (var entry in m_RecentAnnouncements)
            {
                writer.Write(entry.PlayerName);
                writer.Write(entry.Type);
                writer.Write(entry.Time);
                writer.Write(entry.BridgeName);
            }
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int count = reader.ReadInt();
            m_RecentAnnouncements.Clear();
            for (int i = 0; i < count; i++)
            {
                string playerName = reader.ReadString();
                string type = reader.ReadString();
                DateTime time = reader.ReadDateTime();
                string bridgeName = reader.ReadString();
                m_RecentAnnouncements.Add(new BridgeAnnouncementEntry(playerName, type, time, bridgeName));
            }
            m_CheckTimer = new CheckTimer(this);
            m_CheckTimer.Start();
        }
    }

    public class IndicatorBrazier : Item
    {
        private bool m_IsLit;

        [Constructable]
        public IndicatorBrazier() : base(0xE31) // brazier graphic
        {
            Name = "Indicator Brazier";
            Movable = false;
        }

        public IndicatorBrazier(Serial serial) : base(serial)
        {
        }

        public new void Light()
        {
            if (!m_IsLit)
            {
                m_IsLit = true;
                // send fire effect
                Effects.SendLocationEffect(Location, Map, 0x3709, 30, 10, 0, 0); // fire effect
                PublicOverheadMessage(MessageType.Regular, 0x3B2, false, "*poof!*");
                Timer.DelayCall(TimeSpan.FromMinutes(10), Extinguish);
            }
        }

        private void Extinguish()
        {
            m_IsLit = false;
            PublicOverheadMessage(MessageType.Regular, 0x3B2, false, "*poof!*");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(m_IsLit);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            m_IsLit = reader.ReadBool();
        }
    }

    [Flipable(0x1E5E, 0x1E5F)]
    public class BridgeBulletinBoard : Item
    {
        [Constructable]
        public BridgeBulletinBoard() : base(0x1E5E) // bulletin board graphic
        {
            Name = "Bridge Activity Bulletin Board";
            Movable = false;
        }

        public BridgeBulletinBoard(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.InRange(this, 3))
            {
                from.SendGump(new BridgeBulletinGump(from));
            }
            else
            {
                from.SendLocalizedMessage(500446); // That is too far away.
            }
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

    public class BridgeBulletinGump : Gump
    {
        public BridgeBulletinGump(Mobile from) : base(50, 50)
        {
            from.CloseGump(typeof(BridgeBulletinGump));

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);

            AddBackground(0, 0, 500, 350, 9270);

            AddLabel(180, 20, 1152, "Bridge Activity Bulletin");

            // Add sword and chaos shield images
            AddImage(20, 20, 0x13B6); // Longsword
            AddImage(450, 20, 0x1BC3); // Chaos Shield

            List<BridgeAnnouncementEntry> announcements = BridgeIndicator.GetRecentAnnouncements();
            announcements.Reverse(); // Show most recent first

            int y = 60;
            int count = 1;
            foreach (var entry in announcements)
            {
                if (count > 10) break; // Show only last 10

                string timeStr = entry.Time.ToString("MM/dd/yyyy HH:mm");
                string text = $"{count}. {timeStr} - {entry.Type}: {entry.PlayerName} at {entry.BridgeName}";

                // Use light gray for criminals, bright red for murderers
                int textColor = entry.Type == "Murderer" ? 32 : 1001;
                AddLabel(20, y, textColor, text);
                y += 20;
                count++;
            }

            if (announcements.Count == 0)
            {
                AddLabel(20, y, 32, "No recent bridge activity.");
            }

            AddButton(420, 305, 242, 244, 0, GumpButtonType.Reply, 0); // Cancel button
        }
    }

}
