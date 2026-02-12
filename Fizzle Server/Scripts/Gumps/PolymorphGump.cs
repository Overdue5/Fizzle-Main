using System.Collections.Generic;
using Server.Gumps;
using Server.Network;
using Server.Spells;
using Server.Spells.Seventh;
using Solaris.CliLocHandler;
using Server.Menus.ItemLists;
using Server.Mobiles;

namespace Server.Custom.Polymorph
{
    public enum StatModType
    {
        None,
        Strength,
        Dexterity,
        Intelligence,
        Armor,
        MinDamage,
        MaxDamage,
        SwingSpeed
    }

    public class StatMod
    {
        private readonly int m_Value;
        private readonly StatModType m_Type;

        public int Value => m_Value;
        public StatModType Type => m_Type;

        public StatMod(StatModType type, int value)
        {
            m_Type = type;
            m_Value = value;
        }
    }

    public class PolymorphEntry
    {
        //Syntax---> PolymorphEntry(MenuGraphic, BodyId, Cliloc#/String, StatMods, SkillRequired). Check the first example
        public static readonly PolymorphEntry Chicken = new PolymorphEntry(8401, 0xD0, 1015236, new[] { new StatMod(StatModType.Strength, -50), new StatMod(StatModType.Dexterity, -50) }, 40.0);
        public static readonly PolymorphEntry Dog = new PolymorphEntry(8405, 0xD9, 1015237, new[] { new StatMod(StatModType.Strength, -50), new StatMod(StatModType.Dexterity, -50) }, 40.0);
        public static readonly PolymorphEntry Cat = new PolymorphEntry(8475, 0xC9, "Cat", new[] { new StatMod(StatModType.Strength, -50), new StatMod(StatModType.Dexterity, -50) }, 40.0);
        public static readonly PolymorphEntry Wolf = new PolymorphEntry(8426, 0xE1, 1015238, new[] { new StatMod(StatModType.Armor, 5), new StatMod(StatModType.MinDamage, 5), new StatMod(StatModType.MaxDamage, 10), new StatMod(StatModType.SwingSpeed, 250) }, 40.0);
        public static readonly PolymorphEntry Panther = new PolymorphEntry(8473, 0xD6, 1015239, new[] { new StatMod(StatModType.Dexterity, 10), new StatMod(StatModType.Armor, 10), new StatMod(StatModType.MinDamage, 10), new StatMod(StatModType.MaxDamage, 15), new StatMod(StatModType.SwingSpeed, 250) }, 40.0);
        public static readonly PolymorphEntry Gorilla = new PolymorphEntry(8437, 0x1D, 1015240, new[] { new StatMod(StatModType.Armor, 10), new StatMod(StatModType.MinDamage, 10), new StatMod(StatModType.MaxDamage, 15), new StatMod(StatModType.SwingSpeed, 300) }, 40.0);
        public static readonly PolymorphEntry BlackBear = new PolymorphEntry(8399, 0xD3, 1015241, new[] { new StatMod(StatModType.Armor, 15), new StatMod(StatModType.MinDamage, 10), new StatMod(StatModType.MaxDamage, 20), new StatMod(StatModType.SwingSpeed, 300) }, 45.0);
        public static readonly PolymorphEntry GrizzlyBear = new PolymorphEntry(8411, 0xD4, 1015242, new[] { new StatMod(StatModType.Armor, 15), new StatMod(StatModType.MinDamage, 10), new StatMod(StatModType.MaxDamage, 20), new StatMod(StatModType.SwingSpeed, 300) }, 45.0);
        public static readonly PolymorphEntry PolarBear = new PolymorphEntry(8417, 0xD5, 1015243, new[] { new StatMod(StatModType.Armor, 15), new StatMod(StatModType.MinDamage, 10), new StatMod(StatModType.MaxDamage, 20), new StatMod(StatModType.SwingSpeed, 300) }, 45.0);
        public static readonly PolymorphEntry Horse = new PolymorphEntry(8481, 0xCC, "Horse", new[] { new StatMod(StatModType.None, 0) }, 45.0);
        public static readonly PolymorphEntry HumanMale = new PolymorphEntry(8397, 0x190, 1015244, new[] { new StatMod(StatModType.None, 0) }, 40.0);
        public static readonly PolymorphEntry HumanFemale = new PolymorphEntry(8398, 0x191, 1015254, new[] { new StatMod(StatModType.None, 0) }, 40.0);
        public static readonly PolymorphEntry Slime = new PolymorphEntry(8424, 0x33, 1015246, new[] { new StatMod(StatModType.Strength, -20), new StatMod(StatModType.Dexterity, 20), new StatMod(StatModType.MinDamage, 5), new StatMod(StatModType.MaxDamage, 15), new StatMod(StatModType.SwingSpeed, 200) }, 50.0);
        public static readonly PolymorphEntry Orc = new PolymorphEntry(8416, 0x11, 1015247, new[] { new StatMod(StatModType.Armor, 20), new StatMod(StatModType.MinDamage, 15), new StatMod(StatModType.MaxDamage, 20), new StatMod(StatModType.SwingSpeed, 300) }, 55.0);
        public static readonly PolymorphEntry LizardMan = new PolymorphEntry(8414, 0x24, 1015248, new[] { new StatMod(StatModType.Armor, 20), new StatMod(StatModType.MinDamage, 15), new StatMod(StatModType.MaxDamage, 25), new StatMod(StatModType.SwingSpeed, 300) }, 60.0);
        public static readonly PolymorphEntry Gargoyle = new PolymorphEntry(8409, 0x04, 1015249, new[] { new StatMod(StatModType.Strength, 30), new StatMod(StatModType.Dexterity, -8), new StatMod(StatModType.Armor, 25), new StatMod(StatModType.MinDamage, 15), new StatMod(StatModType.MaxDamage, 35), new StatMod(StatModType.SwingSpeed, 350) }, 63.0);
        public static readonly PolymorphEntry Ogre = new PolymorphEntry(8415, 0x01, 1015250, new[] { new StatMod(StatModType.Strength, 50), new StatMod(StatModType.Dexterity, -11), new StatMod(StatModType.Armor, 30), new StatMod(StatModType.MinDamage, 20), new StatMod(StatModType.MaxDamage, 40), new StatMod(StatModType.SwingSpeed, 400) }, 68.0);
        public static readonly PolymorphEntry Troll = new PolymorphEntry(8425, 0x36, 1015251, new[] { new StatMod(StatModType.Strength, 60), new StatMod(StatModType.Dexterity, -13), new StatMod(StatModType.Armor, 30), new StatMod(StatModType.MinDamage, 20), new StatMod(StatModType.MaxDamage, 45), new StatMod(StatModType.SwingSpeed, 400) }, 70.0);
        public static readonly PolymorphEntry Ettin = new PolymorphEntry(8408, 0x02, 1015252, new[] { new StatMod(StatModType.Strength, 80), new StatMod(StatModType.Dexterity, -19), new StatMod(StatModType.Armor, 35), new StatMod(StatModType.MinDamage, 25), new StatMod(StatModType.MaxDamage, 50), new StatMod(StatModType.SwingSpeed, 400) }, 73.0);
        public static readonly PolymorphEntry GiantSerpent = new PolymorphEntry(8446, 0x15, "Giant Serpent", new[] { new StatMod(StatModType.Strength, 115), new StatMod(StatModType.Dexterity, -23), new StatMod(StatModType.Armor, 35), new StatMod(StatModType.MinDamage, 30), new StatMod(StatModType.MaxDamage, 55), new StatMod(StatModType.SwingSpeed, 450) }, 75.0);
        public static readonly PolymorphEntry Daemon = new PolymorphEntry(8403, 0x09, 1015253, new[] { new StatMod(StatModType.Strength, 150), new StatMod(StatModType.Dexterity, -39), new StatMod(StatModType.Armor, 40) }, 85.0);
        public static readonly PolymorphEntry Dragon = new PolymorphEntry(8406, 0x3B, "Dragon", new[] { new StatMod(StatModType.Strength, 150), new StatMod(StatModType.Dexterity, -47), new StatMod(StatModType.Armor, 45), new StatMod(StatModType.MinDamage, 35), new StatMod(StatModType.MaxDamage, 60), new StatMod(StatModType.SwingSpeed, 500) }, 98.0);

