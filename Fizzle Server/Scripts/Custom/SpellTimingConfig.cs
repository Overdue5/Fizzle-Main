using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Server;
using Server.Spells;

namespace Server.Custom
{
    public class SpellTimingConfig
    {
        private static readonly string ConfigFile = Path.Combine(Directory.GetCurrentDirectory(), "../Output/Custom/SpellTimings.cfg");

        public static Dictionary<Type, double> SpellDelays { get; private set; } = new Dictionary<Type, double>();
        public static Dictionary<Type, double> ScrollDelays { get; private set; } = new Dictionary<Type, double>();
        public static List<Type> MagerySpells { get; private set; } = new List<Type>();

        static SpellTimingConfig()
        {
            // Find all magery spell types
            Assembly asm = Assembly.GetExecutingAssembly();
            foreach (Type type in asm.GetTypes())
            {
                if (type.IsSubclassOf(typeof(MagerySpell)) && !type.IsAbstract &&
                    type.Namespace != null && type.Namespace.StartsWith("Server.Spells."))
                {
                    string circlePart = type.Namespace.Substring("Server.Spells.".Length);
                    if (circlePart == "First" || circlePart == "Second" || circlePart == "Third" ||
                        circlePart == "Fourth" || circlePart == "Fifth" || circlePart == "Sixth" ||
                        circlePart == "Seventh" || circlePart == "Eighth")
                    {
                        MagerySpells.Add(type);
                    }
                }
            }
            MagerySpells.Sort((a, b) => a.Name.CompareTo(b.Name));

            Console.WriteLine($"SpellTimingConfig: Found {MagerySpells.Count} magery spells");

            Load();
        }

        public static void Load()
        {
            SpellDelays.Clear();
            ScrollDelays.Clear();

            if (!File.Exists(ConfigFile))
            {
                // Create default file
                Save();
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(ConfigFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (line.StartsWith("#") || string.IsNullOrEmpty(line))
                            continue;

                        string[] parts = line.Split('=');
                        if (parts.Length == 2)
                        {
                            string key = parts[0];
                            Type spellType = null;

                            // Find the type by name
                            foreach (Type type in MagerySpells)
                            {
                                if (type.Name == key)
                                {
                                    spellType = type;
                                    break;
                                }
                                else if (key.StartsWith("Scroll") && type.Name == key.Substring(6))
                                {
                                    spellType = type;
                                    break;
                                }
                            }

                            if (spellType != null && double.TryParse(parts[1], out double delay))
                            {
                                if (key.StartsWith("Scroll"))
                                {
                                    ScrollDelays[spellType] = delay;
                                }
                                else
                                {
                                    SpellDelays[spellType] = delay;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading SpellTimings.cfg: {ex.Message}");
            }
        }

        public static void Save()
        {
            try
            {
                // Ensure directory exists
                string dir = Path.GetDirectoryName(ConfigFile);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                    Console.WriteLine($"Created directory: {dir}");
                }

                using (StreamWriter writer = new StreamWriter(ConfigFile))
                {
                    writer.WriteLine("# Spell Timing Configuration");
                    writer.WriteLine("# Format: SpellName=DelayInSeconds");
                    writer.WriteLine("# Only customized spells are saved");
                    writer.WriteLine();

                    foreach (var kvp in SpellDelays)
                    {
                        writer.WriteLine($"{kvp.Key.Name}={kvp.Value}");
                    }

                    if (ScrollDelays.Count > 0)
                    {
                        writer.WriteLine();
                        writer.WriteLine("# Scroll Timings");
                        writer.WriteLine("# Format: ScrollSpellName=DelayInSeconds");
                        foreach (var kvp in ScrollDelays)
                        {
                            writer.WriteLine($"Scroll{kvp.Key.Name}={kvp.Value}");
                        }
                    }
                }
                Console.WriteLine($"Spell timings saved to {ConfigFile} - {SpellDelays.Count} entries");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving SpellTimings.cfg: {ex.Message}");
            }
        }

        private static double GetDefaultDelay(Type spellType)
        {
            // Determine circle from namespace
            string circlePart = spellType.Namespace?.Substring("Server.Spells.".Length);
            SpellCircle circle;

            switch (circlePart)
            {
                case "First": circle = SpellCircle.First; break;
                case "Second": circle = SpellCircle.Second; break;
                case "Third": circle = SpellCircle.Third; break;
                case "Fourth": circle = SpellCircle.Fourth; break;
                case "Fifth": circle = SpellCircle.Fifth; break;
                case "Sixth": circle = SpellCircle.Sixth; break;
                case "Seventh": circle = SpellCircle.Seventh; break;
                case "Eighth": circle = SpellCircle.Eighth; break;
                default: return 1.0; // fallback
            }

            return GetDefaultDelayForCircle(circle);
        }

        private static double GetDefaultDelayForCircle(SpellCircle circle)
        {
            switch ((int)circle + 1)
            {
                case 1: return 0.75;
                case 2: return 1.00;
                case 3:
                case 4: return 2.10;
                case 5:
                case 6:
                case 7: return 3.20;
                case 8: return 4.30;
                default: return 1.00;
            }
        }

        public static double GetDelay(Type spellType)
        {
            return SpellDelays.ContainsKey(spellType) ? SpellDelays[spellType] : GetDefaultDelay(spellType);
        }

        public static void SetDelay(Type spellType, double delay)
        {
            SpellDelays[spellType] = delay;
            Save();
        }

        public static void ResetDelay(Type spellType)
        {
            if (SpellDelays.ContainsKey(spellType))
            {
                SpellDelays.Remove(spellType);
                Save();
            }
        }

        private static double GetDefaultScrollDelay(Type spellType)
        {
            // Determine circle from namespace
            string circlePart = spellType.Namespace?.Substring("Server.Spells.".Length);
            SpellCircle circle;

            switch (circlePart)
            {
                case "First": circle = SpellCircle.First; break;
                case "Second": circle = SpellCircle.Second; break;
                case "Third": circle = SpellCircle.Third; break;
                case "Fourth": circle = SpellCircle.Fourth; break;
                case "Fifth": circle = SpellCircle.Fifth; break;
                case "Sixth": circle = SpellCircle.Sixth; break;
                case "Seventh": circle = SpellCircle.Seventh; break;
                case "Eighth": circle = SpellCircle.Eighth; break;
                default: return 1.0; // fallback
            }

            switch ((int)circle + 1)
            {
                case 1: return 0.75; // same as spell, but can be customized
                case 2: return 1.00;
                case 3:
                case 4: return 1.00;
                case 5:
                case 6:
                case 7: return 2.10;
                case 8: return 3.10;
                default: return 1.00;
            }
        }

        public static double GetScrollDelay(Type spellType)
        {
            return ScrollDelays.ContainsKey(spellType) ? ScrollDelays[spellType] : GetDefaultScrollDelay(spellType);
        }

        public static void SetScrollDelay(Type spellType, double delay)
        {
            ScrollDelays[spellType] = delay;
            Save();
        }

        public static void ResetScrollDelay(Type spellType)
        {
            if (ScrollDelays.ContainsKey(spellType))
            {
                ScrollDelays.Remove(spellType);
                Save();
            }
        }


    }
}
