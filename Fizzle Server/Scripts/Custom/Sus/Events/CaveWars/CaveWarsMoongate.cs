using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWarsMoongate : Moongate
    {
        [Constructable]
        public CaveWarsMoongate() : base()
        {
            Name = "CaveWars Entrance";
            Hue = 1153; // Purple hue for distinction
            Dispellable = false;
            Visible = true; // Make sure it's visible

            // Set a dummy target (required for moongate to function)
            Target = new Point3D(0, 0, 0);
            TargetMap = Map.Internal;
        }

        public override bool OnMoveOver(Mobile m)
        {
            if (m is PlayerMobile player)
            {
                try
                {
                    Console.WriteLine($"[CaveWars] Player {player.Name} entered moongate");
                    CaveWars.JoinEvent(player);
                    player.SendMessage("Welcome to CaveWars! You have been registered for the event.");
                    return true; // Allow the move but don't teleport
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CaveWars] Error in moongate: {ex.Message}");
                    player.SendMessage("There was an error joining CaveWars. Please try again.");
                    return true;
                }
            }

            return base.OnMoveOver(m);
        }

        public override void UseGate(Mobile m)
        {
            // Override to prevent teleportation
            if (m is PlayerMobile player)
            {
                try
                {
                    Console.WriteLine($"[CaveWars] Player {player.Name} used moongate");
                    CaveWars.JoinEvent(player);
                    player.SendMessage("Welcome to CaveWars! You have been registered for the event.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CaveWars] Error in moongate: {ex.Message}");
                    player.SendMessage("There was an error joining CaveWars. Please try again.");
                }
            }
        }

        public CaveWarsMoongate(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
