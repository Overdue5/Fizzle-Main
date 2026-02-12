using System;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
	public class ScrollofCombat : Item
	{
	[Constructable]
		public ScrollofCombat() : base( 0xEF3 ) // Blank scroll ID
		{
			Name = "Scroll of Combat";
			Hue = 1161;
			Weight = 1.0;
			LootType = LootType.Blessed; // Stable and blessed
			BlessedFor = null;
		}

		public ScrollofCombat( Serial serial ) : base( serial )
		{
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( !IsChildOf( from.Backpack ) )
			{
				from.SendLocalizedMessage( 1042001 ); // That must be in your pack for you to use it.
				return;
			}

			// Only the owner can use this scroll
			if ( BlessedFor != null && BlessedFor != from )
			{
				from.SendMessage( "This scroll is blessed for another player and cannot be used by you." );
				return;
			}

			if ( from is PlayerMobile pm )
			{
				from.CloseGump( typeof( CombatScrollGump ) );
				from.SendGump( new CombatScrollGump( from, this ) );
			}
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}

	public class CombatScrollGump : Gump
	{
		private Mobile m_Mobile;
		private ScrollofCombat m_Scroll;

		private static readonly SkillName[] CombatSkills = new SkillName[]
		{
			SkillName.Archery,
			SkillName.Fencing,
			SkillName.Macing,
			SkillName.Swords,
			SkillName.Throwing,
			SkillName.Wrestling,
			SkillName.Tactics,
			SkillName.Anatomy
		};

		private static readonly string[] SkillNames = new string[]
		{
			"Archery",
			"Fencing",
			"Mace Fighting",
			"Sword Fighting",
			"Throwing",
			"Wrestling",
			"Tactics",
			"Anatomy"
		};

		public CombatScrollGump( Mobile mobile, ScrollofCombat scroll ) : base( 100, 100 )
		{
			m_Mobile = mobile;
			m_Scroll = scroll;

			AddPage( 0 );

			AddBackground( 0, 0, 400, 420, 5054 );
			AddImageTiled( 10, 10, 380, 400, 2624 );
			AddAlphaRegion( 10, 10, 380, 400 );

			AddHtmlLocalized( 20, 20, 360, 30, 1044060 + (int)SkillName.Wrestling, false, false );
			AddHtml( 20, 55, 360, 300, 
				"<CENTER><B><FONT COLOR=WHITE>Scroll of Combat</FONT></B></CENTER>" +
				"<BR><FONT COLOR=WHITE>This scroll allows you to gain 1 point in any combat skill of your choice.</FONT>" +
				"<BR><BR><FONT COLOR=WHITE>Click on a skill below to gain 1 point:</FONT>", 
				false, true );

			int y = 170;
			for ( int i = 0; i < CombatSkills.Length; i++ )
			{
				double currentSkill = mobile.Skills[CombatSkills[i]].Value;
				int buttonId = i + 1;

				AddButton( 30, y, 4005, 4007, buttonId, GumpButtonType.Reply, 0 );
				AddHtml( 70, y, 250, 20, string.Format( "<FONT COLOR=WHITE>{0} (Current: {1:F1})</FONT>", SkillNames[i], currentSkill ), false, false );

				y += 30;
			}

			AddButton( 150, 370, 4005, 4007, 0, GumpButtonType.Reply, 0 );
			AddHtml( 185, 370, 100, 20, "<FONT COLOR=WHITE>Cancel</FONT>", false, false );
		}

		public override void OnResponse( NetState state, RelayInfo info )
		{
			if ( m_Scroll.Deleted || m_Mobile == null )
				return;

			if ( info.ButtonID >= 1 && info.ButtonID <= CombatSkills.Length )
			{
				int index = info.ButtonID - 1;
				SkillName selectedSkill = CombatSkills[index];

				if ( m_Mobile.Skills[selectedSkill].Cap >= m_Mobile.Skills[selectedSkill].Value + 1 )
				{
					m_Mobile.Skills[selectedSkill].Base += 1.0;
					m_Mobile.SendMessage( "You have gained 1 point in {0}!", SkillNames[index] );
					m_Scroll.Delete();
				}
				else
				{
					m_Mobile.SendMessage( "You cannot increase {0} any further.", SkillNames[index] );
					// Re-open the gump
					m_Mobile.SendGump( new CombatScrollGump( m_Mobile, m_Scroll ) );
				}
			}
		}
	}
}
