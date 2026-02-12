using System;
using Server.Network;

namespace Server.Items
{
	public class KarmaBong3630 : Item
	{
		private static readonly int[] m_Hues = { 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 };
		private int m_HueIndex;
		private HueShiftTimer m_Timer;

		[Constructable]
		public KarmaBong3630()
		{
			Name = "KarmaDeviceCystal";
			ItemID = 3630;
			Hue = m_Hues[0];
			Movable = true;
			Weight = 1.0;
			Light = LightType.Empty;

			m_HueIndex = 0;
			StartTimer();
		}

		public KarmaBong3630( Serial serial ) : base( serial )
		{
		}

		public override void OnDoubleClick( Mobile from )
		{
			if( from.InRange( GetWorldLocation(), 5 ) && from.InLOS( this ) )
			{
				from.PlaySound( 32 );
				from.SendMessage( "Your fame is: {0}", from.Fame );
				from.SendMessage( "Your karma is: {0}", from.Karma );
				from.SendMessage( "And your killcount is: {0}", from.Kills );
			}
			else
                from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
		}

		private void StartTimer()
		{
			if ( m_Timer != null )
				m_Timer.Stop();

			m_Timer = new HueShiftTimer( this );
			m_Timer.Start();
		}

		private void ShiftHue()
		{
			m_HueIndex = (m_HueIndex + 1) % m_Hues.Length;
			Hue = m_Hues[m_HueIndex];
			InvalidateProperties();
		}

		public override void OnDelete()
		{
			if ( m_Timer != null )
			{
				m_Timer.Stop();
				m_Timer = null;
			}

			base.OnDelete();
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );

			writer.Write( 0 ); // version
			writer.Write( m_HueIndex );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );

			int version = reader.ReadInt();
			m_HueIndex = reader.ReadInt();

			StartTimer();
		}

		private class HueShiftTimer : Timer
		{
			private KarmaBong3630 m_Item;

			public HueShiftTimer( KarmaBong3630 item ) : base( TimeSpan.FromSeconds( 5.0 ), TimeSpan.FromSeconds( 5.0 ) )
			{
				m_Item = item;
			}

			protected override void OnTick()
			{
				if ( m_Item != null && !m_Item.Deleted )
				{
					m_Item.ShiftHue();
				}
				else
				{
					Stop();
				}
			}
		}
	}
}
