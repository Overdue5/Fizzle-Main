using System;
using Server;
using Server.Commands;
using Server.Gumps;

namespace Server.Custom
{
    public class SpellTimingCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("SpellTimings", AccessLevel.GameMaster, SpellTimings_OnCommand);
        }

        [Usage("SpellTimings")]
        [Description("Opens the spell timing configuration gump.")]
        public static void SpellTimings_OnCommand(CommandEventArgs e)
        {
            e.Mobile.SendGump(new SpellTimingGump(e.Mobile));
        }
    }
}