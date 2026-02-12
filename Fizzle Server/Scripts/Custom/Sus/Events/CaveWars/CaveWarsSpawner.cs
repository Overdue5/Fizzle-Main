using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWarsSpawner : Item
    {
        [Constructable]
        public CaveWarsSpawner() : base(0x1F13) // Brazier item ID
        {
            Name = "CaveWars Monster Spawner";
            Movable = false;
            Hue = 1153; // Purple hue to match event theme
            Visible = false; // Hidden in game
        }

        // Method to spawn monsters when overtime starts
        public void SpawnMonsters()
        {
            if (Deleted)
                return;

            // Spawn 1-2 monsters of 5 different types
            var monsterTypes = new Type[]
            {
                typeof(Ogre),
                typeof(OgreLord),
                typeof(Troll),
                typeof(Cyclops),
                typeof(GiantSpider)
            };

            var random = new Random();
            var numMonsters = random.Next(1, 3); // 1 or 2 monsters

            for (int i = 0; i < numMonsters; i++)
            {
                var monsterType = monsterTypes[random.Next(monsterTypes.Length)];
                var monster = Activator.CreateInstance(monsterType) as BaseCreature;

                if (monster != null)
                {
                    // Set damage to 20-30
                    monster.SetDamage(20, 30);

                    // Set some basic properties
                    monster.FightMode = FightMode.Closest;
                    monster.Home = Location;
                    monster.RangeHome = 10;

                    // Spawn near the spawner
                    var spawnLoc = new Point3D(
                        Location.X + random.Next(-2, 3),
                        Location.Y + random.Next(-2, 3),
                        Location.Z
                    );

                    monster.MoveToWorld(spawnLoc, Map);

                    // Make the monster aggressive toward nearby players
                    Timer.DelayCall(TimeSpan.FromSeconds(1), () =>
                    {
                        if (!monster.Deleted)
                        {
                            // Find CaveWars participants in range
                            var mobilesInRange = monster.GetMobilesInRange(20);
                            var players = new System.Collections.Generic.List<PlayerMobile>();

                            foreach (var mobile in mobilesInRange)
                            {
                                if (mobile is PlayerMobile pm)
                                {
                                    // Check if this player is a CaveWars participant
                                    bool isParticipant = false;
                                    foreach (var cp in CaveWars.Participants)
                                    {
                                        if (cp.Player == pm)
                                        {
                                            isParticipant = true;
                                            break;
                                        }
                                    }

                                    if (isParticipant)
                                    {
                                        players.Add(pm);
                                    }
                                }
                            }

                            if (players.Count > 0)
                            {
                                var target = players[random.Next(players.Count)];
                                monster.Combatant = target;
                            }
                        }
                    });
                }
            }
        }

        public CaveWarsSpawner(Serial serial) : base(serial)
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
