using System;
using Server.Mobiles;
using Server.Targeting;
using Server.Network;

namespace Server.Items
{
    public class SpecialRope : Item
    {
        private DateTime m_LastUsed;

        [Constructable]
        public SpecialRope() : base(0x14F8)
        {
            Name = "Special Rope";
            Hue = 1153; // Light blue hue for magic
            Weight = 2.0;
            m_LastUsed = DateTime.MinValue;
        }

        public SpecialRope(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                return;
            }

            if (DateTime.UtcNow < m_LastUsed + TimeSpan.FromSeconds(15))
            {
                TimeSpan remaining = (m_LastUsed + TimeSpan.FromSeconds(15)) - DateTime.UtcNow;
                from.SendMessage($"You must wait {remaining.TotalSeconds:F1} seconds before using the rope again.");
                return;
            }

            from.SendMessage("Select a location to teleport to.");
            from.Target = new RopeTarget(this);
            from.Animate(12, 5, 1, true, false, 0); // Fishing animation
        }

        private class RopeTarget : Target
        {
            private readonly SpecialRope m_Rope;

            public RopeTarget(SpecialRope rope) : base(10, true, TargetFlags.None)
            {
                m_Rope = rope;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (targeted is IPoint3D p)
                {
                    Point3D loc = new Point3D(p);
                    Map map = from.Map;

                    if (map == null || !map.CanSpawnMobile(loc))
                    {
                        from.SendLocalizedMessage(501942); // That location is blocked.
                        return;
                    }

                    if (from.InRange(loc, 20))
                    {
                        from.SendMessage("You begin to swing the rope...");
                        from.Animate(12, 5, 1, true, false, 0); // Fishing animation

                        // Add effect
                        Effects.SendLocationEffect(from.Location, from.Map, 0x376A, 10, 1); // Sparkle effect
                        from.PlaySound(0x1FD); // Teleport sound

                        Timer.DelayCall(TimeSpan.FromSeconds(3.0), () =>
                        {
                            if (from.Alive && from.Map == map)
                            {
                                from.MoveToWorld(loc, map);
                                from.SendMessage("You teleport to the target location.");
                                Effects.SendLocationEffect(loc, map, 0x376A, 10, 1);
                                from.PlaySound(0x1FD);
                                m_Rope.m_LastUsed = DateTime.UtcNow;
                            }
                        });
                    }
                    else
                    {
                        from.SendMessage("The location is too far away. Maximum range is 20 tiles.");
                    }
                }
                else
                {
                    from.SendLocalizedMessage(501976); // Invalid target.
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            writer.Write(m_LastUsed);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_LastUsed = reader.ReadDateTime();
        }
    }
}
