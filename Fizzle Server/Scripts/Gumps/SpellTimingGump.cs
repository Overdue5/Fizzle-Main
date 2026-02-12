using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Network;
using Server.Spells;
using Server.Custom;
using Server.Prompts;

namespace Server.Gumps
{
    public enum ConfigMode
    {
        Main,
        Spells,
        Scrolls
    }

    public class SpellTimingGump : Gump
    {
        private readonly Mobile m_From;
        private readonly ConfigMode m_Mode;
        private readonly SpellCircle? m_SelectedCircle;
        private readonly int m_Page;

        public SpellTimingGump(Mobile from, ConfigMode mode = ConfigMode.Main, SpellCircle? selectedCircle = null, int page = 0) : base(50, 50)
        {
            m_From = from;
            m_Mode = mode;
            m_SelectedCircle = selectedCircle;
            m_Page = page;

            AddPage(0);
            AddBackground(0, 0, 600, 500, 5054);

            AddHtml(10, 10, 580, 20, "<CENTER><B>Spell Timing Configuration</B></CENTER>", false, false);

            if (m_Mode == ConfigMode.Main)
            {
                // Show main menu: Spells or Scrolls
                AddHtml(10, 35, 580, 20, "<CENTER>Select Configuration Type:</CENTER>", false, false);

                AddLabel(20, 60, 0, "Spell Timings");
                AddButton(150, 59, 4005, 4007, 400, GumpButtonType.Reply, 0); // Spells

                AddLabel(20, 85, 0, "Scroll Spelltimings");
                AddButton(150, 84, 4005, 4007, 500, GumpButtonType.Reply, 0); // Scrolls

                // Action buttons
                AddButton(250, 420, 4005, 4007, 200, GumpButtonType.Reply, 0); // Save
                AddHtml(285, 420, 100, 20, "Save Changes", false, false);

                AddButton(400, 420, 4005, 4007, 201, GumpButtonType.Reply, 0); // Reload
                AddHtml(435, 420, 100, 20, "Reload Config", false, false);
            }
            else if (m_Mode == ConfigMode.Spells)
            {
                if (!m_SelectedCircle.HasValue)
                {
                    // Show spell circles
                    AddHtml(10, 35, 580, 20, "<CENTER>Select a Spell Circle:</CENTER>", false, false);

                    int y = 60;
                    foreach (SpellCircle circle in Enum.GetValues(typeof(SpellCircle)))
                    {
                        AddLabel(20, y, 0, $"{circle} Circle");
                        AddButton(150, y - 1, 4005, 4007, (int)circle + 1, GumpButtonType.Reply, 0);
                        y += 25;
                    }

                    // Back button
                    AddButton(20, 420, 4014, 4016, 600, GumpButtonType.Reply, 0);
                    AddHtml(55, 420, 100, 20, "Back to Main", false, false);

                    // Action buttons
                    AddButton(250, 420, 4005, 4007, 200, GumpButtonType.Reply, 0); // Save
                    AddHtml(285, 420, 100, 20, "Save Changes", false, false);

                    AddButton(400, 420, 4005, 4007, 201, GumpButtonType.Reply, 0); // Reload
                    AddHtml(435, 420, 100, 20, "Reload Config", false, false);
                }
                else
                {
                    // Show spells in selected circle
                    var allSpells = SpellTimingConfig.MagerySpells;
                    var circleSpells = new List<Type>();

                    string targetCircleName = m_SelectedCircle.Value.ToString(); // "First", "Second", etc.

                    foreach (var spellType in allSpells)
                    {
                        string circlePart = spellType.Namespace?.Substring("Server.Spells.".Length);
                        if (circlePart == targetCircleName)
                            circleSpells.Add(spellType);
                    }

                    // Debug logging
                    Console.WriteLine($"Circle {m_SelectedCircle.Value}: found {circleSpells.Count} spells");
                    foreach (var spell in circleSpells)
                        Console.WriteLine($"  - {spell.Name} ({spell.Namespace})");

                    AddHtml(10, 35, 580, 20, $"<CENTER>{m_SelectedCircle.Value} Circle Spells ({circleSpells.Count} found):</CENTER>", false, false);

                    int endIndex = 0;

                    if (circleSpells.Count == 0)
                    {
                        AddHtml(20, 60, 560, 100, "<CENTER>No spells found in this circle.<br><br>Debug info:<br>Total magery spells: " + SpellTimingConfig.MagerySpells.Count + "</CENTER>", false, false);
                    }
                    else
                    {
                        int spellsPerPage = 12;
                        int startIndex = m_Page * spellsPerPage;
                        endIndex = Math.Min(startIndex + spellsPerPage, circleSpells.Count);

                        int y = 60;
                        for (int i = startIndex; i < endIndex; i++)
                        {
                            Type spellType = circleSpells[i];
                            double delay = SpellTimingConfig.GetDelay(spellType);
                            string displayName = spellType.Name.Replace("Spell", "").Replace(" ", "");

                            AddLabel(20, y, 0, $"{displayName}: {delay}s");
                            AddButton(200, y - 1, 4005, 4007, i + 100, GumpButtonType.Reply, 0); // Edit button
                            y += 25;
                        }
                    }

                    // Navigation buttons
                    if (m_Page > 0)
                        AddButton(20, 450, 4014, 4016, 2000 + m_Page - 1, GumpButtonType.Reply, 0); // Previous
                    if (endIndex < circleSpells.Count)
                        AddButton(550, 450, 4005, 4007, 2000 + m_Page + 1, GumpButtonType.Reply, 0); // Next

                    AddHtml(55, 450, 100, 20, m_Page > 0 ? "Previous" : "", false, false);
                    AddHtml(485, 450, 50, 20, endIndex < circleSpells.Count ? "Next" : "", false, false);

                    // Back button
                    AddButton(20, 420, 4014, 4016, 300, GumpButtonType.Reply, 0);
                    AddHtml(55, 420, 100, 20, "Back to Circles", false, false);

                    // Action buttons
                    AddButton(250, 420, 4005, 4007, 200, GumpButtonType.Reply, 0); // Save
                    AddHtml(285, 420, 100, 20, "Save Changes", false, false);

                    AddButton(400, 420, 4005, 4007, 201, GumpButtonType.Reply, 0); // Reload
                    AddHtml(435, 420, 100, 20, "Reload Config", false, false);
                }
            }
            else if (m_Mode == ConfigMode.Scrolls)
            {
                if (!m_SelectedCircle.HasValue)
                {
                    // Show scroll circles
                    AddHtml(10, 35, 580, 20, "<CENTER>Select a Scroll Circle:</CENTER>", false, false);

                    int y = 60;
                    foreach (SpellCircle circle in Enum.GetValues(typeof(SpellCircle)))
                    {
                        AddLabel(20, y, 0, $"{circle} Circle");
                        AddButton(150, y - 1, 4005, 4007, (int)circle + 1, GumpButtonType.Reply, 0);
                        y += 25;
                    }

                    // Back button
                    AddButton(20, 420, 4014, 4016, 600, GumpButtonType.Reply, 0);
                    AddHtml(55, 420, 100, 20, "Back to Main", false, false);

                    // Action buttons
                    AddButton(250, 420, 4005, 4007, 200, GumpButtonType.Reply, 0); // Save
                    AddHtml(285, 420, 100, 20, "Save Changes", false, false);

                    AddButton(400, 420, 4005, 4007, 201, GumpButtonType.Reply, 0); // Reload
                    AddHtml(435, 420, 100, 20, "Reload Config", false, false);
                }
                else
                {
                    // Show spells in selected circle for scroll timings
                    var allSpells = SpellTimingConfig.MagerySpells;
                    var circleSpells = new List<Type>();

                    string targetCircleName = m_SelectedCircle.Value.ToString(); // "First", "Second", etc.

                    foreach (var spellType in allSpells)
                    {
                        string circlePart = spellType.Namespace?.Substring("Server.Spells.".Length);
                        if (circlePart == targetCircleName)
                            circleSpells.Add(spellType);
                    }

                    // Debug logging
                    Console.WriteLine($"Scroll Circle {m_SelectedCircle.Value}: found {circleSpells.Count} spells");
                    foreach (var spell in circleSpells)
                        Console.WriteLine($"  - {spell.Name} ({spell.Namespace})");

                    AddHtml(10, 35, 580, 20, $"<CENTER>{m_SelectedCircle.Value} Circle Scroll Spells ({circleSpells.Count} found):</CENTER>", false, false);

                    int endIndex = 0;

                    if (circleSpells.Count == 0)
                    {
                        AddHtml(20, 60, 560, 100, "<CENTER>No spells found in this circle.<br><br>Debug info:<br>Total magery spells: " + SpellTimingConfig.MagerySpells.Count + "</CENTER>", false, false);
                    }
                    else
                    {
                        int spellsPerPage = 12;
                        int startIndex = m_Page * spellsPerPage;
                        endIndex = Math.Min(startIndex + spellsPerPage, circleSpells.Count);

                        int y = 60;
                        for (int i = startIndex; i < endIndex; i++)
                        {
                            Type spellType = circleSpells[i];
                            double delay = SpellTimingConfig.GetScrollDelay(spellType);
                            string displayName = spellType.Name.Replace("Spell", "").Replace(" ", "");

                            AddLabel(20, y, 0, $"{displayName}: {delay}s");
                            AddButton(200, y - 1, 4005, 4007, i + 100, GumpButtonType.Reply, 0); // Edit button
                            y += 25;
                        }
                    }

                    // Navigation buttons
                    if (m_Page > 0)
                        AddButton(20, 450, 4014, 4016, 2000 + m_Page - 1, GumpButtonType.Reply, 0); // Previous
                    if (endIndex < circleSpells.Count)
                        AddButton(550, 450, 4005, 4007, 2000 + m_Page + 1, GumpButtonType.Reply, 0); // Next

                    AddHtml(55, 450, 100, 20, m_Page > 0 ? "Previous" : "", false, false);
                    AddHtml(485, 450, 50, 20, endIndex < circleSpells.Count ? "Next" : "", false, false);

                    // Back button
                    AddButton(20, 420, 4014, 4016, 300, GumpButtonType.Reply, 0);
                    AddHtml(55, 420, 100, 20, "Back to Circles", false, false);

                    // Action buttons
                    AddButton(250, 420, 4005, 4007, 200, GumpButtonType.Reply, 0); // Save
                    AddHtml(285, 420, 100, 20, "Save Changes", false, false);

                    AddButton(400, 420, 4005, 4007, 201, GumpButtonType.Reply, 0); // Reload
                    AddHtml(435, 420, 100, 20, "Reload Config", false, false);
                }
            }
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (info.ButtonID == 400) // Spells
            {
                m_From.SendGump(new SpellTimingGump(m_From, ConfigMode.Spells));
            }
            else if (info.ButtonID == 500) // Scrolls
            {
                m_From.SendGump(new SpellTimingGump(m_From, ConfigMode.Scrolls));
            }
            else if (info.ButtonID == 600) // Back to main
            {
                m_From.SendGump(new SpellTimingGump(m_From, ConfigMode.Main));
            }
            else if (info.ButtonID >= 1 && info.ButtonID <= 8) // Circle selection
            {
                SpellCircle selectedCircle = (SpellCircle)(info.ButtonID - 1);
                if (m_Mode == ConfigMode.Spells || m_Mode == ConfigMode.Scrolls)
                {
                    m_From.SendGump(new SpellTimingGump(m_From, m_Mode, selectedCircle, 0));
                }
            }
            else if (info.ButtonID >= 100 && info.ButtonID < 200 && m_SelectedCircle.HasValue) // Spell/Scroll delay edit
            {
                int spellIndex = info.ButtonID - 100;
                var allSpells = SpellTimingConfig.MagerySpells;
                var circleSpells = new List<Type>();

                string targetCircleName = m_SelectedCircle.Value.ToString();

                foreach (var spellType in allSpells)
                {
                    string circlePart = spellType.Namespace?.Substring("Server.Spells.".Length);
                    if (circlePart == targetCircleName)
                        circleSpells.Add(spellType);
                }

                if (spellIndex >= 0 && spellIndex < circleSpells.Count)
                {
                    Type spellType = circleSpells[spellIndex];
                    if (m_Mode == ConfigMode.Spells)
                    {
                        m_From.Prompt = new SpellTimingPrompt(spellType, m_SelectedCircle.Value, m_Page);
                        m_From.SendMessage("Enter the new cast delay in seconds for {0}:", spellType.Name);
                    }
                    else if (m_Mode == ConfigMode.Scrolls)
                    {
                        m_From.Prompt = new ScrollTimingPrompt(spellType, m_SelectedCircle.Value, m_Page);
                        m_From.SendMessage("Enter the new cast delay in seconds for {0} scrolls:", spellType.Name);
                    }
                }
            }

            else if (info.ButtonID >= 2000 && info.ButtonID < 2100 && m_SelectedCircle.HasValue) // Page navigation
            {
                int newPage = info.ButtonID - 2000;
                m_From.SendGump(new SpellTimingGump(m_From, m_Mode, m_SelectedCircle.Value, newPage));
            }
            else if (info.ButtonID == 200) // Save
            {
                SpellTimingConfig.Save();
                m_From.SendMessage("Spell timings saved to file.");
                m_From.SendGump(new SpellTimingGump(m_From, m_Mode, m_SelectedCircle, m_Page));
            }
            else if (info.ButtonID == 201) // Reload
            {
                SpellTimingConfig.Load();
                m_From.SendMessage("Spell timings reloaded from file.");
                m_From.SendGump(new SpellTimingGump(m_From, m_Mode, m_SelectedCircle, m_Page));
            }
            else if (info.ButtonID == 300 && m_SelectedCircle.HasValue) // Back to circles
            {
                m_From.SendGump(new SpellTimingGump(m_From, m_Mode, null, 0));
            }
        }

