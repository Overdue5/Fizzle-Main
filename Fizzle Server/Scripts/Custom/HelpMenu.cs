using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Custom
{
    public class HelpMenuGump : Gump
    {
        public HelpMenuGump() : base(50, 40)
        {
            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);
            AddBackground(0, 0, 600, 400, 5054);
            AddBlackAlpha(10, 10, 580, 380);

            AddLabel(20, 20, 0x480, "Help Menu");

            // Help content
            List<string> helpLines = new List<string>
            {
                "Welcome to the Shard!",
                "",
                "Getting Started:",
                "- Use the chat to communicate with other players.",
                "- Visit vendors to buy and sell items.",
                "- Explore the world and complete quests.",
                "",
                "Vendor Parcel System:",
                "- Vendors can send parcels to other vendors.",
                "- Do not use teleportation while carrying parcels, as they may break.",
                "- Deliver parcels safely to earn rewards and honesty points.",
                "",
                "Commands:",
                "- Type .help for this menu.",
                "- Type .bank to access your bank.",
                "- Type .recall to teleport to marked runes.",
                "- Type .use <item> to use items from backpack (potions, scrolls).",
                "- Type .UseHelp for list of usable items.",
                "",
                "Rules:",
                "- Respect other players.",
                "- No cheating or exploiting bugs.",
                "- Have fun!"
            };

            int y = 50;
            int count = 0;

            foreach (string line in helpLines)
            {
                if (count >= 15) // Limit to 15 lines for gump size
                    break;

                AddLabel(20, y, 0x480, line);

                y += 20;
                count++;
            }

            if (count == 0)
            {
                AddLabel(20, y, 0x480, "No help content available.");
            }
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            // Handle responses if needed
        }
    }
}
