using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;
using Server.Multis;
using Server.Targeting;

namespace Server.Items
{
    public class PersonalRareDyeTub : DyeTub
    {
        private int m_Charges;

        private static int[] m_RareHues = new int[]
        {
            1102, 1107, 1108, 1109, 1110, 1112, 1114, 1115, 1116, 1117,
            1118, 1119, 1120, 1121, 1122, 1123, 1124, 1125, 1126, 1127,
            1128, 1129, 1130, 1131, 1132, 1133, 1134, 1135, 1136, 1137,
            1138, 1139, 1140, 1141, 1142, 1143, 1144, 1145, 1146, 1147,
            1148, 1149, 1150, 1151, 1152, 1153, 1154, 1155, 1156, 1157,
            1158, 1159, 1160, 1161, 1162, 1163, 1164, 1165, 1166, 1167,
            1168, 1169, 1170, 1171, 1172, 1173, 1174, 1175
        };

        [CommandProperty(AccessLevel.GameMaster)]
        public int Charges
        {
            get { return m_Charges; }
            set
            {
                m_Charges = value;
                InvalidateProperties();
                if (m_Charges <= 0)
                {
                    // Breaking effect and sound
                    Effects.SendLocationEffect(GetWorldLocation(), Map, 0x36BD, 20, 10);
                    Effects.PlaySound(GetWorldLocation(), Map, 0x307);
                    Delete();
                }
            }
        }

        public override string DefaultName
        {
            get
            {
                if (m_Charges > 0)
                    return string.Format("({0}) Rare Dye Tub ({1} Charges)", Hue, m_Charges);
                else
                    return "Rare Dye Tub";
            }
        }
        
        [Constructable]
        public PersonalRareDyeTub()
        {
            Hue = DyedHue = 0;
            m_Charges = 0;
            Redyable = false;
        }

        public PersonalRareDyeTub(Serial serial)
            : base(serial)
        {
        }

        public override bool AllowRunebooks => true;

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            if (m_Charges > 0)
                list.Add(1060658, "Charges\t{0}", m_Charges); // ~1_val~ charges
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.InRange(GetWorldLocation(), 2) && from.InLOS(this))
            {
                if (m_Charges <= 0)
                {
                    // Activate
                    Redyable = true;
                    DyedHue = m_RareHues[Utility.Random(m_RareHues.Length)];
                    Hue = DyedHue;
                    m_Charges = Utility.RandomMinMax(2, 5);
                    from.SendMessage("You activate the rare dye tub! Hue: " + Hue);
                    // Activation effect and sound
                    Effects.SendLocationEffect(GetWorldLocation(), Map, 0x376A, 9, 32);
                    Effects.PlaySound(GetWorldLocation(), Map, 0x202);
                    InvalidateProperties();
                }
                else
                {
                    from.SendLocalizedMessage(TargetMessage);
                    from.Target = new PersonalInternalTarget(this);
                }
            }
            else
            {
                from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            writer.Write(m_Charges);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_Charges = reader.ReadInt();
        }

        private class PersonalInternalTarget : Target
        {
            private readonly PersonalRareDyeTub m_Tub;

            public PersonalInternalTarget(PersonalRareDyeTub tub) : base(1, false, TargetFlags.None)
            {
                m_Tub = tub;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (targeted is Item)
                {
                    Item item = (Item)targeted;

                    if (item is IDyable && m_Tub.AllowDyables)
                    {
                        if (!from.InRange(m_Tub.GetWorldLocation(), 3) || !from.InRange(item.GetWorldLocation(), 1))
                            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
                        else if (((IDyable)item).Dye(from, m_Tub))
                        {
                            from.PlaySound(0x23E);
                            m_Tub.Charges--;
                        }
                    }
                    else if ((FurnitureAttribute.Check(item) || (item is PotionKeg)) && m_Tub.AllowFurniture)
                    {
                        if (!from.InRange(m_Tub.GetWorldLocation(), 1) || !from.InRange(item.GetWorldLocation(), 1))
                            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
                        else
                        {
                            bool okay = (item.IsChildOf(from.Backpack));

                            if (!okay)
                            {
                                if (item.Parent == null)
                                {
                                    BaseHouse house = BaseHouse.FindHouseAt(item);

                                    if (house == null || !house.IsLockedDown(item))
                                        from.SendLocalizedMessage(501022); // Furniture must be locked down to paint it.
                                    else if (!house.IsCoOwner(from))
                                        from.SendLocalizedMessage(501023); // You must be the owner to use this item.
                                    else
                                        okay = true;
                                }
                                else
                                    from.SendLocalizedMessage(1048135); // The furniture must be in your backpack to be painted.
                            }

                            if (okay)
                            {
                                item.Hue = m_Tub.DyedHue;
                                from.PlaySound(0x23E);
                                m_Tub.Charges--;
                            }
                        }
                    }
                    else if ((item is Runebook || item is RecallRune) && m_Tub.AllowRunebooks)
                    {
                        if (!from.InRange(m_Tub.GetWorldLocation(), 3) || !from.InRange(item.GetWorldLocation(), 1))
                            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
                        else if (!item.Movable)
                            from.SendLocalizedMessage(1049776); // You cannot dye runes or runebooks that are locked down.
                        else
                        {
                            item.Hue = m_Tub.DyedHue;
                            from.PlaySound(0x23E);
                            m_Tub.Charges--;
                        }
                    }
                    else if (item is MonsterStatuette && m_Tub.AllowStatuettes)
                    {
                        if (!from.InRange(m_Tub.GetWorldLocation(), 1) || !from.InRange(item.GetWorldLocation(), 1))
                            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
                        else if (!item.Movable)
                            from.SendLocalizedMessage(1049779); // You cannot dye statuettes that are locked down.
                        else
                        {
                            item.Hue = m_Tub.DyedHue;
                            from.PlaySound(0x23E);
                            m_Tub.Charges--;
                        }
                    }
                    else if ((item is BaseArmor && (((BaseArmor)item).MaterialType == ArmorMaterialType.Leather || ((BaseArmor)item).MaterialType == ArmorMaterialType.Studded) || item is ElvenBoots || item is WoodlandBelt) && m_Tub.AllowLeather)
                    {
                        if (!from.InRange(m_Tub.GetWorldLocation(), 3) || !from.InRange(item.GetWorldLocation(), 1))
                            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
                        else if (!item.Movable)
                            from.SendLocalizedMessage(1042419); // You may not dye leather items which are locked down.
                        else
                        {
                            item.Hue = m_Tub.DyedHue;
                            from.PlaySound(0x23E);
                            m_Tub.Charges--;
                        }
                    }
                    else
                        from.SendLocalizedMessage(m_Tub.FailMessage);
                }
                else if (from == targeted)
                {
                    from.HairHue = from.FacialHairHue = m_Tub.DyedHue;
                    from.PlaySound(0x23E);
                    m_Tub.Charges--;
                }
                else
                    from.SendLocalizedMessage(m_Tub.FailMessage);
            }
        }
    }
}
