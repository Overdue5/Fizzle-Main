using System;
using System.Collections.Generic;
using System.Linq;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using Server.Spells;

namespace Server.Items
{
	public class TravelStone : Item
	{
		private static int m_TravelCost = 180;

		[CommandProperty(AccessLevel.Administrator)]
		public static int TravelCost
		{
			get => m_TravelCost;
			set
			{
				m_TravelCost = value;
				SaveTravelCost();
			}
		}

		private static void SaveTravelCost()
		{
			try
			{
				System.IO.File.WriteAllText("TravelStoneCost.txt", m_TravelCost.ToString());
			}
			catch { }
		}

		private static void LoadTravelCost()
		{
			try
			{
				if (System.IO.File.Exists("TravelStoneCost.txt"))
				{
					string content = System.IO.File.ReadAllText("TravelStoneCost.txt");
					if (int.TryParse(content, out int cost))
						m_TravelCost = cost;
				}
			}
			catch { }
		}

		static TravelStone()
		{
			LoadTravelCost();
		}

		public override string DefaultName => "Travel Device";

		[Constructable]
		public TravelStone() : base(0x1F14) // A generic stone item ID
		{
			Weight = 1.0;
			Hue = 1153; // A nice color
			Movable = false; // Make it placeable
		}

		public TravelStone(Serial serial) : base(serial)
		{
		}

		public override void OnDoubleClick(Mobile from)
		{
			if (!from.InRange(GetWorldLocation(), 2))
			{
				from.SendLocalizedMessage(500446); // That is too far away.
				return;
			}

			if (from is PlayerMobile pm && pm.TravelCountdownActive)
			{
				from.SendMessage(0x22, "You cannot use the Travel Device while in a travel.");
				return;
			}

			if (from.Criminal)
			{
				from.SendLocalizedMessage(1005561, "", 0x22); // Thou'rt a criminal and cannot escape so easily.
				return;
			}

			if (from.Combatant != null)
			{
				from.SendLocalizedMessage(1005564, "", 0x22); // Wouldst thou flee during the heat of battle??
				return;
			}

			if (from.Spell != null)
			{
				from.SendLocalizedMessage(1049616); // You are too busy to do that at the moment.
				return;
			}

			from.CloseGump(typeof(TravelStoneGump));
			from.SendGump(new TravelStoneGump(from, this));
			Effects.PlaySound(from.Location, from.Map, 0x55); // Book open sound
		}

		public override void Serialize(GenericWriter writer)
		{
			base.Serialize(writer);
			writer.Write(0); // version
		}

		public override void Deserialize(GenericReader reader)
		{
			base.Deserialize(reader);
			int version = reader.ReadInt();
		}
	}

	public class TravelStoneGump : Gump
	{
		private readonly Mobile m_From;
		private readonly Item m_Stone;
		private readonly List<TravelDestination> m_GuardedDestinations;
		private readonly List<TravelDestination> m_UnguardedDestinations;

		public TravelStoneGump(Mobile from, Item stone) : base(50, 40)
		{
			Closable = true;
			Disposable = true;
			Dragable = true;
			Resizable = false;

			m_From = from;
			m_Stone = stone;

			var allDestinations = GetAllDestinations();
			m_GuardedDestinations = allDestinations.Where(d => d.IsGuarded && !d.IsSpecial).ToList();
			m_UnguardedDestinations = allDestinations.Where(d => !d.IsGuarded && !d.IsSpecial).ToList();
			var specialDestinations = allDestinations.Where(d => d.IsSpecial).ToList();

			AddPage(0);
			AddBackground(0, 0, 380, 600, 5054);
			AddBlackAlpha(10, 10, 360, 580);

			AddLabel(20, 20, 0x480, "Travel Device");
			AddItem(100, 20, 0x1F14, 0); // Recall rune white closer
			AddHtml(20, 40, 340, 20, $"<basefont color=#FFD700>Cost: {TravelStone.TravelCost} gold</basefont>", false, false);

			int y = 70;

			// Guarded towns
			AddHtml(20, y, 200, 20, "<basefont color=#0000FF>Guarded Towns:</basefont>", false, false);
			y += 25;
			int buttonID = 1;

			foreach (var dest in m_GuardedDestinations)
			{
				AddButton(20, y, 4005, 4007, buttonID, GumpButtonType.Reply, 0);
				AddHtml(55, y, 315, 20, $"<basefont color=#87CEEB>{dest.Name}</basefont>", false, false);
				y += 25;
				buttonID++;
			}

			y += 10; // Space between sections

			// Unguarded towns
			AddHtml(20, y, 200, 20, "<basefont color=#FF0000>Non-Guarded Towns:</basefont>", false, false);
			y += 25;

			foreach (var dest in m_UnguardedDestinations)
			{
				AddButton(20, y, 4005, 4007, buttonID, GumpButtonType.Reply, 0);
				AddHtml(55, y, 315, 20, $"<basefont color=#FFB6C1>{dest.Name}</basefont>", false, false);
				y += 25;
				buttonID++;

				if (y > 550)
				{
					// If too many, truncate
					break;
				}
			}
		}

