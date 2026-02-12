using System;
using Server.Items;
using Server.Mobiles;
using Server.Gumps;
using Server.Network;
using Server.Cline;

namespace Server.Items
{
    public class DungeonLeaveMoongate : Item
    {
        [Constructable]
        public DungeonLeaveMoongate() : base(0xF6C) // Moongate graphic
        {
            Movable = false;
            Light = LightType.Circle300;
            Name = "Dungeon Exit";
        }

        public DungeonLeaveMoongate(Serial serial) : base(serial)
        {
        }

        public override bool OnMoveOver(Mobile m)
        {
            if (m is PlayerMobile)
            {
                m.SendGump(new DungeonLeaveConfirmationGump(m, this));
                return false; // Don't allow walking through
            }
            return true;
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

    public class DungeonLeaveConfirmationGump : Gump
    {
        private Mobile m_From;
        private DungeonLeaveMoongate m_Gate;

        public DungeonLeaveConfirmationGump(Mobile from, DungeonLeaveMoongate gate) : base(50, 50)
        {
            m_From = from;
            m_Gate = gate;

            from.CloseGump(typeof(DungeonLeaveConfirmationGump));

            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            AddPage(0);

            AddBackground(0, 0, 400, 200, 9270);

            AddLabel(150, 20, 1152, "Leave Dungeon?");

            AddLabel(50, 60, 1152, "Are you sure you want to leave this dungeon?");
            AddLabel(50, 80, 1152, "You will be teleported outside.");

            AddButton(100, 120, 247, 249, 1, GumpButtonType.Reply, 0); // Yes

            AddButton(200, 120, 242, 244, 0, GumpButtonType.Reply, 0); // No
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (m_From == null || m_From.Deleted || m_Gate == null || m_Gate.Deleted)
                return;

            if (info.ButtonID == 1) // Yes
            {
                string regionName = m_From.Region?.Name ?? "";
                Point3D exitLocation = GetExitLocation(regionName);

                if (exitLocation != Point3D.Zero)
                {
                    m_From.MoveToWorld(exitLocation, Map.Felucca); // Assuming Felucca, adjust if needed
                    m_From.SendMessage("You have left the dungeon " + regionName + ".");

                    // Add sound effect
                    Effects.PlaySound(m_From.Location, m_From.Map, 0x1FE);

                    // Add sparkle effect
                    Effects.SendLocationEffect(new Point3D(exitLocation.X + 1, exitLocation.Y + 1, exitLocation.Z), m_From.Map, 0x3728, 10, 10, 0, 0);

                    // Auto-remount if player has a shrunken mount from dungeon system
                    if (m_From is PlayerMobile pm)
                        AutoRemountOnExit(pm);
                }
                else
                {
                    m_From.SendMessage("Unable to determine exit location.");
                }
            }
            // If No or closed, do nothing
        }

        private Point3D GetExitLocation(string regionName)
        {
            switch (regionName.ToLower())
            {
                case "covetous": return new Point3D(2499, 917, 0);
                case "deceit": return new Point3D(4111, 431, 5);
                case "despise": return new Point3D(1297, 1081, 0);
                case "destard": return new Point3D(1176, 2636, 0);
                case "hythloth": return new Point3D(4722, 3813, 0);
                case "shame": return new Point3D(513, 1570, 0);
                case "wrong": return new Point3D(2041, 216, 14);
                case "terathnkeep":
                case "terathan keep": return new Point3D(5426, 3122, -74);
                case "fire": return new Point3D(5758, 2908, 15);
                case "orc cave": return new Point3D(1015, 1434, 0);
                case "khaldun": return new Point3D(6013, 3784, 30);
                default: return Point3D.Zero;
            }
        }

        private void AutoRemountOnExit(PlayerMobile pm)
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

        private ShrinkItem FindShrunkenMount(PlayerMobile pm)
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
    }
}
