using System;
using Server;
using Server.Commands;
using Server.Mobiles;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class StartCaveWarsCommand
    {
        public static void Initialize()
        {
            Server.Commands.CommandSystem.Register("startcavewars", AccessLevel.GameMaster, new CommandEventHandler(StartCaveWars_OnCommand));
        }

        [Usage("startcavewars")]
        [Description("Starts a CaveWars event by spawning a moongate in Britain.")]
        private static void StartCaveWars_OnCommand(CommandEventArgs e)
        {
            var moongate = new CaveWarsMoongate();
            moongate.MoveToWorld(new Point3D(1420, 1700, 0), Map.Felucca);
            moongate.Name = "CaveWars Entrance";

            World.Broadcast(0x35, true, "CaveWars event has just started! Walk through the purple moongate in Britain to join!");
            World.Broadcast(0x35, true, "Event will begin in 10 minutes. More than 2 players required to start.");

            e.Mobile.SendMessage("CaveWars moongate spawned in Britain!");
        }
    }
}