		private void AddBlackAlpha(int x, int y, int width, int height)
		{
			AddImageTiled(x, y, width, height, 2624);
			AddAlphaRegion(x, y, width, height);
		}

		public override void OnResponse(NetState sender, RelayInfo info)
		{
			if (info.ButtonID == 0 || m_From.Deleted || m_Stone.Deleted)
				return;

			int buttonID = info.ButtonID;
			TravelDestination dest = null;

			var allDestinations = GetAllDestinations();
			var specialDestinations = allDestinations.Where(d => d.IsSpecial).ToList();

			int guardedCount = m_GuardedDestinations.Count;
			int specialCount = specialDestinations.Count;
			int unguardedCount = m_UnguardedDestinations.Count;

			if (buttonID <= guardedCount)
			{
				dest = m_GuardedDestinations[buttonID - 1];
			}
			else if (buttonID <= guardedCount + specialCount)
			{
				int specialIndex = buttonID - guardedCount - 1;
				if (specialIndex >= 0 && specialIndex < specialCount)
				{
					dest = specialDestinations[specialIndex];
				}
			}
			else
			{
				int unguardedIndex = buttonID - guardedCount - specialCount - 1;
				if (unguardedIndex >= 0 && unguardedIndex < unguardedCount)
				{
					dest = m_UnguardedDestinations[unguardedIndex];
				}
			}

			if (dest != null)
			{
				if (!m_From.InRange(m_Stone.GetWorldLocation(), 2))
				{
					m_From.SendLocalizedMessage(1019002); // You are too far away to use the gate.
					return;
				}

				if (m_From.Map == dest.Map && m_From.InRange(dest.Location, 1))
				{
					m_From.SendLocalizedMessage(1019003); // You are already there.
					return;
				}

				// Check total gold: backpack + bank
				int totalGold = Banker.GetBalance(m_From);
				Container pack = m_From.Backpack;
				if (pack != null)
				{
					foreach (Gold g in pack.FindItemsByType<Gold>())
						totalGold += g.Amount;
				}

				if (totalGold < TravelStone.TravelCost)
				{
					m_From.SendMessage("You do not have enough gold to use the Travel Stone.");
					return;
				}

				// Try to consume from backpack first, then bank
				if (pack != null && pack.ConsumeTotal(typeof(Gold), TravelStone.TravelCost))
				{
					// Consumed from backpack
				}
				else if (Banker.Withdraw(m_From, TravelStone.TravelCost))
				{
					// Withdrawn from bank
				}
				else
				{
					m_From.SendMessage("Unable to withdraw gold.");
					return;
				}

				m_From.SendMessage($"You pay {TravelStone.TravelCost} gold for travel.");

				// Play book close sound
				Effects.PlaySound(m_From.Location, m_From.Map, 0x58);

				// Start countdown
				new TravelCountdownTimer(m_From, dest).Start();
			}
		}