        private class SpellTimingPrompt : Prompt
        {
            private readonly Type m_SpellType;
            private readonly SpellCircle m_Circle;
            private readonly int m_Page;

            public SpellTimingPrompt(Type spellType, SpellCircle circle, int page)
            {
                m_SpellType = spellType;
                m_Circle = circle;
                m_Page = page;
            }

            public override void OnResponse(Mobile from, string text)
            {
                if (double.TryParse(text, out double delay))
                {
                    Console.WriteLine($"Setting delay for {m_SpellType.Name} to {delay}");
                    SpellTimingConfig.SetDelay(m_SpellType, delay);
                    from.SendMessage("Cast delay for {0} set to {1} seconds.", m_SpellType.Name, delay);
                }
                else
                {
                    from.SendMessage("Invalid number. Please enter a valid decimal number.");
                }

                from.SendGump(new SpellTimingGump(from, ConfigMode.Spells, m_Circle, m_Page));
            }

            public override void OnCancel(Mobile from)
            {
                from.SendGump(new SpellTimingGump(from, ConfigMode.Spells, m_Circle, m_Page));
            }
        }

        private class ScrollTimingPrompt : Prompt
        {
            private readonly Type m_SpellType;
            private readonly SpellCircle m_Circle;
            private readonly int m_Page;

            public ScrollTimingPrompt(Type spellType, SpellCircle circle, int page)
            {
                m_SpellType = spellType;
                m_Circle = circle;
                m_Page = page;
            }

            public override void OnResponse(Mobile from, string text)
            {
                if (double.TryParse(text, out double delay))
                {
                    Console.WriteLine($"Setting scroll delay for {m_SpellType.Name} to {delay}");
                    SpellTimingConfig.SetScrollDelay(m_SpellType, delay);
                    from.SendMessage("Cast delay for {0} scrolls set to {1} seconds.", m_SpellType.Name, delay);
                }
                else
                {
                    from.SendMessage("Invalid number. Please enter a valid decimal number.");
                }

                from.SendGump(new SpellTimingGump(from, ConfigMode.Scrolls, m_Circle, m_Page));
            }

            public override void OnCancel(Mobile from)
            {
                from.SendGump(new SpellTimingGump(from, ConfigMode.Scrolls, m_Circle, m_Page));
            }
        }

    }
}