        private static readonly PolymorphEntry[] m_Entries = new[]
			{
				Chicken,
				Dog,
                Cat,
				Wolf,
				Panther,
				Gorilla,
				BlackBear,
				GrizzlyBear,
				PolarBear,
                Horse,
				HumanMale,
				HumanFemale,
				Slime,
				Orc,
				LizardMan,
				Gargoyle,
				Ogre,
				Troll,
				Ettin,
                GiantSerpent,
				Daemon,
                Dragon
			};

        private readonly int m_Art;
        private readonly int m_Body;
        private readonly int m_Num;
        private readonly string m_LocName;
        private readonly StatMod[] m_StatMods;
        private readonly double m_SkillRequired;
        private static Dictionary<int, PolymorphEntry> m_PolymorphEntries;

        public static void Initialize()
        {
            m_PolymorphEntries = new Dictionary<int, PolymorphEntry>();

            for (int i = 0; i < m_Entries.Length; ++i)
                m_PolymorphEntries.Add(m_Entries[i].ArtID, m_Entries[i]);
        }

        public int ArtID => m_Art;
        public int BodyID => m_Body;
        public int LocNumber => m_Num;
        public string LocName => m_LocName;
        public StatMod[] StatMods => m_StatMods;
        public double SkillRequired => m_SkillRequired;
        static public Dictionary<int, PolymorphEntry> EntryInfo => m_PolymorphEntries;

