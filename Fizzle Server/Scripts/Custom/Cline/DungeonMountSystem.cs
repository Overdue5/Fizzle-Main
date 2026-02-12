// DungeonMountSystem.cs - Prevents mounting in dungeons, auto-shrinks mounts on entry
using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Regions;

namespace Server.Cline
{
    public class DungeonMountSystem
    {
        // List of dungeon region names
        private static readonly HashSet<string> DungeonRegions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Covetous", "Deceit", "Despise", "Destard", "Hythloth", "Shame",
            "Wrong", "Terathan Keep", "Fire", "Ice", "Orc Cave", "Spider Cave",
            "Spectre Dungeon", "Blood Dungeon", "Warrior's Guild", "Britain Sewer",
            " Buccaneer's Den Basement", "Covetous Entrance", "Deceit Entrance",
            "Despise Entrance", "Destard Entrance", "Hythloth Entrance", "Shame Entrance",
            "Wrong Entrance", "Terathan Keep Entrance", "Fire Entrance", "Ice Entrance",
            "Orc Cave Entrance", "Spider Cave Entrance", "Spectre Dungeon Entrance",
            "Blood Dungeon Entrance", "Britain Sewer Entrance", "Buccaneer's Den Basement Entrance",
            "Doom", "Doom Gauntlet"
        };

