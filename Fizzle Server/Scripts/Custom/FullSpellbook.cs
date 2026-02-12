using System;
using Server;
using Server.Items;
using Server.Commands;
using Server.Targeting;

namespace Server.Custom
{
    public class FullSpellbook
    {
        public static void Initialize()
        {
            CommandSystem.Register("FullSpellbook", AccessLevel.GameMaster, new CommandEventHandler(FullSpellbook_OnCommand));
        }

        [Usage("FullSpellbook")]
        [Description("Gives the targeted mobile a full spellbook with all spells.")]
        private static void FullSpellbook_OnCommand(CommandEventArgs e)
        {
            e.Mobile.BeginTarget(-1, false, Server.Targeting.TargetFlags.None, FullSpellbook_OnTarget);
            e.Mobile.SendMessage("Target the mobile to give a full spellbook to.");
        }

        private static void FullSpellbook_OnTarget(Mobile from, object obj)
        {
            if (obj is Mobile)
            {
                Mobile target = (Mobile)obj;

                Spellbook book = new Spellbook();
                book.Content = ulong.MaxValue; // All spells

                if (target.Backpack != null)
                {
                    target.Backpack.DropItem(book);
                    from.SendMessage("A full spellbook has been placed in {0}'s backpack.", target.Name);
                    CommandLogging.WriteLine(from, "{0} {1} giving full spellbook to {2}", from.AccessLevel, CommandLogging.Format(from), CommandLogging.Format(target));
                }
                else
                {
                    book.Delete();
                    from.SendMessage("The target does not have a backpack.");
                }
            }
            else
            {
                from.BeginTarget(-1, false, Server.Targeting.TargetFlags.None, FullSpellbook_OnTarget);
                from.SendMessage("That is not a mobile. Try again.");
            }
        }
    }
}
