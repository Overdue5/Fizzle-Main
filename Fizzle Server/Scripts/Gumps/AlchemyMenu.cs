using System;
using System.Collections.Generic;
using Server.Gumps;
using Server.Network;
using Server.Engines.Craft;
using Server.Items;
using Server.Mobiles;
using Server.Menus.ItemLists;

namespace Server.Engines.Craft
{
    public class NewAlchemyMenu : ItemListMenu
    {
        private readonly Mobile m_From;
        private readonly CraftSystem m_CraftSystem;
        private readonly BaseTool m_Tool;
        private readonly int m_Message;

        public NewAlchemyMenu(Mobile from, CraftSystem craftSystem, BaseTool tool, int message)
            : base("Select a category to craft:", GetCraftCategories(from, craftSystem))
        {
            m_From = from;
            m_CraftSystem = craftSystem;
            m_Tool = tool;
            m_Message = message;

            if (m_Message != 0)
            {
                from.SendLocalizedMessage(m_Message);
            }
        }

        /// <summary>
        /// Metodo wrapper per verificare i materiali e aprire il menu se i materiali sono sufficienti.
        /// </summary>
        public static void OpenMenuWithMaterialCheck(Mobile from, CraftSystem craftSystem, BaseTool tool, int message)
        {
            // Verifica dei materiali
            if (!HasRequiredMaterials(from, craftSystem))
            {
                from.SendMessage("You do not have the necessary materials to craft any items.");
                return;
            }

            // Se i materiali sono sufficienti, apri il menu
            from.SendMenu(new NewAlchemyMenu(from, craftSystem, tool, message));
        }

        /// <summary>
        /// Controlla i materiali
        /// </summary>
        private static bool HasRequiredMaterials(Mobile from, CraftSystem craftSystem)
        {
            foreach (CraftItem craftItem in craftSystem.CraftItems)
            {
                bool hasMaterials = true;
                foreach (CraftRes craftRes in craftItem.Resources)
                {
                    if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                    {
                        hasMaterials = false;
                        break;
                    }
                }

                if (hasMaterials)
                {
                    return true;
                }
            }

            return false;
        }

        private static ItemListEntry[] GetCraftCategories(Mobile from, CraftSystem craftSystem)
        {
            List<ItemListEntry> categories = new List<ItemListEntry>();

            if (RefreshPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Refresh Potions", 3851)); // Refresh Potion
            }
            if (AgilityPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Agility Potions", 3848)); // Agility Potion
            }
            if (NightsightPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Nightsight Potions", 3846)); // Night Sight Potion
            }
            if (HealPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Heal Potions", 3852)); // Heal Potion
            }
            if (StrengthPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Strength Potions", 3849)); // Strength Potion
            }
            if (PoisonPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Poison Potions", 3850)); // Poison Potion
            }
            if (CurePotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Cure Potions", 3847)); // Cure Potion
            }
            if (ExplosionPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Explosion Potions", 3853)); // Explosion Potion
            }
            if (MiscPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Misc Potions", 6235)); // Misc Potions
            }
            if (ConflagrationPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Conflagration Potions", 3853)); // Explosion Potion (fallback)
            }
            if (ConfusionBlastPotionMenu.HasCraftableItems(from, craftSystem))
            {
                categories.Add(new ItemListEntry("Confusion Blast Potions", 3853)); // Explosion Potion (fallback)
            }

            return categories.ToArray();
        }

