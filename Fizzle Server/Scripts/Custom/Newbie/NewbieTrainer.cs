using System;
using System.Collections.Generic;
using Server.Items;
using Server.Network;

namespace Server.Mobiles
{
	public class NewbieTrainer : BaseVendor
	{
		private readonly List<SBInfo> m_SBInfos = new List<SBInfo>();
		protected override List<SBInfo> SBInfos => m_SBInfos;
		private DateTime m_LastWelcomeMessage;

		[Constructable]
		public NewbieTrainer() : base( "" )
		{
			Name = "Elara the Newbie Trainer";
			NameHue = 58;
			Title = "";
			m_LastWelcomeMessage = DateTime.MinValue;
		}

		public override void InitSBInfo()
		{
			m_SBInfos.Add( new SBNewbieTrainer() );
		}

		public override void OnMovement( Mobile m, Point3D oldLocation )
		{
			if ( m is PlayerMobile pm && pm.InRange( this, 5 ) && !pm.InRange( oldLocation, 5 ) && DateTime.UtcNow - m_LastWelcomeMessage > TimeSpan.FromSeconds(10) )
			{
				PublicOverheadMessage( MessageType.Regular, 53, false, "Welcome, young adventurer! I offer basic arms and armor to aid thee on thy journey." );
				m_LastWelcomeMessage = DateTime.UtcNow;
			}

			if ( m is PlayerMobile pm2 && pm2.InRange( this, 3 ) )
			{
				Direction = GetDirectionTo( pm2 );
			}
		}

		public override void OnThink()
		{
			base.OnThink();

			if ( Utility.RandomDouble() < 0.05 && DateTime.UtcNow - m_LastWelcomeMessage > TimeSpan.FromMinutes(3) ) // 5% chance every think, but at least 3 minutes apart
			{
				string[] messages = new string[]
				{
					"Hear ye, hear ye! Basic gear for sale!",
					"Come hither, novice! Equip thyself properly.",
					"Arms and armor await the brave of heart!",
					"Seek thee not danger unarmed, good traveler."
				};
				Say( messages[Utility.Random(messages.Length)] );
				m_LastWelcomeMessage = DateTime.UtcNow;
			}
		}

		public override bool SupportsBulkOrders( Mobile from )
		{
			return false;
		}

		public override TimeSpan RestockDelay => TimeSpan.Zero;

		public override bool CheckVendorAccess( Mobile from )
		{
			if ( from is PlayerMobile pm && pm.Young )
				return true;

			if ( from is PlayerMobile )
				Say( "Thou art not a newbie! I deal only with the young and inexperienced." );

			return false;
		}

		public override void InitOutfit()
		{
			// Full chainmail besides helmet
			AddItem( new ChainChest() );
			AddItem( new ChainLegs() );
			AddItem( new ChainCoif() ); // Instead of helmet, chain coif
			AddItem( new LeatherArms() );
			AddItem( new LeatherGloves() );
			AddItem( new Boots() );

			// Green hair
			HairHue = 0x3E; // Green hue

			// Green skirt
			AddItem( new Skirt( 0x3E ) ); // Green skirt

			// Green sash
			AddItem( new BodySash( 0x3E ) ); // Green sash

			// Holding shield and sword
			AddItem( new WoodenShield() );
			AddItem( new WoodenSword() { Hue = 1053 } ); // Wooden sword with hue 1053
		}

		public NewbieTrainer( Serial serial ) : base( serial )
		{
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( 1 ); // version
			writer.Write( m_LastWelcomeMessage );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();

			if ( version >= 1 )
				m_LastWelcomeMessage = reader.ReadDateTime();
			else
				m_LastWelcomeMessage = DateTime.MinValue;
		}
	}
}