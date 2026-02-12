using System;
using Server;

namespace Server.Custom
{
    public class Initialization
    {
        public static void Initialize()
        {
            // Initialize world save gump
            WorldSaveGump.Initialize();

            // Add any other custom initialization here
            Console.WriteLine("WorldSaveGump initialized successfully!");
        }
    }
}
