using System;
using System.Collections.Generic;
using System.Linq;
using Server;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using Server.Spells;
using Server.Items;

namespace Server.Items
{
    public class TimeWarpPortal : Item
    {
        public static readonly Dictionary<Mobile, DateTime> m_TimeWarpCooldowns = new Dictionary<Mobile, DateTime>();
        public static readonly TimeSpan CooldownPeriod = TimeSpan.FromMinutes(30);

        [CommandProperty(AccessLevel.Administrator)]
        public static int TimeWarpCost { get; set; } = 500;

        [CommandProperty(AccessLevel.Administrator)]
        public static int MaxTimeWarpLevel { get; set; } = 10;

        public override string DefaultName => "Time Warp Portal";

        [Constructable]
        public TimeWarpPortal() : base(0x36C2) // Portal item ID
        {
            Weight = 1.0;
            Hue = 1172; // Magical purple/blue hue
            Movable = false;
        }

        public TimeWarpPortal(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(GetWorldLocation(), 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            if (from is PlayerMobile pm && pm.TimeWarpActive)
            {
                from.SendMessage(0x22, "You are already experiencing a time warp effect.");
                return;
            }

            if (m_TimeWarpCooldowns.TryGetValue(from, out DateTime cooldownEnd) && DateTime.UtcNow < cooldownEnd)
            {
                TimeSpan remaining = cooldownEnd - DateTime.UtcNow;
                int minutes = (int)remaining.TotalMinutes;
                int seconds = remaining.Seconds;
                from.SendMessage(0x22, $"You must wait {minutes}m {seconds}s before using the Time Warp Portal again.");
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

            // Check gold
            int totalGold = Banker.GetBalance(from);
            Container pack = from.Backpack;
            if (pack != null)
            {
                foreach (Gold g in pack.FindItemsByType<Gold>())
                    totalGold += g.Amount;
            }

            if (totalGold < TimeWarpCost)
            {
                from.SendMessage("You do not have enough gold to use the Time Warp Portal.");
                return;
            }

            from.CloseGump(typeof(TimeWarpGump));
            from.SendGump(new TimeWarpGump(from, this));
            Effects.PlaySound(from.Location, from.Map, 0x20E); // Magical chime sound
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

    public class TimeWarpGump : Gump
    {
        private readonly Mobile m_From;
        private readonly Item m_Portal;

        public TimeWarpGump(Mobile from, Item portal) : base(50, 40)
        {
            Closable = true;
            Disposable = true;
            Dragable = true;
            Resizable = false;

            m_From = from;
            m_Portal = portal;

            AddPage(0);
            AddBackground(0, 0, 400, 300, 5054);
            AddBlackAlpha(10, 10, 380, 280);

            AddLabel(20, 20, 0x480, "Time Warp Portal");
            AddItem(120, 20, 0x36C2, 1172); // Portal graphic
            AddHtml(20, 40, 360, 20, $"<basefont color=#FFD700>Cost: {TimeWarpPortal.TimeWarpCost} gold</basefont>", false, false);
            AddHtml(20, 60, 360, 40, "<basefont color=#87CEEB>Choose your time warp level. Higher levels provide greater speed boosts but last for shorter durations.</basefont>", false, false);

            int y = 110;
            int buttonID = 1;

            for (int level = 1; level <= TimeWarpPortal.MaxTimeWarpLevel; level++)
            {
                string duration = GetDurationText(level);
                string speed = GetSpeedText(level);
                
                AddButton(20, y, 4005, 4007, buttonID, GumpButtonType.Reply, 0);
                AddHtml(55, y, 335, 20, $"<basefont color=#FFFFFF>Level {level}: {speed} - Duration: {duration}</basefont>", false, false);
                y += 25;
                buttonID++;
            }
        }

        private void AddBlackAlpha(int x, int y, int width, int height)
        {
            AddImageTiled(x, y, width, height, 2624);
            AddAlphaRegion(x, y, width, height);
        }

        private string GetDurationText(int level)
        {
            switch (level)
            {
                case 1: return "10 minutes";
                case 2: return "9 minutes";
                case 3: return "8 minutes";
                case 4: return "7 minutes";
                case 5: return "6 minutes";
                case 6: return "5 minutes";
                case 7: return "4 minutes";
                case 8: return "3 minutes";
                case 9: return "2 minutes";
                case 10: return "1 minute";
                default: return "Unknown";
            }
        }

        private string GetSpeedText(int level)
        {
            switch (level)
            {
                case 1: return "10% faster";
                case 2: return "20% faster";
                case 3: return "30% faster";
                case 4: return "40% faster";
                case 5: return "50% faster";
                case 6: return "60% faster";
                case 7: return "70% faster";
                case 8: return "80% faster";
                case 9: return "90% faster";
                case 10: return "100% faster (2x speed)";
                default: return "Unknown";
            }
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (info.ButtonID == 0 || m_From.Deleted || m_Portal.Deleted)
                return;

            int level = info.ButtonID;
            if (level >= 1 && level <= TimeWarpPortal.MaxTimeWarpLevel)
            {
                if (!m_From.InRange(m_Portal.GetWorldLocation(), 2))
                {
                    m_From.SendLocalizedMessage(1019002); // You are too far away to use the gate.
                    return;
                }

                // Check gold again
                int totalGold = Banker.GetBalance(m_From);
                Container pack = m_From.Backpack;
                if (pack != null)
                {
                    foreach (Gold g in pack.FindItemsByType<Gold>())
                        totalGold += g.Amount;
                }

                if (totalGold < TimeWarpPortal.TimeWarpCost)
                {
                    m_From.SendMessage("You do not have enough gold to use the Time Warp Portal.");
                    return;
                }

                // Try to consume gold
                if (pack != null && pack.ConsumeTotal(typeof(Gold), TimeWarpPortal.TimeWarpCost))
                {
                    // Consumed from backpack
                }
                else if (Banker.Withdraw(m_From, TimeWarpPortal.TimeWarpCost))
                {
                    // Withdrawn from bank
                }
                else
                {
                    m_From.SendMessage("Unable to withdraw gold.");
                    return;
                }

                m_From.SendMessage($"You pay {TimeWarpPortal.TimeWarpCost} gold for time warp.");

                // Apply time warp effect
                ApplyTimeWarp(m_From, level);

                // Set cooldown
                TimeWarpPortal.m_TimeWarpCooldowns[m_From] = DateTime.UtcNow + TimeWarpPortal.CooldownPeriod;
            }
        }

        private void ApplyTimeWarp(Mobile from, int level)
        {
            // Calculate duration in seconds
            int durationSeconds = (11 - level) * 60;

            // Calculate speed multiplier
            double speedMultiplier = 1.0 + (level * 0.1);

            // Apply effects
            from.SendMessage(0x22, $"Time warp activated! You feel time bending around you.");
            
            // Visual effects
            Effects.SendTargetParticles(from, 0x373A, 10, 15, 5036, EffectLayer.Waist);
            Effects.PlaySound(from.Location, from.Map, 0x20E);

            // Start the time warp timer
            new TimeWarpTimer(from, durationSeconds, speedMultiplier).Start();
        }
    }

    public class TimeWarpTimer : Timer
    {
        private readonly Mobile m_Mobile;
        private readonly int m_Duration;
        private readonly double m_SpeedMultiplier;
        private int m_Elapsed;

        public TimeWarpTimer(Mobile mobile, int durationSeconds, double speedMultiplier) : base(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1))
        {
            m_Mobile = mobile;
            m_Duration = durationSeconds;
            m_SpeedMultiplier = speedMultiplier;
            m_Elapsed = 0;

            if (m_Mobile is PlayerMobile pm)
                pm.TimeWarpActive = true;
        }

        protected override void OnTick()
        {
            if (m_Mobile.Deleted)
            {
                if (m_Mobile is PlayerMobile pm)
                    pm.TimeWarpActive = false;
                Stop();
                return;
            }

            m_Elapsed++;

            if (m_Elapsed < m_Duration)
            {
                // Display countdown every 10 seconds
                if (m_Elapsed % 10 == 0)
                {
                    int remaining = m_Duration - m_Elapsed;
                    int minutes = remaining / 60;
                    int seconds = remaining % 60;
                    m_Mobile.SendMessage(0x22, $"Time warp active: {minutes}m {seconds}s remaining");
                }
            }
            else
            {
                // Time warp expired
                m_Mobile.SendMessage(0x22, "Your time warp effect has expired. Time returns to normal.");
                
                // Visual effects
                Effects.SendTargetParticles(m_Mobile, 0x373A, 10, 15, 5036, EffectLayer.Waist);
                Effects.PlaySound(m_Mobile.Location, m_Mobile.Map, 0x20E);

                if (m_Mobile is PlayerMobile pm)
                    pm.TimeWarpActive = false;
                Stop();
            }
        }
    }
}