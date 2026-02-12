using Server;
using Server.Mobiles;
using Server.Network;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Scripts.Custom
{
    public static class DamageDisplay
    {
        private static bool _enabled = true;
        private static bool _showPercentage = true;
        private static bool _showDamageDealt = true;
        private static bool _showHealing = true;
        private static bool _showForPlayers = true;
        private static bool _showForMonsters = true;
        private static bool _showDamageTaken = true;
        private static bool _showHealingTaken = true;
        private static bool _showHealingDealt = true;

        // Color settings
        private static int _defaultColor = 0x3B2;      // Default damage color (green)
        private static int _physicalColor = 0x3B2;     // Physical damage color
        private static int _fireColor = 0x21;          // Fire damage color
        private static int _coldColor = 0x1F5;         // Cold damage color
        private static int _poisonColor = 0x41;        // Poison damage color
        private static int _energyColor = 0x106;       // Energy damage color
        private static int _healingColor = 0x40;       // Healing color (bright green)

        public static bool Enabled { get { return _enabled; } }
        public static bool ShowPercentage { get { return _showPercentage; } }
        public static bool ShowDamageDealt { get { return _showDamageDealt; } }
        public static bool ShowHealing { get { return _showHealing; } }
        public static bool ShowForPlayers { get { return _showForPlayers; } }
        public static bool ShowForMonsters { get { return _showForMonsters; } }
        public static bool ShowDamageTaken { get { return _showDamageTaken; } }
        public static bool ShowHealingTaken { get { return _showHealingTaken; } }
        public static bool ShowHealingDealt { get { return _showHealingDealt; } }
        public static int DefaultColor { get { return _defaultColor; } }
        public static int PhysicalColor { get { return _physicalColor; } }
        public static int FireColor { get { return _fireColor; } }
        public static int ColdColor { get { return _coldColor; } }
        public static int PoisonColor { get { return _poisonColor; } }
        public static int EnergyColor { get { return _energyColor; } }
        public static int HealingColor { get { return _healingColor; } }

        public static void Initialize()
        {
            LoadConfiguration();
            
            // Hook into events
            DamageEventSink.DamageGiven += OnDamageGiven;
            DamageEventSink.HealingGiven += OnHealingGiven;
            
            Console.WriteLine("Damage Display System initialized.");
        }

        private static void LoadConfiguration()
        {
            try
            {
                string configPath = "Output/Custom/DamageDisplay.cfg";
                if (System.IO.File.Exists(configPath))
                {
                    string[] lines = System.IO.File.ReadAllLines(configPath);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("#") || string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] parts = line.Split('=');
                        if (parts.Length == 2)
                        {
                            string key = parts[0].Trim();
                            string value = parts[1].Trim();

                            switch (key)
                            {
                                case "Enabled": _enabled = bool.Parse(value); break;
                                case "ShowPercentage": _showPercentage = bool.Parse(value); break;
                                case "ShowDamageDealt": _showDamageDealt = bool.Parse(value); break;
                                case "ShowHealing": _showHealing = bool.Parse(value); break;
                                case "ShowForPlayers": _showForPlayers = bool.Parse(value); break;
                                case "ShowForMonsters": _showForMonsters = bool.Parse(value); break;
                                case "ShowDamageTaken": _showDamageTaken = bool.Parse(value); break;
                                case "ShowHealingTaken": _showHealingTaken = bool.Parse(value); break;
                                case "ShowHealingDealt": _showHealingDealt = bool.Parse(value); break;
                                case "DefaultColor": _defaultColor = ParseColor(value); break;
                                case "PhysicalColor": _physicalColor = ParseColor(value); break;
                                case "FireColor": _fireColor = ParseColor(value); break;
                                case "ColdColor": _coldColor = ParseColor(value); break;
                                case "PoisonColor": _poisonColor = ParseColor(value); break;
                                case "EnergyColor": _energyColor = ParseColor(value); break;
                                case "HealingColor": _healingColor = ParseColor(value); break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading DamageDisplay config: " + ex.Message);
                // Use default values if configuration fails
            }
        }

        private static int ParseColor(string value)
        {
            if (value.StartsWith("0x") || value.StartsWith("0X"))
            {
                return Convert.ToInt32(value, 16);
            }
            return int.Parse(value);
        }

        private static void OnDamageGiven(DamageGivenEventArgs e)
        {
            if (!_enabled)
                return;

            if (e.Amount <= 0)
                return;

            Mobile attacker = e.Mobile;
            Mobile defender = e.Target;
            int amount = e.Amount;

            // Show damage to defender (victim)
            if (_showDamageTaken && ShouldShowFor(defender))
            {
                ShowDamage(defender, amount, _defaultColor, true);
            }

            // Show damage to attacker (what they dealt)
            if (_showDamageDealt && attacker != null && attacker != defender && ShouldShowFor(attacker))
            {
                SendDamageDealtMessage(attacker, amount, defender);
            }
        }

        private static void OnHealingGiven(HealingGivenEventArgs e)
        {
            if (!_enabled || !_showHealing)
                return;

            if (e.Amount <= 0)
                return;

            Mobile healer = e.Healer;
            Mobile target = e.Target;
            int amount = e.Amount;

            // Show healing to target (recipient)
            if (_showHealingTaken && ShouldShowFor(target))
            {
                ShowHealingNumber(target, amount, _healingColor, true);
            }

            // Show healing to healer (what they healed)
            if (_showHealingDealt && healer != null && healer != target && ShouldShowFor(healer))
            {
                SendHealingDealtMessage(healer, amount, target);
            }
        }

        /// <summary>
        /// Displays healing numbers above a mobile - can be called directly from external sources
        /// </summary>
        public static void DisplayHealing(Mobile healer, Mobile target, int amount)
        {
            if (!_enabled || !_showHealing)
                return;

            if (amount <= 0)
                return;

            // Show healing to target (recipient)
            if (_showHealingTaken && ShouldShowFor(target))
            {
                ShowHealingNumber(target, amount, _healingColor, true);
            }

            // Show healing to healer (what they healed)
            if (healer != null && healer != target && _showHealingDealt && ShouldShowFor(healer))
            {
                SendHealingDealtMessage(healer, amount, target);
            }
        }

        /// <summary>
        /// Displays damage numbers - can be called directly from external sources
        /// </summary>
        public static void DisplayDamage(Mobile target, int amount, ResistanceType type, Mobile attacker)
        {
            if (!_enabled)
                return;

            if (amount <= 0)
                return;

            int color = GetColorForDamageType(type);

            // Show damage to target (victim)
            if (_showDamageTaken && ShouldShowFor(target))
            {
                ShowDamage(target, amount, color, true);
            }

            // Show damage to attacker (what they dealt)
            if (_showDamageDealt && attacker != null && attacker != target && ShouldShowFor(attacker))
            {
                SendDamageDealtMessage(attacker, amount, target);
            }
        }

        private static int GetColorForDamageType(ResistanceType type)
        {
            switch (type)
            {
                case ResistanceType.Physical: return _physicalColor;
                case ResistanceType.Fire: return _fireColor;
                case ResistanceType.Cold: return _coldColor;
                case ResistanceType.Poison: return _poisonColor;
                case ResistanceType.Energy: return _energyColor;
                default: return _defaultColor;
            }
        }

        private static bool ShouldShowFor(Mobile m)
        {
            if (m == null)
                return false;

            if (m.Player)
                return _showForPlayers;
            else
                return _showForMonsters;
        }

        private static void ShowDamage(Mobile to, int amount, int hue, bool isVictim)
        {
            if (to == null || to.NetState == null)
                return;

            string message = BuildMessage(amount, to.HitsMax, "-");
            to.LocalOverheadMessage(MessageType.Regular, hue, true, message);
        }

        private static void ShowHealingNumber(Mobile to, int amount, int hue, bool isRecipient)
        {
            if (to == null || to.NetState == null)
                return;

            string message = BuildMessage(amount, to.HitsMax, "+");
            to.LocalOverheadMessage(MessageType.Regular, hue, true, message);
        }

        private static void SendDamageDealtMessage(Mobile to, int amount, Mobile target)
        {
            if (to == null || to.NetState == null)
                return;

            string message = BuildDamageDealtMessage(amount, target.Name);
            to.LocalOverheadMessage(MessageType.Regular, _defaultColor, true, message);
        }

        private static void SendHealingDealtMessage(Mobile to, int amount, Mobile target)
        {
            if (to == null || to.NetState == null)
                return;

            string message = BuildHealingDealtMessage(amount, target.Name);
            to.LocalOverheadMessage(MessageType.Regular, _healingColor, true, message);
        }

        private static string BuildMessage(int amount, int maxHits, string prefix)
        {
            string message = prefix + amount.ToString();
            
            if (_showPercentage && maxHits > 0)
            {
                int percentage = (int)((amount / (float)maxHits) * 100);
                message += $" ({percentage}%)";
            }
            
            return message;
        }

        private static string BuildDamageDealtMessage(int amount, string targetName)
        {
            if (!string.IsNullOrEmpty(targetName))
                return $"[{amount} -> {targetName}]";
            return $"[{amount}]";
        }

        private static string BuildHealingDealtMessage(int amount, string targetName)
        {
            if (!string.IsNullOrEmpty(targetName))
                return $"[+{amount} -> {targetName}]";
            return $"[+{amount}]";
        }
    }

    /// <summary>
    /// Event arguments for damage given
    /// </summary>
    public class DamageGivenEventArgs : EventArgs
    {
        private Mobile m_Mobile;
        private Mobile m_Target;
        private int m_Amount;

        public Mobile Mobile { get { return m_Mobile; } }
        public Mobile Target { get { return m_Target; } }
        public int Amount { get { return m_Amount; } }

        public DamageGivenEventArgs(Mobile mobile, Mobile target, int amount)
        {
            m_Mobile = mobile;
            m_Target = target;
            m_Amount = amount;
        }
    }

    /// <summary>
    /// Event arguments for healing given
    /// </summary>
    public class HealingGivenEventArgs : EventArgs
    {
        private Mobile m_Healer;
        private Mobile m_Target;
        private int m_Amount;

        public Mobile Healer { get { return m_Healer; } }
        public Mobile Target { get { return m_Target; } }
        public int Amount { get { return m_Amount; } }

        public HealingGivenEventArgs(Mobile healer, Mobile target, int amount)
        {
            m_Healer = healer;
            m_Target = target;
            m_Amount = amount;
        }
    }

    /// <summary>
    /// Custom event sink for damage and healing events
    /// </summary>
    public static class DamageEventSink
    {
        public static event DamageGivenEventHandler DamageGiven;
        public static event HealingGivenEventHandler HealingGiven;

        public static void InvokeDamageGiven(DamageGivenEventArgs e)
        {
            if (DamageGiven != null)
                DamageGiven(e);
        }

        public static void InvokeHealingGiven(HealingGivenEventArgs e)
        {
            if (HealingGiven != null)
                HealingGiven(e);
        }
    }

    public delegate void DamageGivenEventHandler(DamageGivenEventArgs e);
    public delegate void HealingGivenEventHandler(HealingGivenEventArgs e);
}