        private PolymorphEntry(int Art, int Body, int LocNum, StatMod[] StatMods, double SkillRequired)
        {
            m_Art = Art;
            m_Body = Body;
            m_Num = LocNum;
            m_StatMods = StatMods;
            m_SkillRequired = SkillRequired;
        }

        private PolymorphEntry(int Art, int Body, string LocName, StatMod[] StatMods, double SkillRequired)
        {
            m_Art = Art;
            m_Body = Body;
            m_LocName = LocName;
            m_StatMods = StatMods;
            m_SkillRequired = SkillRequired;
        }

        public string GetName()
        {
            if (m_LocName != null)
                return m_LocName;
            if (m_Num > 0)
                return CliLoc.LocToString(m_Num);
            return "Name error";
        }
    }

    public class PolymorphMainMenu : ItemListMenu
    {
        private readonly Mobile m_Caster;
        private readonly Item m_Scroll;

        public PolymorphMainMenu(Mobile caster, Item scroll)
            : base("Select a category to polymorph into:", GetCategories())
        {
            m_Caster = caster;
            m_Scroll = scroll;
        }

        private static ItemListEntry[] GetCategories()
        {
            return new ItemListEntry[]
            {
                new ItemListEntry("Animals", 8405), // Dog
                new ItemListEntry("Monsters", 8406) // Dragon
            };
        }

        public override void OnResponse(NetState state, int index)
        {
            switch (index)
            {
                case 0: // Animals
                    m_Caster.SendMenu(new PolymorphCategoryMenu(m_Caster, m_Scroll, 0));
                    break;
                case 1: // Monsters
                    m_Caster.SendMenu(new PolymorphCategoryMenu(m_Caster, m_Scroll, 1));
                    break;
            }
        }
    }

    public class PolymorphCategoryMenu : ItemListMenu
    {
        private readonly Mobile m_Caster;
        private readonly Item m_Scroll;
        private readonly int m_CategoryIndex;

        public PolymorphCategoryMenu(Mobile caster, Item scroll, int categoryIndex)
            : base("Select a polymorph form:", GetEntries(caster, categoryIndex))
        {
            m_Caster = caster;
            m_Scroll = scroll;
            m_CategoryIndex = categoryIndex;
        }

