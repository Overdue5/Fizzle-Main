using System;
using Server;
using Server.Mobiles;
using Server.Gumps;
using Server.Network;
using Server.Prompts;

namespace Server.Items
{
    public class Skindye2Weeks : Item
    {
        [Constructable]
        public Skindye2Weeks() : base(0xEFF)
        {
            Name = "Skindye (2 Weeks)";
            Hue = 1150;
        }

        public Skindye2Weeks(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
            {
                if (pm.Backpack == null || !IsChildOf(pm.Backpack))
                {
                    pm.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                    return;
                }

                pm.Prompt = new SkinHuePrompt(pm, this, TimeSpan.FromDays(14));
            }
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

    public class Skindye1Month : Item
    {
        [Constructable]
        public Skindye1Month() : base(0xEFF)
        {
            Name = "Skindye (1 Month)";
            Hue = 1150;
        }

        public Skindye1Month(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
            {
                if (pm.Backpack == null || !IsChildOf(pm.Backpack))
                {
                    pm.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                    return;
                }

                pm.Prompt = new SkinHuePrompt(pm, this, TimeSpan.FromDays(30));
            }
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

    public class PermanentSkindye : Item
    {
        [Constructable]
        public PermanentSkindye() : base(0xEFF)
        {
            Name = "Permanent Skindye";
            Hue = 1150;
        }

        public PermanentSkindye(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
            {
                if (pm.Backpack == null || !IsChildOf(pm.Backpack))
                {
                    pm.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                    return;
                }

                pm.Prompt = new SkinHuePrompt(pm, this, TimeSpan.Zero);
            }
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

    public class SkindyeRestorer : Item
    {
        [Constructable]
        public SkindyeRestorer() : base(0xEFF)
        {
            Name = "Skindye Restorer";
            Hue = 1151;
        }

        public SkindyeRestorer(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from is PlayerMobile pm)
            {
                if (pm.Backpack == null || !IsChildOf(pm.Backpack))
                {
                    pm.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                    return;
                }

                if (pm.OriginalHue == 0)
                {
                    pm.SendMessage("You have no stored original skin hue.");
                    return;
                }

                pm.Hue = pm.OriginalHue;
                pm.SendMessage("Your skin hue has been restored.");
                Delete();
            }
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

    public class SkinHuePrompt : Prompt
    {
        private PlayerMobile m_Owner;
        private Item m_Dye;
        private TimeSpan m_Duration;

        private static readonly int[] SkinHues = new int[]
        {
            1001, 1002, 1003, 1007, 1008, 1009, 1010, 1011, 1014, 1015,
            1016, 1017, 1018, 1021, 1022, 1023, 1024, 1025, 1028, 1029,
            1030, 1031, 1034, 1035, 1036, 1037, 1038, 1041, 1042, 1043,
            1044, 1045, 1048, 1049, 1050, 1051, 1054, 1055, 1056, 1057,
            1058, 1061, 1062, 1063, 1064, 1065, 1068, 1069, 1070, 1071
        };

        public SkinHuePrompt(PlayerMobile owner, Item dye, TimeSpan duration)
        {
            m_Owner = owner;
            m_Dye = dye;
            m_Duration = duration;
        }

        public override void OnResponse(Mobile from, string text)
        {
            if (from != m_Owner || m_Dye == null || m_Dye.Deleted)
                return;

            if (!int.TryParse(text, out int hue))
            {
                m_Owner.SendMessage("Invalid hue number. Please enter a valid skin hue.");
                m_Owner.Prompt = new SkinHuePrompt(m_Owner, m_Dye, m_Duration);
                return;
            }



            if (m_Owner.OriginalHue == 0)
                m_Owner.OriginalHue = m_Owner.Hue;

            m_Owner.Hue = hue;

            if (m_Duration > TimeSpan.Zero)
            {
                Timer.DelayCall(m_Duration, new TimerStateCallback(RestoreHue), m_Owner);
                m_Owner.SendMessage($"Your skin hue has been changed for {m_Duration.TotalDays} days.");
            }
            else
            {
                m_Owner.SendMessage("Your skin hue has been permanently changed.");
            }

            m_Dye.Delete();
        }

        public override void OnCancel(Mobile from)
        {
            if (from == m_Owner)
                m_Owner.SendMessage("Skin dye cancelled.");
        }

        private void RestoreHue(object state)
        {
            PlayerMobile pm = (PlayerMobile)state;
            if (pm != null && pm.OriginalHue != 0)
            {
                pm.Hue = pm.OriginalHue;
                pm.SendMessage("Your skin hue has been restored.");
            }
        }
    }
}