        public override void OnResponse(NetState state, int index)
        {
            var categories = GetCraftCategories(m_From, m_CraftSystem);

            if (index >= 0 && index < categories.Length)
            {
                var category = categories[index].Name;

                switch (category)
                {
                    case "Refresh Potions":
                        m_From.SendMenu(new RefreshPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Agility Potions":
                        m_From.SendMenu(new AgilityPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Nightsight Potions":
                        m_From.SendMenu(new NightsightPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Heal Potions":
                        m_From.SendMenu(new HealPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Strength Potions":
                        m_From.SendMenu(new StrengthPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Poison Potions":
                        m_From.SendMenu(new PoisonPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Cure Potions":
                        m_From.SendMenu(new CurePotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Explosion Potions":
                        m_From.SendMenu(new ExplosionPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Misc Potions":
                        m_From.SendMenu(new MiscPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Conflagration Potions":
                        m_From.SendMenu(new ConflagrationPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    case "Confusion Blast Potions":
                        m_From.SendMenu(new ConfusionBlastPotionMenu(m_From, m_CraftSystem, m_Tool));
                        break;
                    default:
                        m_From.SendMessage("Invalid selection.");
                        break;
                }
            }
            else
            {
                m_From.SendMessage("Invalid selection.");
            }
        }

        // Helper method to get display names for potions
        private static string GetPotionDisplayName(Type potionType)
        {
            if (potionType == typeof(RefreshPotion)) return "Refresh Potion";
            if (potionType == typeof(TotalRefreshPotion)) return "Total Refresh Potion";
            if (potionType == typeof(AgilityPotion)) return "Agility Potion";
            if (potionType == typeof(GreaterAgilityPotion)) return "Greater Agility Potion";
            if (potionType == typeof(NightSightPotion)) return "Night Sight Potion";
            if (potionType == typeof(LesserHealPotion)) return "Lesser Heal Potion";
            if (potionType == typeof(HealPotion)) return "Heal Potion";
            if (potionType == typeof(GreaterHealPotion)) return "Greater Heal Potion";
            if (potionType == typeof(StrengthPotion)) return "Strength Potion";
            if (potionType == typeof(GreaterStrengthPotion)) return "Greater Strength Potion";
            if (potionType == typeof(LesserPoisonPotion)) return "Lesser Poison Potion";
            if (potionType == typeof(PoisonPotion)) return "Poison Potion";
            if (potionType == typeof(GreaterPoisonPotion)) return "Greater Poison Potion";
            if (potionType == typeof(DeadlyPoisonPotion)) return "Deadly Poison Potion";
            if (potionType == typeof(LesserCurePotion)) return "Lesser Cure Potion";
            if (potionType == typeof(CurePotion)) return "Cure Potion";
            if (potionType == typeof(GreaterCurePotion)) return "Greater Cure Potion";
            if (potionType == typeof(LesserExplosionPotion)) return "Lesser Explosion Potion";
            if (potionType == typeof(ExplosionPotion)) return "Explosion Potion";
            if (potionType == typeof(GreaterExplosionPotion)) return "Greater Explosion Potion";
            if (potionType == typeof(LesserManaPotion)) return "Lesser Mana Potion";
            if (potionType == typeof(ManaPotion)) return "Mana Potion";
            if (potionType == typeof(TotalManaPotion)) return "Total Mana Potion";
            if (potionType == typeof(ShrinkPotion)) return "Shrink Potion";
            if (potionType == typeof(InvisibilityPotion)) return "Invisibility Potion";
            if (potionType == typeof(SmokeBomb)) return "Smoke Bomb";
            if (potionType == typeof(ConflagrationPotion)) return "Conflagration Potion";
            if (potionType == typeof(GreaterConflagrationPotion)) return "Greater Conflagration Potion";
            if (potionType == typeof(ConfusionBlastPotion)) return "Confusion Blast Potion";
            if (potionType == typeof(GreaterConfusionBlastPotion)) return "Greater Confusion Blast Potion";
            return potionType.Name; // Fallback
        }

        // Helper method to get correct ItemID for potions
        private static int GetPotionItemID(Type potionType)
        {
            if (potionType == typeof(RefreshPotion) || potionType == typeof(TotalRefreshPotion))
                return 3851; // Refresh Potion
            if (potionType == typeof(AgilityPotion) || potionType == typeof(GreaterAgilityPotion))
                return 3848; // Agility Potion
            if (potionType == typeof(NightSightPotion))
                return 3846; // Night Sight Potion
            if (potionType == typeof(LesserHealPotion) || potionType == typeof(HealPotion) || potionType == typeof(GreaterHealPotion))
                return 3852; // Heal Potion
            if (potionType == typeof(StrengthPotion) || potionType == typeof(GreaterStrengthPotion))
                return 3849; // Strength Potion
            if (potionType == typeof(LesserPoisonPotion) || potionType == typeof(PoisonPotion) || potionType == typeof(GreaterPoisonPotion) || potionType == typeof(DeadlyPoisonPotion))
                return 3850; // Poison Potion
            if (potionType == typeof(LesserCurePotion) || potionType == typeof(CurePotion) || potionType == typeof(GreaterCurePotion))
                return 3847; // Cure Potion
            if (potionType == typeof(LesserExplosionPotion) || potionType == typeof(ExplosionPotion) || potionType == typeof(GreaterExplosionPotion) ||
                potionType == typeof(ConflagrationPotion) || potionType == typeof(GreaterConflagrationPotion) ||
                potionType == typeof(ConfusionBlastPotion) || potionType == typeof(GreaterConfusionBlastPotion) || potionType == typeof(SmokeBomb))
                return 3853; // Explosion Potion
            if (potionType == typeof(LesserManaPotion) || potionType == typeof(ManaPotion) || potionType == typeof(TotalManaPotion))
                return 3853; // Mana Potion
            if (potionType == typeof(ShrinkPotion))
                return 3851; // Shrink Potion
            if (potionType == typeof(InvisibilityPotion))
                return 3851; // Invisibility Potion

            return CraftItem.ItemIDOf(potionType); // Fallback
        }

        // Helper method to get correct hue for potions
        private static int GetPotionHue(Type potionType)
        {
            if (potionType == typeof(LesserManaPotion) || potionType == typeof(ManaPotion) || potionType == typeof(TotalManaPotion))
                return 904; // Mana Potion hue
            if (potionType == typeof(ShrinkPotion))
                return 902; // Shrink Potion hue
            if (potionType == typeof(InvisibilityPotion))
                return 1686; // Invisibility Potion hue

            return 0; // Default hue
        }

        // Individual potion menus follow the same pattern as tailoring menus

        public class RefreshPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public RefreshPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Refresh Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(RefreshPotion), typeof(TotalRefreshPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                int hue = GetPotionHue(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID, hue));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(RefreshPotion), typeof(TotalRefreshPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(RefreshPotion), typeof(TotalRefreshPotion) });
                return items.Length > 0;
            }
        }

        public class AgilityPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public AgilityPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select an Agility Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(AgilityPotion), typeof(GreaterAgilityPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(AgilityPotion), typeof(GreaterAgilityPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(AgilityPotion), typeof(GreaterAgilityPotion) });
                return items.Length > 0;
            }
        }

        public class NightsightPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public NightsightPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Nightsight Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(NightSightPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(NightSightPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(NightSightPotion) });
                return items.Length > 0;
            }
        }

        public class HealPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public HealPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Heal Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(LesserHealPotion), typeof(HealPotion), typeof(GreaterHealPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(LesserHealPotion), typeof(HealPotion), typeof(GreaterHealPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(LesserHealPotion), typeof(HealPotion), typeof(GreaterHealPotion) });
                return items.Length > 0;
            }
        }

        public class StrengthPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public StrengthPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Strength Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(StrengthPotion), typeof(GreaterStrengthPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(StrengthPotion), typeof(GreaterStrengthPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(StrengthPotion), typeof(GreaterStrengthPotion) });
                return items.Length > 0;
            }
        }