        private static ItemListEntry[] GetEntries(Mobile caster, int categoryIndex)
        {
            List<ItemListEntry> entries = new List<ItemListEntry>();
            PolymorphCategory[] categories = new PolymorphCategory[]
            {
                new PolymorphCategory(1015235, // Animals
                    PolymorphEntry.Chicken,
                    PolymorphEntry.Dog,
                    PolymorphEntry.Cat,
                    PolymorphEntry.Wolf,
                    PolymorphEntry.Panther,
                    PolymorphEntry.Gorilla,
                    PolymorphEntry.BlackBear,
                    PolymorphEntry.GrizzlyBear,
                    PolymorphEntry.PolarBear,
                    PolymorphEntry.Horse,
                    PolymorphEntry.HumanMale),

                new PolymorphCategory(1015245, // Monsters
                    PolymorphEntry.Slime,
                    PolymorphEntry.Orc,
                    PolymorphEntry.LizardMan,
                    PolymorphEntry.Gargoyle,
                    PolymorphEntry.Ogre,
                    PolymorphEntry.Troll,
                    PolymorphEntry.Ettin,
                    PolymorphEntry.GiantSerpent,
                    PolymorphEntry.Daemon,
                    PolymorphEntry.Dragon,
                    PolymorphEntry.HumanFemale)
            };

            PolymorphCategory cat = categories[categoryIndex];
            foreach (PolymorphEntry entry in cat.Entries)
            {
                if (caster.Skills[SkillName.Magery].Base >= entry.SkillRequired)
                {
                    entries.Add(new ItemListEntry(entry.GetName(), entry.ArtID));
                }
            }

            return entries.ToArray();
        }

        public override void OnResponse(NetState state, int index)
        {
            PolymorphCategory[] categories = new PolymorphCategory[]
            {
                new PolymorphCategory(1015235, // Animals
                    PolymorphEntry.Chicken,
                    PolymorphEntry.Dog,
                    PolymorphEntry.Cat,
                    PolymorphEntry.Wolf,
                    PolymorphEntry.Panther,
                    PolymorphEntry.Gorilla,
                    PolymorphEntry.BlackBear,
                    PolymorphEntry.GrizzlyBear,
                    PolymorphEntry.PolarBear,
                    PolymorphEntry.Horse,
                    PolymorphEntry.HumanMale),

                new PolymorphCategory(1015245, // Monsters
                    PolymorphEntry.Slime,
                    PolymorphEntry.Orc,
                    PolymorphEntry.LizardMan,
                    PolymorphEntry.Gargoyle,
                    PolymorphEntry.Ogre,
                    PolymorphEntry.Troll,
                    PolymorphEntry.Ettin,
                    PolymorphEntry.GiantSerpent,
                    PolymorphEntry.Daemon,
                    PolymorphEntry.Dragon,
                    PolymorphEntry.HumanFemale)
            };

            PolymorphCategory cat = categories[m_CategoryIndex];
            List<PolymorphEntry> availableEntries = new List<PolymorphEntry>();
            foreach (PolymorphEntry entry in cat.Entries)
            {
                if (m_Caster.Skills[SkillName.Magery].Base >= entry.SkillRequired)
                {
                    availableEntries.Add(entry);
                }
            }

            if (index >= 0 && index < availableEntries.Count)
            {
                PolymorphEntry selectedEntry = availableEntries[index];
                Spell spell = new PolymorphSpell(m_Caster, m_Scroll, selectedEntry);
                spell.Cast();
            }
        }

        private class PolymorphCategory
        {
            private readonly int m_Num;
            private readonly PolymorphEntry[] m_Entries;

            public PolymorphCategory(int num, params PolymorphEntry[] entries)
            {
                m_Num = num;
                m_Entries = entries;
            }

            public PolymorphEntry[] Entries => m_Entries;
            public int LocNumber => m_Num;
        }
    }
}
