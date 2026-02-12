using System;
using Server.IN.Logging;
using Server.Items;
using Server.Network;

namespace Server.Gumps
{
    public class LordTitleSelectionGump : Gump
    {
        private readonly Mobile m_From;

        public LordTitleSelectionGump(Mobile from) : base(200, 150)
        {
            m_From = from;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);

            AddBackground(0, 0, 350, 220, 5054);
            AddBlackAlpha(10, 10, 330, 200);

            AddLabel(115, 20, 0x480, "Lord Title Reward");
            AddLabel(45, 55, 0x480, "Congratulations on reaching Lord status!");
            AddLabel(105, 80, 0x480, "Choose your shield:");

            AddButton(60, 120, 4005, 4007, 1, GumpButtonType.Reply, 0);
            AddLabel(95, 122, 0x480, "Chaos Shield");

            AddButton(190, 120, 4005, 4007, 2, GumpButtonType.Reply, 0);
            AddLabel(225, 122, 0x480, "Order Shield");

            // Cancel button removed
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (m_From == null || m_From.Deleted)
                return;

            switch (info.ButtonID)
            {
                case 1: m_From.SendGump(new KarmaFameRewardGump(1, 2, "")); break;
                case 2: m_From.SendGump(new KarmaFameRewardGump(2, 2, "")); break;
                case 0:
                default:
                    m_From.SendMessage("You have canceled the reward selection.");
                    break;
            }
        }
    }

    public class KarmaFameRewardGump : Gump
    {
        public enum Buttons
        {
            colorEntry,
            nameEntry,
            up,
            down,
            apply,
            confirm
        }

        private readonly int m_ItemType;
        private int m_Hue;
        private string m_Name;

        public KarmaFameRewardGump(int type, int hue, string name) : base(200, 150)
        {
            m_ItemType = type;
            m_Hue = hue;
            m_Name = name;

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);

            AddBackground(0, 0, 400, 300, 5054);
            AddBlackAlpha(10, 10, 380, 280);

            AddLabel(90, 20, 0x480, GetTitle());

            AddLabel(50, 70, 0x480, "Enter a hue (integer or hex):");
            AddTextEntry(240, 70, 60, 20, 1153, (int)Buttons.colorEntry, hue.ToString());

            AddButton(310, 70, 5600, 5604, (int)Buttons.up, GumpButtonType.Reply, 0);
            AddButton(310, 95, 5602, 5606, (int)Buttons.down, GumpButtonType.Reply, 0);

            AddLabel(50, 120, 0x480, "Enter a custom item name:");
            AddImage(45, 140, 0xBB8, 1153); // Light background for name field
            AddTextEntry(50, 145, 250, 20, 1153, (int)Buttons.nameEntry, name);

            AddLabel(140, 185, 0x480, "Preview:");
            AddItem(170, 210, GetItemId(), m_Hue); // Moved directly under Preview

            AddButton(60, 235, 2124, 2123, (int)Buttons.apply, GumpButtonType.Reply, 0);
            AddButton(250, 235, 2130, 2129, (int)Buttons.confirm, GumpButtonType.Reply, 0);
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }

        private int GetItemId()
        {
            return m_ItemType == 1 ? 0x1BC3 : 0x1BC4;
        }

        private string GetTitle()
        {
            return m_ItemType == 1 ? "Chaos Shield Reward" : "Order Shield Reward";
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            // Parse hue
            try
            {
                var hue = info.GetTextEntry((int)Buttons.colorEntry).Text;

                if (hue.StartsWith("0x"))
                    m_Hue = Convert.ToInt32(hue, 16);
                else
                    m_Hue = Convert.ToInt32(hue);

                bool allowed = false;

                if (m_Hue >= 2 && m_Hue <= 1197)
                    allowed = true;
                else
                {
                    foreach (var col in AllowedColors.m_AllowedColors)
                        if (m_Hue == col)
                            allowed = true;
                }

                if (!allowed)
                {
                    sender.Mobile.SendMessage("Invalid Hue Selected: That hue is restricted.");
                    sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, 2, m_Name));
                    return;
                }
            }
            catch
            {
                sender.Mobile.SendMessage("Invalid Hue: enter an integer or hex (0x).");
                sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, 2, m_Name));
                return;
            }

            m_Name = info.GetTextEntry((int)Buttons.nameEntry).Text;

            switch (info.ButtonID)
            {
                case (int)Buttons.up:
                    sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, ++m_Hue, m_Name));
                    break;

                case (int)Buttons.down:
                    sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, --m_Hue, m_Name));
                    break;

                case (int)Buttons.apply:
                    sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, m_Hue, m_Name));
                    break;

                case (int)Buttons.confirm:
                    Process(sender.Mobile);
                    sender.Mobile.CloseGump(typeof(KarmaFameRewardGump));
                    break;

                default:
                    sender.Mobile.SendGump(new KarmaFameRewardGump(m_ItemType, m_Hue, m_Name));
                    break;
            }
        }

        private void Process(Mobile from)
        {
            Item reward;

            if (m_ItemType == 1)
                reward = new ChaosShield();
            else
                reward = new OrderShield();

            reward.Hue = m_Hue;
            reward.LootType = LootType.Blessed;

            if (m_Name != "")
                reward.Name = m_Name;

            from.AddToBackpack(reward);

            try
            {
                RewardLogging.Output?.WriteLine(
                    "{0}: Account {1} | Character {2} | Lord Reward | {3} | Name {4} | Hue {5}",
                    DateTime.UtcNow,
                    ((Server.Accounting.Account)from.Account)?.Username ?? "Unknown",
                    from.Name,
                    reward.GetType().Name,
                    m_Name,
                    m_Hue);
            }
            catch { }
        }
    }
}