        public static void Initialize()
        {
            // System disabled - no mount restrictions in dungeons
            return;

            EventSink.Login += EventSink_Login;
            // Hook into movement to catch region changes
            EventSink.Movement += EventSink_Movement;

            // AGGRESSIVE CHECK: Check every 1 second for mounted players in dungeons
            Timer.DelayCall(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1), () =>
            {
                CheckAllPlayersForDungeonMounting();
            });
        }

        // Track previous regions for each player
        private static readonly Dictionary<PlayerMobile, Region> PreviousRegions = new Dictionary<PlayerMobile, Region>();

        private static void EventSink_Login(LoginEventArgs e)
        {
            Mobile m = e.Mobile;
            if (m is PlayerMobile pm)
            {
                // Check if player is in a dungeon on login
                Timer.DelayCall(TimeSpan.FromSeconds(1), () => CheckDungeonMount(pm));
            }
        }

        private static void EventSink_Movement(MovementEventArgs e)
        {
            Mobile m = e.Mobile;
            if (!(m is PlayerMobile pm)) return;

            Region currentRegion = pm.Region;

            // Track previous region first
            if (!PreviousRegions.TryGetValue(pm, out Region previousRegion))
            {
                PreviousRegions[pm] = currentRegion;
            }

            // ALWAYS CHECK: If player is in dungeon and mounted, shrink mount immediately
            if (IsDungeonRegion(currentRegion) && pm.Mounted && !IsExemptFromDungeonRestrictions(pm))
            {
                ShrinkMountOnEntry(pm);
                PreviousRegions[pm] = currentRegion;
                return;
            }

            // Check if region changed
            if (previousRegion != currentRegion)
            {
                bool wasInDungeon = IsDungeonRegion(previousRegion);
                bool nowInDungeon = IsDungeonRegion(currentRegion);

                if (!wasInDungeon && nowInDungeon)
                {
                    // Player entered a dungeon - force check for mounting
                    if (pm.Mounted && !IsExemptFromDungeonRestrictions(pm))
                    {
                        ShrinkMountOnEntry(pm);
                    }
                }
                else if (wasInDungeon && !nowInDungeon)
                {
                    // Player left a dungeon - auto-mount if they have a shrunken mount
                    // Add a small delay to ensure region change is fully processed
                    Timer.DelayCall(TimeSpan.FromMilliseconds(100), () => AutoMountOnExit(pm));
                }
            }

            // Update previous region
            PreviousRegions[pm] = currentRegion;
        }

        private static void CheckDungeonMount(PlayerMobile pm)
        {
            if (pm == null || pm.Deleted) return;

            Region currentRegion = pm.Region;
            if (IsDungeonRegion(currentRegion) && pm.Mounted)
            {
                ShrinkMountOnEntry(pm);
            }
        }

        public static bool IsDungeonRegion(Region region)
        {
            if (region == null) return false;

            // Check if the region name matches any dungeon
            string regionName = region.Name ?? "";
            return DungeonRegions.Contains(regionName) ||
                   regionName.Contains("Dungeon") ||
                   regionName.Contains("Cave") ||
                   regionName.Contains("Keep") ||
                   regionName.Contains("Sewer");
        }

        // Check if player should be exempt from dungeon mount restrictions (Owner+ staff)
        public static bool IsExemptFromDungeonRestrictions(PlayerMobile pm)
        {
            return pm != null && pm.AccessLevel >= AccessLevel.Owner;
        }

        private static void ShrinkMountOnEntry(PlayerMobile pm)
        {
            if (pm == null || pm.Deleted || !pm.Mounted) return;

            // Skip if player is exempt from dungeon restrictions
            if (IsExemptFromDungeonRestrictions(pm)) return;

            IMount mount = pm.Mount;
            if (mount == null) return;

            BaseCreature bc = mount as BaseCreature;
            if (bc == null) return;

            // If player already has a shrunken mount, remove it first
            ShrinkItem existingMount = FindShrunkenMount(pm);
            if (existingMount != null)
            {
                // Remove the old shrunken mount
                existingMount.Pet?.Delete(); // Delete the stored mount
                existingMount.Delete(); // Remove the item
                // Don't show message here - silent cleanup
            }

            // Create shrunken mount item for the current mount
            ShrinkItem shrinkItem = new ShrinkItem(bc);
            shrinkItem.DungeonLocked = true; // Custom flag to prevent unshrinking in dungeons

            if (pm.Backpack != null && pm.Backpack.TryDropItem(pm, shrinkItem, false))
            {
                pm.SendMessage(0, "Your mount has been stabled for dungeon exploration.");
                // Dismount and store mount on internal map (temporary storage)
                mount.Rider = null; // Dismount the player
                bc.MoveToWorld(new Point3D(0, 0, 0), Map.Internal); // Move to temporary storage
                bc.ControlOrder = OrderType.Stay; // Keep it from wandering
            }
            else
            {
                pm.SendMessage(33, "Unable to stable your mount - make room in your backpack.");
            }
        }

        private static bool HasShrunkenMount(PlayerMobile pm)
        {
            if (pm.Backpack == null) return false;

            foreach (Item item in pm.Backpack.Items)
            {
                if (item is ShrinkItem shrinkItem && shrinkItem.DungeonLocked)
                {
                    return true;
                }
            }
            return false;
        }

        // Called when player tries to unshrink a mount - DISABLED
        public static bool CanUnshrinkInDungeon(PlayerMobile pm, ShrinkItem shrinkItem)
        {
            // System disabled - allow unshrinking in dungeons
            return true;

            if (shrinkItem.DungeonLocked && IsDungeonRegion(pm.Region))
            {
                pm.SendMessage(33, "You cannot unshrink mounts while inside a dungeon.");
                return false;
            }
            return true;
        }

        // Prevent mounting in dungeons - DISABLED
        public static bool CanMountInDungeon(PlayerMobile pm, BaseCreature mount)
        {
            // System disabled - allow mounting in dungeons
            return true;

            if (IsDungeonRegion(pm.Region) && !IsExemptFromDungeonRestrictions(pm))
            {
                pm.SendMessage(33, "You cannot mount animals while inside a dungeon.");
                return false;
            }
            return true;
        }

        // Force dismount if somehow mounted in dungeon
        private static void DismountIfInDungeon(PlayerMobile pm)
        {
            if (pm.Mounted && IsDungeonRegion(pm.Region))
            {
                ShrinkMountOnEntry(pm);
            }
        }

        // Auto-mount when leaving dungeon
        private static void AutoMountOnExit(PlayerMobile pm)
        {
            if (pm == null || pm.Deleted || pm.Mounted) return;

            ShrinkItem shrunkenMount = FindShrunkenMount(pm);
            if (shrunkenMount == null) return;

            // If player is dead, don't mount - the mount dies with them
            if (!pm.Alive)
            {
                // Kill the mount if it exists
                if (shrunkenMount.Pet != null && !shrunkenMount.Pet.Deleted)
                {
                    shrunkenMount.Pet.Kill();
                }
                shrunkenMount.Delete(); // Remove the shrunken item
                pm.SendMessage(33, "Your mount has died in the dungeon.");
                return;
            }

            // Try to unshrink and mount the pet
            if (shrunkenMount.Pet != null && !shrunkenMount.Pet.Deleted)
            {
                if (shrunkenMount.Pet.SetControlMaster(pm))
                {
                    shrunkenMount.Pet.MoveToWorld(pm.Location, pm.Map);
                    shrunkenMount.Pet.ControlTarget = pm;
                    shrunkenMount.Pet.ControlOrder = OrderType.Follow;

                    // Auto-mount the player by simulating double-click on the mount
                    try
                    {
                        // Simulate the player double-clicking the mount to mount it
                        shrunkenMount.Pet.OnDoubleClick(pm);
                        // Silent auto-mount - no message
                        shrunkenMount.Delete(); // Remove the shrunken item
                    }
                    catch
                    {
                        // Silent failure - no message
                    }
                }
                else
                {
                    pm.SendMessage(33, "Failed to recall your mount.");
                }
            }
            else
            {
                // Pet is lost, remove the item
                shrunkenMount.Delete();
                pm.SendMessage(33, "Your mount could not be found.");
            }
        }

        private static ShrinkItem FindShrunkenMount(PlayerMobile pm)
        {
            if (pm.Backpack == null) return null;

            foreach (Item item in pm.Backpack.Items)
            {
                if (item is ShrinkItem shrinkItem && shrinkItem.DungeonLocked)
                {
                    return shrinkItem;
                }
            }
            return null;
        }

        // Periodic check for all players mounted in dungeons
        private static void CheckAllPlayersForDungeonMounting()
        {
            try
            {
                foreach (Mobile m in World.Mobiles.Values)
                {
                    if (m is PlayerMobile pm && pm.Mounted && IsDungeonRegion(pm.Region) && !IsExemptFromDungeonRestrictions(pm))
                    {
                        // Player is mounted in a dungeon - force dismount (unless exempt)
                        ShrinkMountOnEntry(pm);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DungeonMountSystem check error: {ex.Message}");
            }
        }
    }

    // Extend ShrinkItem to support dungeon locking
    public class ShrinkItem : Item
    {
        private BaseCreature m_Pet;
        private bool m_DungeonLocked;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool DungeonLocked
        {
            get => m_DungeonLocked;
            set => m_DungeonLocked = value;
        }

        // Public property to access the pet
        public BaseCreature Pet => m_Pet;

        public ShrinkItem(BaseCreature pet) : base(GetItemID(pet))
        {
            m_Pet = pet;
            m_DungeonLocked = false;
            Name = "a shrunken mount";
            Weight = 1.0;
            Hue = pet.Hue; // Hue the item if the mount is hued
            LootType = LootType.Regular; // Make it not blessed
        }

        private static int GetItemID(BaseCreature pet)
        {
            string petName = pet.Name?.ToLower() ?? "";

            if (petName.Contains("llama")) return 0x20F6;
            if (petName.Contains("ostard")) return 0x2135;
            if (petName.Contains("orn")) return 0x2137;
            if (petName.Contains("polar bear") || petName.Contains("polarbear")) return 0x20E1;
            if (petName.Contains("zostrich")) return 0x3EA4;

            // Default item ID
            return 0x2120;
        }

        public ShrinkItem(Serial serial) : base(serial) { }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
            {
                // System disabled - allow unshrinking in dungeons
                // Check if player can unshrink in current region
                if (!DungeonMountSystem.CanUnshrinkInDungeon(pm, this))
                    return;

                // Original unshrink logic here
                if (m_Pet != null && !m_Pet.Deleted)
                {
                    if (m_Pet.SetControlMaster(pm))
                    {
                        m_Pet.MoveToWorld(pm.Location, pm.Map);
                        m_Pet.ControlTarget = pm;
                        m_Pet.ControlOrder = OrderType.Follow;

                        pm.SendMessage("Your pet has been resurrected.");
                        this.Delete();
                    }
                    else
                    {
                        pm.SendMessage("You cannot unshrink this pet here.");
                    }
                }
                else
                {
                    pm.SendMessage("This pet has been lost.");
                    this.Delete();
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(1); // version
            writer.Write(m_Pet);
            writer.Write(m_DungeonLocked);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_Pet = reader.ReadMobile() as BaseCreature;
            if (version >= 1)
                m_DungeonLocked = reader.ReadBool();
        }
    }
}
