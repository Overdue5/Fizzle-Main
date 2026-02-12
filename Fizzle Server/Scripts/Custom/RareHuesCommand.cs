using System;
using Server;
using Server.Commands;
using Server.Gumps;
using Server.Network;

namespace Server.Custom
{
    public class RareHuesCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("rarehues", AccessLevel.Player, new CommandEventHandler(RareHues_OnCommand));
        }

        [Usage("rarehues")]
        [Description("Displays a gump with all the hues.")]
        private static void RareHues_OnCommand(CommandEventArgs e)
        {
            e.Mobile.SendGump(new RareHuesGump(e.Mobile));
        }
    }

    public class RareHuesGump : Gump
    {
        private Mobile m_From;
        private int m_Page;

        public RareHuesGump(Mobile from) : this(from, 0) { }

        public RareHuesGump(Mobile from, int page) : base(0, 0)
        {
            m_From = from;
            m_Page = page;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);
            AddBackground(0, 0, 600, 400, 5054);
            AddBlackAlpha(10, 10, 580, 380);

            AddLabel(20, 20, 0x480, "Rare Hues");

            // Add robes with hues
            int startHue = 1000 + page * 50; // 50 per page
            int endHue = Math.Min(startHue + 50, 3001);
            int x = 20;
            int y = 50;

            for (int hue = startHue; hue < endHue; hue++)
            {
                AddItem(x, y, 0x1F03, hue); // robe itemid
                AddLabel(x, y + 40, 1153, hue.ToString());

                x += 60;
                if (x > 500)
                {
                    x = 20;
                    y += 80;
                    if (y > 300)
                        break; // limit per page
                }
            }

            // Add page buttons
            if (page > 0)
                AddButton(20, 360, 4014, 4015, 1, GumpButtonType.Reply, 0); // prev

            if (endHue < 3001)
                AddButton(550, 360, 4005, 4006, 2, GumpButtonType.Reply, 0); // next

            AddButton(270, 360, 241, 242, 0, GumpButtonType.Reply, 0); // close
            AddLabel(310, 360, 1153, "");
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            switch (info.ButtonID)
            {
                case 1: // prev
                    m_From.SendGump(new RareHuesGump(m_From, m_Page - 1));
                    break;
                case 2: // next
                    m_From.SendGump(new RareHuesGump(m_From, m_Page + 1));
                    break;
            }
        }
    }
}
