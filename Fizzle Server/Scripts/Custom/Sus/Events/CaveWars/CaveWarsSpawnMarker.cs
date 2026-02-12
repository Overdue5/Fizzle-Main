using System;
using Server;
using Server.Items;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWarsSpawnMarker : Item
    {
        [Constructable]
        public CaveWarsSpawnMarker() : base(0x1BC3) // Wooden shield item ID
        {
            Name = "CaveWars Spawn Point";
            Movable = false;
            Hue = 1153; // Purple hue to match event theme
            Visible = false; // Hidden in game
        }

        // Method to get all spawn markers in the world
        public static Point3D[] GetSpawnPoints()
        {
            var spawnPoints = new System.Collections.Generic.HashSet<Point3D>();

            foreach (var item in World.Items.Values)
            {
                if (item is CaveWarsSpawnMarker marker && !marker.Deleted)
                {
                    spawnPoints.Add(marker.Location);
                }
            }

            return new System.Collections.Generic.List<Point3D>(spawnPoints).ToArray();
        }

        public CaveWarsSpawnMarker(Serial serial) : base(serial)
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
