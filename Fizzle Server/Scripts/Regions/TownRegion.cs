using System;
using System.Collections.Generic;
using System.Xml;
using Server.Mobiles;

namespace Server.Regions
{
	public class TownRegion : GuardedRegion
	{
		private static readonly Dictionary<Mobile, DateTime> m_LastWelcome = new Dictionary<Mobile, DateTime>();

        public TownRegion( XmlElement xml, Map map, Region parent ) : base( xml, map, parent )
		{
		}

		public override void OnEnter( Mobile m )
		{
			base.OnEnter( m );

			if ( m is PlayerMobile pm )
			{
				if ( m_LastWelcome.TryGetValue( pm, out DateTime last ) && (DateTime.UtcNow - last).TotalSeconds < 30 )
					return;

				string message = GetWelcomeMessage();
				pm.PublicOverheadMessage( Network.MessageType.Regular, 0x3B2, false, message );

				m_LastWelcome[pm] = DateTime.UtcNow;
			}
		}

		protected virtual string GetWelcomeMessage()
		{
			if ( !IsDisabled() )
			{
				return $"{GetCustomGuardedMessage()} Enjoy your stay!";
			}
			else
			{
				return $"{GetCustomUnguardedMessage()} Stay safe, avatar!";
			}
		}

		protected virtual string GetCustomGuardedMessage()
		{
			switch ( Name.ToLower() )
			{
				case "britain":
					return "Welcome to Britain, the jewel of Britannia! Our vigilant guards protect the realm's heart.";
				case "trinsic":
					return "Welcome to Trinsic, stronghold of honor! The guards stand ready to defend justice.";
				case "vesper":
					return "Welcome to Vesper, the bustling port city! Our guards ensure safe trade and passage.";
				case "moonglow":
					return "Welcome to Moonglow, beacon of knowledge! The guards safeguard our scholars and mages.";
				case "minoc":
					return "Welcome to Minoc, the mining town! Our guards watch over the hardworking miners.";
				case "yew":
					return "Welcome to Yew, heart of the forests! The guards protect our druidic traditions.";
				case "jhelom":
					return "Welcome to Jhelom, warrior's paradise! Our guards honor the code of combat.";
				case "skara brae":
					return "Welcome to Skara Brae, mystic isle! The guards ward against dark magics.";
				case "nujel'm":
					return "Welcome to Nujel'm, the lost city! Our guards guide the uncertain traveler.";
				case "magincia":
					return "Welcome to Magincia, city of artists! The guards inspire creativity and safety.";
				case "buccaneer's den":
					return "Welcome to Buccaneer's Den, den of adventurers! Our guards keep the peace amidst the bold.";
				case "serpent's hold":
					return "Welcome to Serpent's Hold, bastion against chaos! The guards defend the frontier.";
				case "cove":
					return "Welcome to Cove, humble fishing village! Our guards ensure a peaceful life by the sea.";
				case "ocllo":
					return "Hail, traveler! Thou hast entered Ocllo, a city fully guarded by valiant sentinels.";
				case "papua":
					return "Welcome to Papua, jungle outpost! Our guards brave the wilds for safety.";
				default:
					return $"Welcome to {Name}! The guards are protecting you.";
			}
		}

		protected virtual string GetCustomUnguardedMessage()
		{
			switch ( Name.ToLower() )
			{
				case "britain":
					return "Welcome to Britain. Without guards, the realm's heart beats vulnerably.";
				case "trinsic":
					return "Welcome to Trinsic. Honor stands alone without guards to enforce justice.";
				case "vesper":
					return "Welcome to Vesper. Trade may falter without guards to ensure safety.";
				case "moonglow":
					return "Welcome to Moonglow. Knowledge seeks protection without vigilant guards.";
				case "minoc":
					return "Welcome to Minoc. The mines echo emptily without guards to watch over.";
				case "yew":
					return "Welcome to Yew. The forests whisper warnings without guards to protect.";
				case "jhelom":
					return "Welcome to Jhelom. Warriors must rely on their own strength without guards.";
				case "skara brae":
					return "Welcome to Skara Brae. Mystics face the unknown without guards to ward.";
				case "nujel'm":
					return "Welcome to Nujel'm. The lost city offers no guidance without guards.";
				case "magincia":
					return "Welcome to Magincia. Art flourishes in uncertainty without guards.";
				case "buccaneer's den":
					return "Welcome to Buccaneer's Den. Adventure turns perilous without guards.";
				case "serpent's hold":
					return "Welcome to Serpent's Hold. Chaos looms without guards to defend.";
				case "cove":
					return "Welcome to Cove. The sea's calm hides dangers without guards.";
				case "ocllo":
					return "Welcome to Ocllo. The valley's peace is fragile without guards.";
				case "papua":
					return "Welcome to Papua. The jungle's embrace tightens without guards.";
				default:
					return $"Welcome to {Name}. There are no guards protecting you here.";
			}
		}
	}
}
