using System;
using Server.Network;

namespace Server.Items
{
    public class LeaveQueueStone : Item
    {
        [Constructable]
        public LeaveQueueStone() : base(0xED4)
        {
            Name = "Leave Queue Stone";
            Hue = 0x21; // red hue to indicate leaving
            Movable = false;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.Player)
            {
                bool wasInQueue = false;

                // Find all DuelPvPStone instances and remove the player from any queue
                foreach (Item item in World.Items.Values)
                {
                    if (item is DuelPvPStone stone && stone.Queue.Contains(from))
                    {
                        stone.Queue.Remove(from);
                        wasInQueue = true;
                        // Use this stone's leave spawn
                        if (stone.LeaveSpawn != Point3D.Zero && stone.LeaveMap != null)
                        {
                            from.MoveToWorld(stone.LeaveSpawn, stone.LeaveMap);
                            from.SendMessage("You have been teleported to the leave area.");
                            break; // Found one, no need to check others
                        }
                    }
                }

                if (wasInQueue)
                {
                    from.SendMessage("You have left the duel queue.");
                }
                else
                {
                    from.SendMessage("You are not in the duel queue.");
                    // Still try to teleport to a default leave location if available
                    foreach (Item item in World.Items.Values)
                    {
                        if (item is DuelPvPStone stone && stone.LeaveSpawn != Point3D.Zero && stone.LeaveMap != null)
                        {
                            from.MoveToWorld(stone.LeaveSpawn, stone.LeaveMap);
                            break;
                        }
                    }
                }
            }
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("Double-click to leave the duel queue");
        }

        public LeaveQueueStone(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
