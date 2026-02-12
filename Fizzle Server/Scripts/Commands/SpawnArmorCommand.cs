using System;
using Server.Items;
using Server.Mobiles;

namespace Server.Commands
{
    public class SpawnArmorCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("spawnarmor", AccessLevel.GameMaster, new CommandEventHandler(SpawnArmor_OnCommand));
        }

        [Usage("spawnarmor")]
        [Description("Spawns NPCs wearing different armor sets to display AR values")]
        public static void SpawnArmor_OnCommand(CommandEventArgs e)
        {
            Mobile from = e.Mobile;
            Map map = from.Map;

            if (map == null)
                return;

            // Define the ore types, names, and their correct AR values (per piece * 6 for full set)
            var oreTypes = new (CraftResource resource, string name, int arPerPiece)[]
            {
                (CraftResource.Iron, "Iron", 28),
                (CraftResource.DullCopper, "Dull Copper", 34),
                (CraftResource.ShadowIron, "Tin", 36),
                (CraftResource.Copper, "Copper", 36),
                (CraftResource.Bronze, "Bronze", 36),
                (CraftResource.Gold, "Gold", 38),
                (CraftResource.Agapite, "Agapite", 39),
                (CraftResource.Verite, "Verite", 40),
                (CraftResource.Valorite, "Valorite", 42),
                (CraftResource.Silver, "Silver", 44),
                (CraftResource.BloodRock, "Blood Rock", 46),
                (CraftResource.BlackRock, "Black Rock", 48),
                (CraftResource.Jade, "Jade", 50),
                (CraftResource.Ruby, "Ruby", 52),
                (CraftResource.Wisteria, "Wisteria", 58)
            };

            // Starting position - in front of the caller
            int startX = from.X;
            int startY = from.Y + 2;
            int z = from.Z;

            from.SendMessage("Spawning armor display NPCs...");

            for (int i = 0; i < oreTypes.Length; i++)
            {
                var ore = oreTypes[i];
                
                // Create a human NPC
                Humanoid human = new Humanoid();
                human.Name = $"{ore.name} Armor";
                human.Title = "";
                human.Body = 400; // Male body
                human.Hue = 0;
                
                // Position in a line
                int x = startX + (i * 2); // 2 tiles apart
                int y = startY;
                
                // Make sure the location is valid
                if (!map.CanSpawnMobile(x, y, z))
                {
                    // Try to find valid Z
                    int newZ = map.GetAverageZ(x, y);
                    if (map.CanSpawnMobile(x, y, newZ))
                        z = newZ;
                    else
                        continue; // Skip if can't spawn
                }
                
                human.MoveToWorld(new Point3D(x, y, z), map);
                
                // Create and equip full platemail set
                BaseArmor[] armorSet = CreatePlatemailSet(ore.resource);
                
                foreach (BaseArmor armor in armorSet)
                {
                    if (armor != null)
                    {
                        armor.Movable = false;
                        human.AddItem(armor);
                    }
                }
                
                // Calculate total AR (AR per piece * 6 pieces)
                int totalAR = ore.arPerPiece * 6;
                
                // Set the title to show AR
                human.Title = $"[AR: {totalAR}]";
                
                // Make them frozen in place (but not invulnerable)
                human.Frozen = true;
                
                // Equip a weapon so they look complete
                human.AddItem(new Longsword { Movable = false });
            }
            
            from.SendMessage($"Spawned {oreTypes.Length} NPCs wearing different armor sets.");
        }
        
        private static BaseArmor[] CreatePlatemailSet(CraftResource resource)
        {
            BaseArmor[] set = new BaseArmor[6];
            
            // Create platemail pieces based on resource
            set[0] = CreateArmor(new PlateHelm(), resource);
            set[1] = CreateArmor(new PlateGorget(), resource);
            set[2] = CreateArmor(new PlateChest(), resource);
            set[3] = CreateArmor(new PlateArms(), resource);
            set[4] = CreateArmor(new PlateGloves(), resource);
            set[5] = CreateArmor(new PlateLegs(), resource);
            
            return set;
        }
        
        private static BaseArmor CreateArmor(BaseArmor armor, CraftResource resource)
        {
            armor.Resource = resource;
            armor.Quality = ArmorQuality.Regular;
            armor.ProtectionLevel = ArmorProtectionLevel.Regular;
            return armor;
        }
    }
    
    // Simple humanoid class for displaying armor
    public class Humanoid : BaseCreature
    {
        [Constructable]
        public Humanoid() : base(AIType.AI_Melee, FightMode.None, 10, 1, 0.2, 0.4)
        {
            InitStats(100, 100, 25);
            
            SpeechHue = Utility.RandomDyedHue();
            Hue = Utility.RandomSkinHue();
            
            if (Female = Utility.RandomBool())
            {
                Body = 0x191;
                Name = NameList.RandomName("female");
            }
            else
            {
                Body = 0x190;
                Name = NameList.RandomName("male");
            }
        }
        
        public Humanoid(Serial serial) : base(serial)
        {
        }
        
        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }
        
        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}