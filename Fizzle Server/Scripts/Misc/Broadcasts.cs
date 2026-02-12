using Server.Logging;

namespace Server.Misc
{
	public class Broadcasts
	{
		public static void Configure()
		{
            EventSink.AfterWorldLoad += EventSink_Load;
            EventSink.Crashed += EventSink_Crashed;
			EventSink.Shutdown += EventSink_Shutdown;
		}

		public static void Initialize()
		{
			Server.Engines.WorldBoss.WorldBossEvent.Initialize();
			Server.Engines.WorldBoss.TeleportToPedestalsCommand.Initialize();
			Server.Misc.PvPDeathAnnouncer.Initialize();
			global::Scripts.Custom.Sus.Events.CaveWars.CaveWars.Initialize();
		}

        public static void EventSink_Crashed( CrashedEventArgs e )
		{
			try
			{
			    World.Broadcast(0x35, true, "Deluxe: Communication with the Britannia cut off");
                DiscordBot.Send.ConsoleImportant($"Deluxe: The server has crashed, attempting to restart automatically...");
            }
			catch
			{
			}
		}

        public static void EventSink_Load()
        {
            try
            {
                World.Broadcast(0x35, true, "Britannia is available again");
                DiscordBot.Send.Announcement($"Deluxe: Britannia is available again");

                // Initialize CaveWars after world load
                global::Scripts.Custom.Sus.Events.CaveWars.CaveWars.OnWorldLoad();
            }
            catch
            {
            }
        }

        public static void EventSink_Shutdown( ShutdownEventArgs e )
		{
			try
			{
				World.Broadcast( 0x35, true, "Deluxe: The Britannia is currently unavailable, be back up shortly...");
			}
			catch
			{
			}
		}
	}
}
