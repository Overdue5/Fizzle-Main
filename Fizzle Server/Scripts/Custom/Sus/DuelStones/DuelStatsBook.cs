using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class DuelStatsBook : Item
    {
        [Constructable]
        public DuelStatsBook() : base(0xFF4)
        {
            Name = "Duel Stats Book";
            Hue = 0x47E;
            Weight = 1.0;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.Player)
            {
                from.SendGump(new DuelStatsGump(from));
            }
        }

        public DuelStatsBook(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class DuelStatsGump : Gump
    {
        public DuelStatsGump(Mobile from) : base(50, 40)
        {
            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);
            AddBackground(0, 0, 600, 400, 5054);
            AddBlackAlpha(10, 10, 580, 380);

            AddLabel(20, 20, 0x480, "Duel PvP Statistics");

            // Collect and sort players by wins
            List<PlayerMobile> duelPlayers = new List<PlayerMobile>();
            foreach (Mobile m in World.Mobiles.Values)
            {
                if (m is PlayerMobile pm && (pm.DuelWins > 0 || pm.DuelLosses > 0))
                {
                    duelPlayers.Add(pm);
                }
            }
            duelPlayers.Sort((a, b) => b.DuelWins.CompareTo(a.DuelWins));

            int y = 50;
            int count = 0;

            foreach (PlayerMobile pm in duelPlayers)
            {
                if (count >= 10) // Limit to 10 entries for gump size
                    break;

                AddLabel(20, y, 0x480, $"{pm.Name}");
                AddLabel(200, y, 0x480, $"Wins: {pm.DuelWins}");
                AddLabel(300, y, 0x480, $"Losses: {pm.DuelLosses}");
                AddLabel(400, y, 0x480, $"Kills: {pm.DuelWins}");

                y += 20;
                count++;
            }

            if (count == 0)
            {
                AddLabel(20, y, 0x480, "No duel statistics available.");
            }
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }
    }
}
