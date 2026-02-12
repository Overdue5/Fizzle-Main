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
    public class NewCookingMenu : ItemListMenu
    {
        private readonly Mobile m_From;
        private readonly CraftSystem m_CraftSystem;
        private readonly BaseTool m_Tool;
        private readonly int m_Message;
        private readonly bool m_isPreAoS;


        public NewCookingMenu(Mobile from, CraftSystem craftSystem, BaseTool tool, int message,  bool isPreAoS)
            : base("Select a category to craft:", GetCraftCategories(from, craftSystem))
        {
            m_From = from;
            m_CraftSystem = craftSystem;
            m_Tool = tool;
            m_Message = message;
            m_isPreAoS = isPreAoS;



            if (m_Message != 0)
            {
                from.SendLocalizedMessage(m_Message);
            }


            // Keep the current craft system as-is



        }

        private static bool HasRequiredMaterials(Mobile from, CraftSystem craftSystem)
        {
            Console.WriteLine("ENTRA IN HASMATERIAL");
            foreach (CraftItem craftItem in craftSystem.CraftItems)
            {
                bool hasMaterials = true;
                foreach (CraftRes craftRes in craftItem.Resources)
                {
                    if (from.Backpack.GetAmount(craftRes.ItemType) < craftRes.Amount)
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




        public static void OpenMenuWithMaterialCheck(Mobile from, CraftSystem craftSystem, BaseTool tool, int message, bool isPreAoS)
        {
            // Verifica dei materiali
            if (!HasRequiredMaterials(from, craftSystem))
            {

                from.SendMessage("You do not have the necessary materials to craft any items.");
                return;
            }

            // Se i materiali sono sufficienti, apri il menu
            from.SendMenu(new NewCookingMenu(from, craftSystem, tool, message, isPreAoS));
        }

        /// <summary>
        /// // Controlla dal tool i materiali
        /// </summary>


            public static void CreateMenu(Mobile from, CraftSystem craftSystem, BaseTool tool, int message, bool isPreAoS)
            {
                var categories = GetCraftCategories(from, craftSystem);

                // Always open the menu, even if no categories are available
                from.SendMenu(new NewCookingMenu(from, craftSystem, tool, message, isPreAoS));
            }




        private static ItemListEntry[] GetCraftCategories(Mobile from, CraftSystem craftSystem)
        {
            List<ItemListEntry> categories = new List<ItemListEntry>();

            // Only show the bread/baking category
            categories.Add(new ItemListEntry("Bread", 4155));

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
                    case "Bread":
                        m_From.SendMenu(new BakingMenu(m_From, m_CraftSystem, m_Tool));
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


/// <summary>
/// // Local Map Menu
/// </summary>

public class IngredientsMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public IngredientsMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select an ingredient to craft:", GetCraftItems(from, craftSystem))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                ItemListEntryWithType[] allIngredients = new ItemListEntryWithType[]
                {
                    new ItemListEntryWithType("Dough", typeof(Dough), 4157),
                    new ItemListEntryWithType("SweetDough", typeof(SweetDough), 4157),
                    new ItemListEntryWithType("CakeMix", typeof(CakeMix), 4159),
                    new ItemListEntryWithType("CookieMix", typeof(CookieMix), 4159)

                };


                foreach (ItemListEntryWithType entry in allIngredients)
                {
                    //Console.WriteLine("DEBUG: Checking ingredient: {0}");

                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(entry.ItemType);

                    if (craftItem != null)
                    {
                         //Console.WriteLine("DEBUG: Found CraftItem for {0}.", entry.Name);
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

                                if (from.Backpack.GetAmount(craftRes.ItemType) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    //Console.WriteLine("DEBUG: Not enough materials for: {0}", craftRes.ItemType.Name);
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                //Console.WriteLine("DEBUG: Ingredient {0} is craftable.");
                                items.Add(entry);
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem);
                if (index >= 0 && index < items.Length)
                {
                    var itemType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(itemType);

                    if (craftItem != null)
                    {
                        int num = m_CraftSystem.CanCraft(m_From, m_Tool, itemType);
                        if (num > 0)
                        {
                            m_From.SendLocalizedMessage(num);
                            m_From.SendMenu(new IngredientsMenu(m_From, m_CraftSystem, m_Tool));
                        }
                        else
                        {
                            craftItem.Craft(m_From, m_CraftSystem, null, m_Tool);
                        }
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                        m_From.SendMenu(new IngredientsMenu(m_From, m_CraftSystem, m_Tool));
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                    m_From.SendMenu(new IngredientsMenu(m_From, m_CraftSystem, m_Tool));
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem);
                return items.Length > 0;
            }
        }



/// <summary>
/// // Preparations Menu
/// </summary>

public class PreparationsMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public PreparationsMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a preparation to craft:", GetCraftItems(from, craftSystem))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                ItemListEntryWithType[] allPreparations = new ItemListEntryWithType[]
                {
                    new ItemListEntryWithType("UnbakedQuiche", typeof(UnbakedQuiche), 4162),
                    new ItemListEntryWithType("UnbakedMeatPie", typeof(UnbakedMeatPie), 4162),
                    new ItemListEntryWithType("UncookedSausagePizza", typeof(UncookedSausagePizza), 4227),
                    new ItemListEntryWithType("UncookedCheesePizza", typeof(UncookedCheesePizza), 4227),
                    new ItemListEntryWithType("UnbakedFruitPie", typeof(UnbakedFruitPie), 4162),
                    new ItemListEntryWithType("UnbakedPeachCobbler", typeof(UnbakedPeachCobbler), 4162),
                    new ItemListEntryWithType("UnbakedApplePie", typeof(UnbakedApplePie), 4162),
                    new ItemListEntryWithType("UnbakedPumpkinPie", typeof(UnbakedPumpkinPie), 4162)

                };

                foreach (ItemListEntryWithType entry in allPreparations)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(entry.ItemType);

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
                                if (from.Backpack.GetAmount(craftRes.ItemType) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                items.Add(entry);
                            }
                        }
                    }
                }

                return items.ToArray();
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem);
                if (index >= 0 && index < items.Length)
                {
                    var itemType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(itemType);

                    if (craftItem != null)
                    {
                        int num = m_CraftSystem.CanCraft(m_From, m_Tool, itemType);
                        if (num > 0)
                        {
                            m_From.SendLocalizedMessage(num);
                            m_From.SendMenu(new PreparationsMenu(m_From, m_CraftSystem, m_Tool));
                        }
                        else
                        {
                            craftItem.Craft(m_From, m_CraftSystem, null, m_Tool);
                        }
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                        m_From.SendMenu(new PreparationsMenu(m_From, m_CraftSystem, m_Tool));
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                    m_From.SendMenu(new PreparationsMenu(m_From, m_CraftSystem, m_Tool));
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem);
                return items.Length > 0;
            }
        }



///
/// <summary>
/// // Baking MENU
/// </summary>
 public class BakingMenu : ItemListMenu
        {
            private readonly Mobile m_From;
            private readonly CraftSystem m_CraftSystem;
            private readonly BaseTool m_Tool;

            public BakingMenu(Mobile from, CraftSystem craftSystem, BaseTool tool)
                : base("Select a bread to craft:", GetCraftItems(from, craftSystem))
            {
                m_From = from;
                m_CraftSystem = craftSystem;
                m_Tool = tool;
            }

            private static ItemListEntry[] GetCraftItems(Mobile from, CraftSystem craftSystem)
            {
                List<ItemListEntry> items = new List<ItemListEntry>();

                ItemListEntryWithType[] allBaking = new ItemListEntryWithType[]
                {
                    new ItemListEntryWithType("BreadLoaf", typeof(BreadLoaf), 4155),
                    new ItemListEntryWithType("Cookies", typeof(Cookies), 5643),
                    new ItemListEntryWithType("Cake", typeof(Cake), 2537),
                    new ItemListEntryWithType("Muffins", typeof(Muffins), 2539),
                    new ItemListEntryWithType("Quiche", typeof(Quiche), 4161),
                    new ItemListEntryWithType("MeatPie", typeof(MeatPie), 4161),
                    new ItemListEntryWithType("SausagePizza", typeof(SausagePizza), 4160),
                    new ItemListEntryWithType("CheesePizza", typeof(CheesePizza), 4160),
                    new ItemListEntryWithType("FruitPie", typeof(FruitPie), 4161),
                    new ItemListEntryWithType("PeachCobbler", typeof(PeachCobbler), 4161),
                    new ItemListEntryWithType("ApplePie", typeof(ApplePie), 4161),
                    new ItemListEntryWithType("PumpkinPie", typeof(PumpkinPie), 4161)
                };

                foreach (ItemListEntryWithType entry in allBaking)
                {
                    CraftItem craftItem = craftSystem.CraftItems.SearchFor(entry.ItemType);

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
                                if (from.Backpack.GetAmount(craftRes.ItemType) < craftRes.Amount)
                                {
                                    hasMaterials = false;
                                    break;
                                }
                            }

                            if (hasMaterials)
                            {
                                items.Add(entry);
                            }
                        }
                    }
                }

                return items.ToArray();
            }



            private static bool IsNearOven(Mobile from)
            {
                // Oven item IDs from CraftItem.cs
                int[] ovenIDs = new[] { 0x461, 0x46F, 0x92B, 0x93F, 0x2DDB, 0x2DDC };

                foreach (Item item in from.GetItemsInRange(3))
                {
                    if ((item.Z + 16) > from.Z && (from.Z + 16) > item.Z)
                    {
                        for (int i = 0; i < ovenIDs.Length; i += 2)
                        {
                            if (item.ItemID >= ovenIDs[i] && item.ItemID <= ovenIDs[i + 1])
                                return true;
                        }
                    }
                }

                // Also check static tiles (for addon ovens)
                Map map = from.Map;
                if (map != null)
                {
                    for (int x = -2; x <= 2; ++x)
                    {
                        for (int y = -2; y <= 2; ++y)
                        {
                            int vx = from.X + x;
                            int vy = from.Y + y;

                            StaticTile[] tiles = map.Tiles.GetStaticTiles(vx, vy, true);

                            for (int i = 0; i < tiles.Length; ++i)
                            {
                                int z = tiles[i].Z;
                                int id = tiles[i].ID;

                                if ((z + 16) > from.Z && (from.Z + 16) > z)
                                {
                                    for (int j = 0; j < ovenIDs.Length; j += 2)
                                    {
                                        if (id >= ovenIDs[j] && id <= ovenIDs[j + 1])
                                            return true;
                                    }
                                }
                            }
                        }
                    }
                }

                return false;
            }

            public override void OnResponse(NetState state, int index)
            {
                var items = GetCraftItems(m_From, m_CraftSystem);
                if (index >= 0 && index < items.Length)
                {
                    var itemType = ((ItemListEntryWithType)items[index]).ItemType;
                    CraftItem craftItem = m_CraftSystem.CraftItems.SearchFor(itemType);

                    if (craftItem != null)
                    {
                        int num = m_CraftSystem.CanCraft(m_From, m_Tool, itemType);
                        if (num > 0)
                        {
                            m_From.SendLocalizedMessage(num);
                            m_From.SendMenu(new BakingMenu(m_From, m_CraftSystem, m_Tool));
                        }
                        else
                        {
                            // Check if item requires oven and player is not near one
                            if (craftItem.NeedOven && !IsNearOven(m_From))
                            {
                                m_From.SendMessage("You have to be near an oven to bake that.");
                                m_From.SendMenu(new BakingMenu(m_From, m_CraftSystem, m_Tool));
                            }
                            else
                            {
                                craftItem.Craft(m_From, m_CraftSystem, null, m_Tool);
                            }
                        }
                    }
                    else
                    {
                        m_From.SendMessage("The selected item cannot be crafted.");
                        m_From.SendMenu(new BakingMenu(m_From, m_CraftSystem, m_Tool));
                    }
                }
                else
                {
                    m_From.SendMessage("Invalid selection.");
                    m_From.SendMenu(new BakingMenu(m_From, m_CraftSystem, m_Tool));
                }
            }

            public static bool HasCraftableItems(Mobile from, CraftSystem craftSystem)
            {
                var items = GetCraftItems(from, craftSystem);
                return items.Length > 0;
            }
        }







    }
}