        public class PoisonPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public PoisonPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Poison Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(LesserPoisonPotion), typeof(PoisonPotion), typeof(GreaterPoisonPotion), typeof(DeadlyPoisonPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(LesserPoisonPotion), typeof(PoisonPotion), typeof(GreaterPoisonPotion), typeof(DeadlyPoisonPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(LesserPoisonPotion), typeof(PoisonPotion), typeof(GreaterPoisonPotion), typeof(DeadlyPoisonPotion) });
                return items.Length > 0;
            }
        }

        public class CurePotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public CurePotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Cure Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(LesserCurePotion), typeof(CurePotion), typeof(GreaterCurePotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(LesserCurePotion), typeof(CurePotion), typeof(GreaterCurePotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(LesserCurePotion), typeof(CurePotion), typeof(GreaterCurePotion) });
                return items.Length > 0;
            }
        }

        public class ExplosionPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public ExplosionPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select an Explosion Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(LesserExplosionPotion), typeof(ExplosionPotion), typeof(GreaterExplosionPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(LesserExplosionPotion), typeof(ExplosionPotion), typeof(GreaterExplosionPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(LesserExplosionPotion), typeof(ExplosionPotion), typeof(GreaterExplosionPotion) });
                return items.Length > 0;
            }
        }

        public class MiscPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public MiscPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Misc Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(LesserManaPotion), typeof(ManaPotion), typeof(TotalManaPotion), typeof(ShrinkPotion), typeof(InvisibilityPotion), typeof(SmokeBomb) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(LesserManaPotion), typeof(ManaPotion), typeof(TotalManaPotion), typeof(ShrinkPotion), typeof(InvisibilityPotion), typeof(SmokeBomb) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(LesserManaPotion), typeof(ManaPotion), typeof(TotalManaPotion), typeof(ShrinkPotion), typeof(InvisibilityPotion), typeof(SmokeBomb) });
                return items.Length > 0;
            }
        }

        public class ConflagrationPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public ConflagrationPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Conflagration Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(ConflagrationPotion), typeof(GreaterConflagrationPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(ConflagrationPotion), typeof(GreaterConflagrationPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(ConflagrationPotion), typeof(GreaterConflagrationPotion) });
                return items.Length > 0;
            }
        }

        public class ConfusionBlastPotionMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public ConfusionBlastPotionMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a Confusion Blast Potion to craft:", GetCraftItems(from, craftSystem, new Type[] { typeof(ConfusionBlastPotion), typeof(GreaterConfusionBlastPotion) }))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem, Type[] potionTypes)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                foreach (Type potionType in potionTypes)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        bool hasRequiredSkill = false;
                        foreach (CraftSkill skill in craftItem.Skills)
                        {
                            if (from.Skills[skill.SkillToMake].Value >= skill.MinSkill)
                            {
                                hasRequiredSkill = true;
                                break;
                            }
                        }

                        if (hasRequiredSkill)
                        {
                            bool hasMaterials = true;
                            foreach (CraftRes craftRes in craftItem.Resources)
                            {
                                if (from.Backpack.GetAmount(craftRes.ItemType, true) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                string displayName = GetPotionDisplayName(potionType);
                                int itemID = GetPotionItemID(potionType);
                                items.Add(new ItemListEntryWithType(displayName, potionType, itemID));
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem, new Type[] { typeof(ConfusionBlastPotion), typeof(GreaterConfusionBlastPotion) });
                if (index >= 0 && index < items.Length)
                {
                    var potionType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(potionType);

                    if (craftItem != null)
                    {
                        craftItem.Craft(m_From, m_CraftSystem, null, m_Tool, false);
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem, new Type[] { typeof(ConfusionBlastPotion), typeof(GreaterConfusionBlastPotion) });
                return items.Length > 0;
            }
        }
    }
}
