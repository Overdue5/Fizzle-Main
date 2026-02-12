using System;
using System.Collections.Generic;
using Server.Gumps;
using Server.Mobiles;
using Server.Network;
using Server.Spells;
using Server.Spells.Fifth;
using Server.Menus.ItemLists;

namespace Server.Custom.Polymorph
{
    public class SummonCreatureEntry
    {
        //Syntax---> PolymorphEntry(MenuGraphic, Creature, Cliloc#/String, SkillRequired). Check the first example
        public static readonly SummonCreatureEntry chicken = new SummonCreatureEntry(8401, typeof(Chicken), "Chicken", 40.0);
        public static readonly SummonCreatureEntry rabbit = new SummonCreatureEntry(8418, typeof(Rabbit), "Rabbit", 40.0);
        public static readonly SummonCreatureEntry dog = new SummonCreatureEntry(0x020D5, typeof(Dog), "Dog", 40.0);
        public static readonly SummonCreatureEntry cat = new SummonCreatureEntry(8475, typeof(Cat), "Cat", 40.0);
        public static readonly SummonCreatureEntry giantrat = new SummonCreatureEntry(0x20D0, typeof(GiantRat), "Giant Rat", 40.0);
        public static readonly SummonCreatureEntry sheep = new SummonCreatureEntry(0x20E6, typeof(Sheep), "Sheep", 40.0);
        public static readonly SummonCreatureEntry greathart = new SummonCreatureEntry(0x020D4, typeof(GreatHart), "Great Hart", 40.0);
        public static readonly SummonCreatureEntry horse = new SummonCreatureEntry(0x02120, typeof(Horse), "Horse", 45.0);
        public static readonly SummonCreatureEntry alligator = new SummonCreatureEntry(0x020DA, typeof(Alligator), "Alligator", 45.0);
        public static readonly SummonCreatureEntry brownbear = new SummonCreatureEntry(0x020CF, typeof(BrownBear), "Brown Bear", 45.0);
        public static readonly SummonCreatureEntry polarbear = new SummonCreatureEntry(0x020E1, typeof(PolarBear), "Polar Bear", 45.0);
        public static readonly SummonCreatureEntry giantserpent = new SummonCreatureEntry(8444, typeof(GiantSerpent), "Giant Serpent", 60.0);
        public static readonly SummonCreatureEntry scorpion = new SummonCreatureEntry(0x020e4, typeof(Scorpion), "Scorpion", 60.0);
        public static readonly SummonCreatureEntry ghost = new SummonCreatureEntry(8457, typeof(Ghost), "Ghost", 80.0);

        private static readonly SummonCreatureEntry[] m_Entries = new[]
			{
				chicken,
				rabbit,
                dog,
                cat,
                giantrat,
                sheep,
                greathart,
                horse,
                alligator,
                brownbear,
                polarbear,
                giantserpent,
                scorpion,
                ghost
			};

        public static SummonCreatureEntry[] Entries => m_Entries;

        private readonly int m_Art;
        private readonly Type m_Creature;
        private readonly string m_LocName;
        private readonly double m_SkillRequired;
        private static Dictionary<int, SummonCreatureEntry> m_SummonCreatureEntries;

        public static void Initialize()
        {
            m_SummonCreatureEntries = new Dictionary<int, SummonCreatureEntry>();

            for (int i = 0; i < m_Entries.Length; ++i)
                m_SummonCreatureEntries.Add(m_Entries[i].ArtID, m_Entries[i]);
        }

        public int ArtID => m_Art;
        public Type Creature => m_Creature;
        public string LocName => m_LocName;
        public double SkillRequired => m_SkillRequired;
        static public Dictionary<int, SummonCreatureEntry> EntryInfo => m_SummonCreatureEntries;

        private SummonCreatureEntry(int Art, Type Creature, string LocName, double SkillRequired)
        {
            m_Art = Art;
            m_Creature = Creature;
            m_LocName = LocName;
            m_SkillRequired = SkillRequired;
        }
    }

    public class ItemListEntryWithType : ItemListEntry
    {
        public Type ItemType { get; set; }

        public ItemListEntryWithType(string name, Type itemType, int itemID) : base(name, itemID)
        {
            ItemType = itemType;
        }
    }

    public class SummonCreatureMenu : ItemListMenu
    {
        private readonly Mobile m_Caster;
        private readonly Item m_Scroll;

        public SummonCreatureMenu(Mobile caster, Item scroll)
            : base("Select a category to summon:", GetSummonCategories())
        {
            m_Caster = caster;
            m_Scroll = scroll;
        }

