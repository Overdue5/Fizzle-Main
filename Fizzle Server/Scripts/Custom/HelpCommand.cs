using System;
using Server;
using Server.Commands;
using Server.Mobiles;

namespace Server.Custom
{
    public class HelpCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("help", AccessLevel.Player, new CommandEventHandler(Help_OnCommand));
        }

        [Usage("help")]
        [Description("Displays the help menu.")]
        private static void Help_OnCommand(CommandEventArgs e)
        {
            Mobile from = e.Mobile;
            from.SendGump(new HelpMenuGump());
        }
    }
}
