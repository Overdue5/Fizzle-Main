using System;
using System.Collections.Generic;
using System.IO;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;
using Server.Multis;
using Server.Gumps;
using Server.Commands;
using Server.Network;

namespace Server.Custom
{
    /// <summary>
    /// LineOfSightBlocker - Blocks spell casting through specific objects
    /// Players will see "Object cannot be seen" when trying to cast through blocking items
    /// </summary>
    public static class LineOfSightBlocker
    {
        // List of item types that block line of sight for spells (dynamic items)
        private static readonly List<Type> _blockingTypes = new List<Type>
        {
            typeof(Barrel),          // Standard barrel
            typeof(FillableBarrel),  // Fillable barrel
            typeof(TrashBarrel),     // Trash barrel
            typeof(ClosedBarrel),    // Closed barrel
            typeof(WaterBarrel),     // Water barrel
            typeof(UnfinishedBarrel),// Unfinished barrel
            typeof(WoodenBox),       // Wooden box
            typeof(WoodenChest),     // Wooden chest
            typeof(MetalChest),      // Metal chest
            typeof(Counter),         // Counter (table)
            typeof(SmallCrate),      // Small wooden crate
            typeof(MediumCrate),     // Medium wooden crate
            typeof(LargeCrate),      // Large wooden crate
            typeof(FillableSmallCrate), // Fillable small crate
            typeof(FillableLargeCrate), // Fillable large crate
            typeof(LargeStoneTableEastAddon),   // Large stone table (east)
            typeof(LargeStoneTableSouthAddon),  // Large stone table (south)
            typeof(MediumStoneTableEastAddon),  // Medium stone table (east)
            typeof(MediumStoneTableSouthAddon), // Medium stone table (south)
            typeof(FancyElvenTableEastAddon),   // Fancy elven table (east)
            typeof(FancyElvenTableSouthAddon),  // Fancy elven table (south)
            typeof(OrnateElvenTableEastAddon),  // Ornate elven table (east)
            typeof(OrnateElvenTableSouthAddon), // Ornate elven table (south)
            typeof(AlchemistTableEastAddon),    // Alchemist table (east)
            typeof(AlchemistTableSouthAddon)    // Alchemist table (south)
        };

        // List of static item IDs that block line of sight (can be modified at runtime)
        private static readonly HashSet<int> _blockingStaticIDs = new HashSet<int>();
        
        private static readonly string _configPath = Path.Combine(Core.BaseDirectory, "Output", "Custom", "LineOfSightBlockers.cfg");
        private static bool _initialized = false;

        /// <summary>
        /// Initialize the blocking system and load saved IDs
        /// </summary>
        public static void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;
            LoadStaticIDs();
        }

