using System;
using Server;

namespace Server.Items
{
    public class CasinoMembershipCard : Item   // Private Club "Jackpot Winners" Membership card
    {
        private Mobile m_Member;
        private DateTime m_JoinDate;
        private string m_Game = null;
        private int m_Jackpot = 0;

        [Constructable]
        public CasinoMembershipCard()
            : base(0xE17)
        {
            Hue = 1172;
            Name = "Golden Coin Casino Membership Card";
            m_JoinDate = DateTime.UtcNow;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public Mobile ClubMember
        {
            get => m_Member;
            set => m_Member = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public DateTime JoinDate
        {
            get => m_JoinDate;
            set => m_JoinDate = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public String Game
        {
            get => m_Game;
            set => m_Game = value;
        }

        [CommandProperty(AccessLevel.GameMaster)]
        public int Jackpot
        {
            get => m_Jackpot;
            set => m_Jackpot = value;
        }

        public CasinoMembershipCard(Serial serial)
            : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            if (m_Member != null && !m_Member.Deleted)
            {
                list.Add(1060658, "Member Name\t{0}", m_Member.Name); //  MemberName
                list.Add(1060659, "Joined\t{0}", m_JoinDate); //  Date Jackpot Won
                if (m_Game != null)
                {
                    list.Add(1060660, "Game\t{0}", m_Game); //  Slot Machine
                    list.Add(1060661, "Jackpot Value\t{0:##,###,##} Gold", m_Jackpot); //  Jackpot Amount
                }

            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            writer.Write(m_Member);
            writer.Write(m_JoinDate);
            writer.Write(m_Game);
            writer.Write(m_Jackpot);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_Member = reader.ReadMobile();
            m_JoinDate = reader.ReadDateTime();
            m_Game = reader.ReadString();
            m_Jackpot = reader.ReadInt();
        }
    }
}