        private static ItemListEntry[] GetSummonCategories()
        {
            return new ItemListEntry[]
            {
                new ItemListEntry("Animals", 8401),
                new ItemListEntry("Monsters", 0x20D0)
            };
        }

        public override void OnResponse(NetState state, int index)
        {
            switch (index)
            {
                case 0: // Animals
                    m_Caster.SendMenu(new AnimalsMenu(m_Caster, m_Scroll));
                    break;
                case 1: // Monsters
                    m_Caster.SendMenu(new MonstersMenu(m_Caster, m_Scroll));
                    break;
            }
        }

        private class AnimalsMenu : ItemListMenu
        {
            private readonly Mobile m_Caster;
            private readonly Item m_Scroll;

            public AnimalsMenu(Mobile caster, Item scroll)
                : base("Select an animal to summon:", GetAnimals())
            {
                m_Caster = caster;
                m_Scroll = scroll;
            }

            private static ItemListEntryWithType[] GetAnimals()
            {
                return new ItemListEntryWithType[]
                {
                    new ItemListEntryWithType("Chicken", typeof(Chicken), 8401),
                    new ItemListEntryWithType("Rabbit", typeof(Rabbit), 8418),
                    new ItemListEntryWithType("Dog", typeof(Dog), 0x020D5),
                    new ItemListEntryWithType("Cat", typeof(Cat), 8475),
                    new ItemListEntryWithType("Sheep", typeof(Sheep), 0x20E6),
                    new ItemListEntryWithType("Great Hart", typeof(GreatHart), 0x020D4),
                    new ItemListEntryWithType("Horse", typeof(Horse), 0x02120),
                    new ItemListEntryWithType("Brown Bear", typeof(BrownBear), 0x020CF),
                    new ItemListEntryWithType("Polar Bear", typeof(PolarBear), 0x020E1)
                };
            }

            public override void OnResponse(NetState state, int index)
            {
                var animals = GetAnimals();
                if (index >= 0 && index < animals.Length)
                {
                    var entry = animals[index];
                    SummonCreatureEntry summonEntry = null;

                    // Find the matching SummonCreatureEntry
                    foreach (var e in SummonCreatureEntry.Entries)
                    {
                        if (e.Creature == entry.ItemType)
                        {
                            summonEntry = e;
                            break;
                        }
                    }

                    if (summonEntry != null)
                    {
                        if (m_Caster.Skills[SkillName.Magery].Base < summonEntry.SkillRequired)
                            m_Caster.SendMessage("You are not skilled enough to summon this");
                        else
                        {
                            Spell spell = new SummonCreatureSpell(m_Caster, m_Scroll, summonEntry);
                            spell.Cast();
                        }
                    }
                    else
                    {
                        m_Caster.SendMessage("The selected creature cannot be summoned.");
                    }
                }
            }
        }

        private class MonstersMenu : ItemListMenu
        {
            private readonly Mobile m_Caster;
            private readonly Item m_Scroll;

            public MonstersMenu(Mobile caster, Item scroll)
                : base("Select a monster to summon:", GetMonsters())
            {
                m_Caster = caster;
                m_Scroll = scroll;
            }

            private static ItemListEntryWithType[] GetMonsters()
            {
                return new ItemListEntryWithType[]
                {
                    new ItemListEntryWithType("Giant Rat", typeof(GiantRat), 0x20D0),
                    new ItemListEntryWithType("Alligator", typeof(Alligator), 0x020DA),
                    new ItemListEntryWithType("Giant Serpent", typeof(GiantSerpent), 8444),
                    new ItemListEntryWithType("Scorpion", typeof(Scorpion), 0x020e4),
                    new ItemListEntryWithType("Ghost", typeof(Ghost), 8457)
                };
            }

            public override void OnResponse(NetState state, int index)
            {
                var monsters = GetMonsters();
                if (index >= 0 && index < monsters.Length)
                {
                    var entry = monsters[index];
                    SummonCreatureEntry summonEntry = null;

                    // Find the matching SummonCreatureEntry
                    foreach (var e in SummonCreatureEntry.Entries)
                    {
                        if (e.Creature == entry.ItemType)
                        {
                            summonEntry = e;
                            break;
                        }
                    }

                    if (summonEntry != null)
                    {
                        if (m_Caster.Skills[SkillName.Magery].Base < summonEntry.SkillRequired)
                            m_Caster.SendMessage("You are not skilled enough to summon this");
                        else
                        {
                            Spell spell = new SummonCreatureSpell(m_Caster, m_Scroll, summonEntry);
                            spell.Cast();
                        }
                    }
                    else
                    {
                        m_Caster.SendMessage("The selected creature cannot be summoned.");
                    }
                }
            }
        }
    }
}