        /// <summary>
        /// Load custom static IDs from config file
        /// </summary>
        public static void LoadStaticIDs()
        {
            // Add default static IDs first
            AddDefaultStaticIDs();

            // Then load custom ones from file
            if (!File.Exists(_configPath))
                return;

            try
            {
                using (StreamReader reader = new StreamReader(_configPath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                            continue;

                        if (int.TryParse(line, out int id))
                        {
                            _blockingStaticIDs.Add(id);
                        }
                        else if (line.StartsWith("0x") && int.TryParse(line.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out int hexId))
                        {
                            _blockingStaticIDs.Add(hexId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading LineOfSightBlocker config: " + ex.Message);
            }
        }

        /// <summary>
        /// Save custom static IDs to config file
        /// </summary>
        public static void SaveStaticIDs()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_configPath));
                
                using (StreamWriter writer = new StreamWriter(_configPath))
                {
                    writer.WriteLine("# Line of Sight Blocker Static IDs");
                    writer.WriteLine("# Add one ID per line (decimal or hex with 0x prefix)");
                    writer.WriteLine("#");
                    
                    foreach (int id in _blockingStaticIDs)
                    {
                        writer.WriteLine(id);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving LineOfSightBlocker config: " + ex.Message);
            }
        }

        /// <summary>
        /// Add default static IDs to the blocking list
        /// </summary>
        private static void AddDefaultStaticIDs()
        {
            // Barrel static IDs
            AddStaticIDRange(0xE77, 0xE78); // Barrels
            AddStaticIDRange(0x1EB1, 0x1EB4); // Barrel parts/lids
            AddStaticIDRange(0x9A8, 0x9AC); // Wooden boxes/crates
            AddStaticIDRange(0xE3C, 0xE43); // Various crates
            AddStaticIDRange(0xE7D, 0xE80); // Wooden boxes
            AddStaticIDRange(0x9AA, 0x9AB); // Wooden/Metal boxes
            AddStaticIDRange(0xE41, 0xE42); // Metal chests
            AddStaticIDRange(0x2811, 0x2814); // Foot lockers, finished chests
            AddStaticIDRange(0x280B, 0x2810); // Various wooden chests
            
            // Counter IDs
            _blockingStaticIDs.Add(0x2878);
            _blockingStaticIDs.Add(0x2879);
            _blockingStaticIDs.Add(0x2880);
        }

        private static void AddStaticIDRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
                _blockingStaticIDs.Add(i);
        }

        /// <summary>
        /// Add a static ID to the blocking list
        /// </summary>
        public static void AddStaticID(int id)
        {
            _blockingStaticIDs.Add(id);
            SaveStaticIDs();
        }

        /// <summary>
        /// Remove a static ID from the blocking list
        /// </summary>
        public static void RemoveStaticID(int id)
        {
            _blockingStaticIDs.Remove(id);
            SaveStaticIDs();
        }

        /// <summary>
        /// Get all blocking static IDs
        /// </summary>
        public static IEnumerable<int> GetStaticIDs()
        {
            return _blockingStaticIDs;
        }

        /// <summary>
        /// Checks if the given type is a blocking type
        /// </summary>
        public static bool IsBlockingType(Type type)
        {
            if (type == null)
                return false;

            foreach (var blockingType in _blockingTypes)
            {
                if (blockingType.IsAssignableFrom(type))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if a static ID is blocking
        /// </summary>
        public static bool IsBlockingStaticID(int itemID)
        {
            return _blockingStaticIDs.Contains(itemID);
        }

        /// <summary>
        /// Checks if there's a blocking object between the caster and target
        /// </summary>
        public static bool HasBlockingObject(Mobile caster, object target)
        {
            if (caster == null || target == null || caster.Map == null)
                return false;

            Point3D targetLoc;
            Map map = caster.Map;

            // Get target location based on target type
            if (target is Mobile mobile)
            {
                targetLoc = mobile.Location;
                map = mobile.Map;
            }
            else if (target is Item item)
            {
                targetLoc = item.GetWorldLocation();
                map = item.Map;
            }
            else if (target is LandTarget land)
            {
                targetLoc = land.Location;
            }
            else if (target is StaticTarget staticTarget)
            {
                targetLoc = staticTarget.Location;
            }
            else if (target is IPoint3D point)
            {
                targetLoc = new Point3D(point);
            }
            else
            {
                return false;
            }

            // Make sure we're on the same map
            if (map != caster.Map)
                return false;

            return HasBlockingObject(caster, targetLoc, map);
        }

        /// <summary>
        /// Checks if there's a blocking object between the caster and a specific location
        /// </summary>
        public static bool HasBlockingObject(Mobile caster, Point3D targetLoc, Map map)
        {
            if (caster == null || map == null)
                return false;

            Point3D casterLoc = caster.Location;

            // Check along the line using Bresenham's line algorithm
            // This ensures we check all tiles that the line passes through
            foreach (Point2D point in GetLinePoints(casterLoc.X, casterLoc.Y, targetLoc.X, targetLoc.Y))
            {
                // Check dynamic items at this position
                IPooledEnumerable items = map.GetItemsInRange(new Point3D(point.X, point.Y, 0), 0);

                foreach (Item item in items)
                {
                    if (item == null || item.Deleted)
                        continue;

                    // Check if this item type blocks line of sight
                    if (!IsBlockingType(item.GetType()))
                        continue;

                    Point3D itemLoc = item.GetWorldLocation();

                    // Check if the item is at this tile position
                    if (itemLoc.X == point.X && itemLoc.Y == point.Y)
                    {
                        // Z-level check - item should be within reasonable height range
                        // Barrel height is typically around 20 units
                        int itemZ = itemLoc.Z;
                        int casterZ = casterLoc.Z;
                        int targetZ = targetLoc.Z;

                        // More permissive Z range to catch barrels at different heights
                        int minZ = Math.Min(casterZ, targetZ) - 10;
                        int maxZ = Math.Max(casterZ, targetZ) + 20;

                        if (itemZ >= minZ && itemZ <= maxZ)
                        {
                            items.Free();
                            return true;
                        }
                    }
                }

                items.Free();

                // Check static items at this position
                if (HasBlockingStaticAt(point.X, point.Y, casterLoc.Z, targetLoc.Z, map))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Gets all points along a line using Bresenham's line algorithm
        /// This ensures we check every tile the line passes through
        /// </summary>
        private static IEnumerable<Point2D> GetLinePoints(int x0, int y0, int x1, int y1)
        {
            // Don't include the caster's exact position (they're standing on it)
            // Don't include the target's exact position (they're standing on it)
            
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            int x = x0;
            int y = y0;

            while (true)
            {
                // Skip the caster's position and target's position
                if (!(x == x0 && y == y0) && !(x == x1 && y == y1))
                {
                    yield return new Point2D(x, y);
                }

                if (x == x1 && y == y1)
                    break;

                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y += sy;
                }
            }
        }

        /// <summary>
        /// Checks for blocking static items at a specific position
        /// </summary>
        private static bool HasBlockingStaticAt(int x, int y, int casterZ, int targetZ, Map map)
        {
            StaticTile[] statics = map.Tiles.GetStaticTiles(x, y, true);

            foreach (StaticTile tile in statics)
            {
                // Static tile IDs need to be masked with MaxItemValue
                int itemID = tile.ID & TileData.MaxItemValue;
                
                // Check if this static ID is a blocking type
                if (IsBlockingStaticID(itemID))
                {
                    // Get the item data to calculate proper height
                    ItemData itemData = TileData.ItemTable[itemID];
                    int tileZ = tile.Z;
                    int tileHeight = itemData.CalcHeight;
                    int tileTop = tileZ + tileHeight;

                    // Very permissive Z range - static items block if they're at ground level
                    // or within a reasonable height range of caster/target
                    int minZ = Math.Min(casterZ, targetZ) - 20;
                    int maxZ = Math.Max(casterZ, targetZ) + 30;

                    // Check if the static item is within the Z range
                    // Either the base or the top of the item should be in range
                    if ((tileZ >= minZ && tileZ <= maxZ) || 
                        (tileTop >= minZ && tileTop <= maxZ) ||
                        (tileZ <= minZ && tileTop >= maxZ)) // Item spans across the range
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Validates spell target and sends message if blocked
        /// Call this from spell targeting to check for blocking objects
        /// Returns true if the spell can proceed, false if blocked
        /// </summary>
        public static bool ValidateSpellTarget(Mobile caster, object target)
        {
            if (HasBlockingObject(caster, target))
            {
                caster.SendAsciiMessage("Target cannot be seen");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks if there's a blocking object at a specific position (for movement blocking)
        /// </summary>
        public static bool HasBlockingObjectAt(int x, int y, int z, Map map)
        {
            if (map == null)
                return false;

            // Check dynamic items at this position
            IPooledEnumerable items = map.GetItemsInRange(new Point3D(x, y, z), 0);

            foreach (Item item in items)
            {
                if (item == null || item.Deleted)
                    continue;

                // Check if this item type blocks line of sight
                if (!IsBlockingType(item.GetType()))
                    continue;

                Point3D itemLoc = item.GetWorldLocation();

                // Check if the item is at this tile position
                if (itemLoc.X == x && itemLoc.Y == y)
                {
                    // Z-level check - item should be within reasonable height range
                    int itemZ = itemLoc.Z;
                    
                    // Check if the item is at ground level or slightly above/below
                    if (Math.Abs(itemZ - z) <= 10 || (itemZ <= z && itemZ + 20 >= z))
                    {
                        items.Free();
                        return true;
                    }
                }
            }

            items.Free();

            // Check static items at this position
            StaticTile[] statics = map.Tiles.GetStaticTiles(x, y, true);

            foreach (StaticTile tile in statics)
            {
                // Static tile IDs need to be masked with MaxItemValue
                int itemID = tile.ID & TileData.MaxItemValue;
                
                // Check if this static ID is a blocking type
                if (IsBlockingStaticID(itemID))
                {
                    // Get the item data to calculate proper height
                    ItemData itemData = TileData.ItemTable[itemID];
                    int tileZ = tile.Z;
                    int tileHeight = itemData.CalcHeight;
                    int tileTop = tileZ + tileHeight;

                    // Check if the static item is at the Z level
                    if (Math.Abs(tileZ - z) <= 10 || (tileZ <= z && tileTop >= z) || (tileZ <= z + 5 && tileTop >= z - 5))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    /// <summary>
    /// Command to manage Line of Sight Blockers
    /// </summary>
    public class LoSBlockerCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("LoSBlocker", AccessLevel.GameMaster, new CommandEventHandler(LoSBlocker_OnCommand));
            CommandSystem.Register("AddLoSID", AccessLevel.GameMaster, new CommandEventHandler(AddLoSID_OnCommand));
            CommandSystem.Register("RemoveLoSID", AccessLevel.GameMaster, new CommandEventHandler(RemoveLoSID_OnCommand));
            
            // Initialize the LineOfSightBlocker system
            LineOfSightBlocker.Initialize();
        }

        [Usage("LoSBlocker")]
        [Description("Opens the Line of Sight Blocker management gump.")]
        private static void LoSBlocker_OnCommand(CommandEventArgs e)
        {
            e.Mobile.SendGump(new LoSBlockerGump(e.Mobile));
        }

        [Usage("AddLoSID <id>")]
        [Description("Adds a static item ID to the line of sight blocker list.")]
        private static void AddLoSID_OnCommand(CommandEventArgs e)
        {
            if (e.Length == 0)
            {
                e.Mobile.SendMessage("Usage: [AddLoSID <id>");
                e.Mobile.SendMessage("Or use [AddLoSID with no arguments to target an item.");
                e.Mobile.Target = new AddLoSIDTarget();
                return;
            }

            int id = e.GetInt32(0);
            LineOfSightBlocker.AddStaticID(id);
            e.Mobile.SendMessage($"Added static ID 0x{id:X4} ({id}) to line of sight blockers.");
        }

        [Usage("RemoveLoSID <id>")]
        [Description("Removes a static item ID from the line of sight blocker list.")]
        private static void RemoveLoSID_OnCommand(CommandEventArgs e)
        {
            if (e.Length == 0)
            {
                e.Mobile.SendMessage("Usage: [RemoveLoSID <id>");
                return;
            }

            int id = e.GetInt32(0);
            LineOfSightBlocker.RemoveStaticID(id);
            e.Mobile.SendMessage($"Removed static ID 0x{id:X4} ({id}) from line of sight blockers.");
        }
    }

    /// <summary>
    /// Target to select an item and add its ID to the blocker list
    /// </summary>
    public class AddLoSIDTarget : Target
    {
        public AddLoSIDTarget() : base(12, false, TargetFlags.None)
        {
        }

        protected override void OnTarget(Mobile from, object targeted)
        {
            if (targeted is Item item)
            {
                int id = item.ItemID;
                LineOfSightBlocker.AddStaticID(id);
                from.SendMessage($"Added item ID 0x{id:X4} ({id}) from '{item.Name}' to line of sight blockers.");
                
                // Refresh the gump if it's open
                from.SendGump(new LoSBlockerGump(from));
            }
            else if (targeted is StaticTarget staticTarget)
            {
                int id = staticTarget.ItemID;
                LineOfSightBlocker.AddStaticID(id);
                from.SendMessage($"Added static ID 0x{id:X4} ({id}) to line of sight blockers.");
                
                // Refresh the gump if it's open
                from.SendGump(new LoSBlockerGump(from));
            }
            else
            {
                from.SendMessage("Please target an item or static object.");
            }
        }

        protected override void OnTargetCancel(Mobile from, TargetCancelType cancelType)
        {
            from.SendMessage("Target cancelled.");
        }
    }

    /// <summary>
    /// Gump for managing Line of Sight Blockers
    /// </summary>
    public class LoSBlockerGump : Gump
    {
        private const int EntriesPerPage = 20;
        private int _page;

        public LoSBlockerGump(Mobile from, int page = 0) : base(50, 50)
        {
            _page = page;
            
            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);
            AddBackground(0, 0, 450, 550, 5054);
            AddAlphaRegion(10, 10, 430, 530);

            AddLabel(150, 15, 1152, "Line of Sight Blockers");
            AddLabel(20, 35, 1150, "Static ID List:");

            // Get all static IDs
            List<int> ids = new List<int>(LineOfSightBlocker.GetStaticIDs());
            ids.Sort();

            int totalPages = (ids.Count + EntriesPerPage - 1) / EntriesPerPage;
            if (totalPages == 0) totalPages = 1;
            if (_page >= totalPages) _page = totalPages - 1;
            if (_page < 0) _page = 0;

            int startIndex = _page * EntriesPerPage;
            int endIndex = Math.Min(startIndex + EntriesPerPage, ids.Count);

            int y = 60;
            for (int i = startIndex; i < endIndex; i++)
            {
                int id = ids[i];
                AddLabel(30, y, 1150, $"0x{id:X4}");
                AddLabel(100, y, 1150, $"({id})");
                AddButton(380, y + 3, 4017, 4019, 1000 + i, GumpButtonType.Reply, 0); // Remove button
                y += 22;
            }

            // Page navigation
            AddLabel(200, 520, 1150, $"Page {_page + 1} of {totalPages}");
            
            if (_page > 0)
                AddButton(150, 520, 4014, 4016, 1, GumpButtonType.Reply, 0); // Previous
            
            if (_page < totalPages - 1)
                AddButton(300, 520, 4005, 4007, 2, GumpButtonType.Reply, 0); // Next

            // Action buttons
            AddButton(20, 520, 4005, 4007, 3, GumpButtonType.Reply, 0);
            AddLabel(55, 520, 1150, "Add by Target");

            AddButton(200, 490, 4005, 4007, 4, GumpButtonType.Reply, 0);
            AddLabel(235, 490, 1150, "Refresh");
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;

            if (info.ButtonID == 0) // Close
                return;

            if (info.ButtonID == 1) // Previous page
            {
                from.SendGump(new LoSBlockerGump(from, _page - 1));
                return;
            }

            if (info.ButtonID == 2) // Next page
            {
                from.SendGump(new LoSBlockerGump(from, _page + 1));
                return;
            }

            if (info.ButtonID == 3) // Add by Target
            {
                from.SendMessage("Target an item or static object to add its ID to the blocker list.");
                from.Target = new AddLoSIDTarget();
                return;
            }

            if (info.ButtonID == 4) // Refresh
            {
                from.SendGump(new LoSBlockerGump(from, _page));
                return;
            }

            if (info.ButtonID >= 1000) // Remove button
            {
                List<int> ids = new List<int>(LineOfSightBlocker.GetStaticIDs());
                ids.Sort();
                
                int index = info.ButtonID - 1000;
                if (index >= 0 && index < ids.Count)
                {
                    int id = ids[index];
                    LineOfSightBlocker.RemoveStaticID(id);
                    from.SendMessage($"Removed static ID 0x{id:X4} ({id}) from line of sight blockers.");
                }
                
                from.SendGump(new LoSBlockerGump(from, _page));
                return;
            }
        }
    }

    /// <summary>
    /// Spell target that checks for line of sight blocking objects
    /// Use this as a base class for spell targets that should respect blocking objects
    /// </summary>
    public abstract class BlockingTarget : Target
    {
        protected BlockingTarget(int range, bool allowGround, TargetFlags flags) : base(range, allowGround, flags)
        {
        }

        protected override void OnTarget(Mobile from, object targeted)
        {
            // Check for blocking objects before processing target
            if (!LineOfSightBlocker.ValidateSpellTarget(from, targeted))
            {
                OnTargetBlocked(from, targeted);
                return;
            }

            OnTargetValidated(from, targeted);
        }

        /// <summary>
        /// Called when target is blocked by an object
        /// </summary>
        protected virtual void OnTargetBlocked(Mobile from, object targeted)
        {
            // Target is blocked - message already sent by ValidateSpellTarget
        }

        /// <summary>
        /// Called when target passes validation (no blocking objects)
        /// Override this instead of OnTarget
        /// </summary>
        protected abstract void OnTargetValidated(Mobile from, object targeted);
    }
}