		private List<TravelDestination> GetAllDestinations()
		{
			var list = new List<TravelDestination>();

			// Towns (Guarded towns: Britain, Minoc, Trinsic, Vesper, Yew, Wind, Skara Brae, Nujel'm, Moonglow, Ocllo)
			list.Add(new TravelDestination("Britain", new Point3D(1495, 1629, 10), Map.Felucca, true));
			list.Add(new TravelDestination("Cove", new Point3D(2275, 1210, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Jhelom", new Point3D(1383, 3815, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Minoc", new Point3D(2466, 544, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Ocllo", new Point3D(3650, 2519, 0), Map.Felucca, true, false));
			list.Add(new TravelDestination("Trinsic", new Point3D(1867, 2780, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Vesper", new Point3D(2899, 676, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Yew", new Point3D(546, 992, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Wind", new Point3D(5223, 190, 5), Map.Felucca, true));
			list.Add(new TravelDestination("Serpent's Hold", new Point3D(3010, 3371, 15), Map.Felucca, false));
			list.Add(new TravelDestination("Skara Brae", new Point3D(632, 2233, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Nujel'm", new Point3D(3732, 1279, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Moonglow", new Point3D(4442, 1172, 0), Map.Felucca, true));
			list.Add(new TravelDestination("Magincia", new Point3D(3714, 2220, 20), Map.Felucca, false));
			list.Add(new TravelDestination("Buccaneer's Den", new Point3D(2706, 2163, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Delucia", new Point3D(5228, 3978, 37), Map.Felucca, false));
			list.Add(new TravelDestination("Papua", new Point3D(5769, 3176, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Heartwood", new Point3D(6984, 337, 0), Map.Felucca, false));



			// Dungeons (not guarded)
			list.Add(new TravelDestination("Covetous", new Point3D(5456, 1862, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Deceit", new Point3D(5187, 635, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Despise", new Point3D(5501, 570, 59), Map.Felucca, false));
			list.Add(new TravelDestination("Destard", new Point3D(5243, 1004, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Hythloth", new Point3D(5905, 22, 44), Map.Felucca, false));
			list.Add(new TravelDestination("Shame", new Point3D(5395, 126, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Wrong", new Point3D(5825, 599, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Fire", new Point3D(5760, 2908, 15), Map.Felucca, false));
			list.Add(new TravelDestination("Ice", new Point3D(5210, 2322, 30), Map.Felucca, false));
			list.Add(new TravelDestination("Khaldun", new Point3D(5571, 1302, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Terathan Keep", new Point3D(5451, 3143, -60), Map.Felucca, false));
			list.Add(new TravelDestination("Sanctuary", new Point3D(6174, 23, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Painted Caves", new Point3D(6308, 892, -1), Map.Felucca, false));
			list.Add(new TravelDestination("Prism of Light", new Point3D(6474, 188, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Blighted Grove", new Point3D(6478, 863, 11), Map.Felucca, false));
			list.Add(new TravelDestination("Palace of Paroxysmus", new Point3D(6222, 335, 60), Map.Felucca, false));
			list.Add(new TravelDestination("Orc Cave", new Point3D(5137, 2015, 0), Map.Felucca, false));
			list.Add(new TravelDestination("Misc Dungeons", new Point3D(6032, 1499, 0), Map.Felucca, false));

			return list;
		}
	}

	public class TravelDestination
	{
		public string Name { get; }
		public Point3D Location { get; }
		public Map Map { get; }
		public bool IsGuarded { get; }
		public bool IsSpecial { get; }

		public TravelDestination(string name, Point3D location, Map map, bool isGuarded = false, bool isSpecial = false)
		{
			Name = name;
			Location = location;
			Map = map;
			IsGuarded = isGuarded;
			IsSpecial = isSpecial;
		}
	}

	public class TravelCountdownTimer : Timer
	{
		private readonly Mobile m_Mobile;
		private readonly TravelDestination m_Destination;
		private int m_Count;
		private readonly int m_InitialHits;

		public TravelCountdownTimer(Mobile mobile, TravelDestination destination) : base(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1))
		{
			m_Mobile = mobile;
			m_Destination = destination;
			m_Count = 10;
			m_InitialHits = mobile.Hits;

			if (m_Mobile is PlayerMobile pm)
				pm.TravelCountdownActive = true;
		}

		protected override void OnTick()
		{
			if (m_Mobile.Deleted)
			{
				if (m_Mobile is PlayerMobile pm)
					pm.TravelCountdownActive = false;
				Stop();
				return;
			}

			// Check if damaged
			if (m_Mobile.Hits < m_InitialHits)
			{
				if (m_Mobile is PlayerMobile pm)
					pm.TravelCountdownActive = false;
				m_Mobile.PublicOverheadMessage(MessageType.Regular, 0x3B2, false, "*travel spell interrupted*");
				Effects.SendLocationParticles(EffectItem.Create(m_Mobile.Location, m_Mobile.Map, EffectItem.DefaultDuration), 0x36BD, 20, 10, 5044);
				Effects.PlaySound(m_Mobile.Location, m_Mobile.Map, 0x5C);
				Stop();
				return;
			}

			if (m_Count > 0)
			{
				m_Mobile.PublicOverheadMessage(MessageType.Regular, 0x3B2, false, m_Count.ToString());
				m_Count--;
			}
			else
			{
				// Teleport with effects at both locations
				Point3D startLocation = m_Mobile.Location;
				Map startMap = m_Mobile.Map;

				BaseCreature.TeleportPets(m_Mobile, m_Destination.Location, m_Destination.Map);
				m_Mobile.Combatant = null;
				m_Mobile.Warmode = false;
				m_Mobile.Hidden = true;
				m_Mobile.MoveToWorld(m_Destination.Location, m_Destination.Map);

				// Effects at start location for 3 seconds
				EffectItem startEffect = EffectItem.Create(startLocation, startMap, TimeSpan.FromSeconds(3));
				startEffect.ItemID = 0x3728;
				Effects.PlaySound(startLocation, startMap, 0x1FE);

				// Effects at destination for 3 seconds
				EffectItem destEffect = EffectItem.Create(m_Destination.Location, m_Destination.Map, TimeSpan.FromSeconds(3));
				destEffect.ItemID = 0x3728;
				Effects.PlaySound(m_Destination.Location, m_Destination.Map, 0x1FE);

				if (m_Mobile is PlayerMobile pm)
					pm.TravelCountdownActive = false;
				Stop();
			}
		}
	}
}
