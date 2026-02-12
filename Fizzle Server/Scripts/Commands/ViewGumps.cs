using System;
using Server.Gumps;
using Server.Network;

namespace Server.Commands
{
	public class ViewGumps
	{
		public static void Initialize()
		{
			CommandSystem.Register("ViewGumps", AccessLevel.Owner, ViewGumps_OnCommand);
		}

		[Usage("ViewGumps")]
		[Description("Opens a gump that allows viewing various system gumps for testing.")]
		private static void ViewGumps_OnCommand(CommandEventArgs e)
		{
			e.Mobile.SendGump(new ViewGumpsGump());
		}
	}

	public class ViewGumpsGump : Gump
	{
		public ViewGumpsGump() : base(50, 50)
		{
			AddPage(0);
			AddBackground(0, 0, 400, 300, 5054);
			AddBackground(10, 10, 380, 25, 3000);
			AddHtml(15, 12, 360, 20, @"<center>View Gumps Menu</center>", false, false);

			int y = 45;

			// Summon Creature
			AddButton(15, y, 4005, 4007, 1, GumpButtonType.Reply, 0);
			AddHtml(50, y + 3, 200, 20, "Summon Creature", false, false);
			y += 25;

			// Add more gumps here as needed

			// Exit
			AddButton(15, y + 20, 4017, 4019, 0, GumpButtonType.Reply, 0);
			AddHtml(50, y + 23, 100, 20, "Exit", false, false);
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			Mobile from = sender.Mobile;

			switch (info.ButtonID)
			{
                case 1: // Summon Creature
                    from.SendMenu(new Server.Custom.Polymorph.SummonCreatureMenu(from, null));
                    from.SendGump(new ViewGumpsGump()); // Reopen menu
                    break;
				// Add more cases for other gumps
			}
		}
	}
}
