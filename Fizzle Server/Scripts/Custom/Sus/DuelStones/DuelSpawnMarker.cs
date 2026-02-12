using System;
using Server.Network;

namespace Server.Items
{
    public class DuelSpawnMarker : Item
    {
        [Constructable]
        public DuelSpawnMarker() : base(0x1BC3) // teleporter graphic, but we'll make it invisible
        {
            Name = "Duel Spawn Marker";
            Movable = false;
            Visible = false;
        }

        public override void OnSingleClick(Mobile from)
        {
            if (from.AccessLevel >= AccessLevel.GameMaster)
            {
                base.OnSingleClick(from);
                LabelTo(from, "[Duel Spawn Marker]");
            }
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.AccessLevel >= AccessLevel.GameMaster)
            {
                from.SendMessage("This is a duel spawn marker. Players will teleport here.");
            }
        }

        public DuelSpawnMarker(Serial serial) : base(serial)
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
