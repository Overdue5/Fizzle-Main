using System;
using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Network;

namespace Server.Items
{
    public class ServerGiftBag : Bag
    {
        [Constructable]
        public ServerGiftBag()
        {
            Name = "a gift bag from the server";
            Hue = 1150; // Bright blue/purple hue

            FillWithRandomRewards();
        }

        private void FillWithRandomRewards()
        {
            Random rand = new Random();
            int rewardType = rand.Next(5); // 0-4 for 5 different reward types

            switch (rewardType)
            {
                case 0: // Random regs
                    FillWithRandomReagents();
                    break;
                case 1: // Random rare platemail armor
                    AddRandomRarePlatemail();
                    break;
                case 2: // Random rare leather armor
                    AddRandomRareLeather();
                    break;
                case 3: // Mana potions
                    FillWithManaPotions();
                    break;
                case 4: // Heal potions
                    FillWithHealPotions();
                    break;
            }
        }

        private void FillWithRandomReagents()
        {
            Random rand = new Random();
            Type[] reagentTypes = new Type[]
            {
                typeof(BlackPearl), typeof(Bloodmoss), typeof(Garlic),
                typeof(Ginseng), typeof(MandrakeRoot), typeof(Nightshade),
                typeof(SulfurousAsh), typeof(SpidersSilk), typeof(BatWing),
                typeof(GraveDust), typeof(DaemonBlood), typeof(NoxCrystal),
                typeof(PigIron)
            };

            int reagentCount = rand.Next(5, 16); // 5-15 different reagents
            for (int i = 0; i < reagentCount; i++)
            {
                Type reagentType = reagentTypes[rand.Next(reagentTypes.Length)];
                int amount = rand.Next(10, 51); // 10-50 of each
                Item reagent = (Item)Activator.CreateInstance(reagentType, amount);
                DropItem(reagent);
            }
        }

        private void AddRandomRarePlatemail()
        {
            Random rand = new Random();
            Type[] platemailTypes = new Type[]
            {
                typeof(PlateChest), typeof(PlateArms), typeof(PlateLegs),
                typeof(PlateGloves), typeof(PlateGorget), typeof(WoodlandChest),
                typeof(WoodlandArms), typeof(WoodlandLegs), typeof(WoodlandGloves),
                typeof(WoodlandGorget)
            };

            Type armorType = platemailTypes[rand.Next(platemailTypes.Length)];
            BaseArmor armor = (BaseArmor)Activator.CreateInstance(armorType);

            // Make it "rare" by giving it good properties
            armor.Quality = ArmorQuality.Exceptional;
            armor.Durability = ArmorDurabilityLevel.Indestructible;
            armor.ProtectionLevel = ArmorProtectionLevel.Invulnerability;
            armor.Hue = rand.Next(1200, 1300); // Rare hues

            DropItem(armor);
        }

        private void AddRandomRareLeather()
        {
            Random rand = new Random();
            Type[] leatherTypes = new Type[]
            {
                typeof(LeatherChest), typeof(LeatherArms), typeof(LeatherLegs),
                typeof(LeatherGloves), typeof(LeatherGorget), typeof(LeafChest),
                typeof(LeafArms), typeof(LeafLegs), typeof(LeafGloves),
                typeof(LeafGorget)
            };

            Type armorType = leatherTypes[rand.Next(leatherTypes.Length)];
            BaseArmor armor = (BaseArmor)Activator.CreateInstance(armorType);

            // Make it "rare" by giving it good properties
            armor.Quality = ArmorQuality.Exceptional;
            armor.Durability = ArmorDurabilityLevel.Indestructible;
            armor.ProtectionLevel = ArmorProtectionLevel.Invulnerability;
            armor.Hue = rand.Next(1100, 1200); // Rare hues

            DropItem(armor);
        }

        private void FillWithManaPotions()
        {
            Random rand = new Random();
            Type[] manaPotionTypes = new Type[]
            {
                typeof(ManaPotion), typeof(TotalManaPotion)
            };

            int potionCount = rand.Next(10, 31); // 10-30 potions
            for (int i = 0; i < potionCount; i++)
            {
                Type potionType = manaPotionTypes[rand.Next(manaPotionTypes.Length)];
                Item potion = (Item)Activator.CreateInstance(potionType);
                DropItem(potion);
            }
        }

        private void FillWithHealPotions()
        {
            Random rand = new Random();
            Type[] healPotionTypes = new Type[]
            {
                typeof(LesserHealPotion), typeof(HealPotion), typeof(GreaterHealPotion)
            };

            int potionCount = rand.Next(10, 31); // 10-30 potions
            for (int i = 0; i < potionCount; i++)
            {
                Type potionType = healPotionTypes[rand.Next(healPotionTypes.Length)];
                Item potion = (Item)Activator.CreateInstance(potionType);
                DropItem(potion);
            }
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from.InRange(GetWorldLocation(), 2))
            {
                from.SendMessage("You open the gift bag from the server and find treasures inside!");
                base.OnDoubleClick(from);
            }
            else
            {
                from.SendLocalizedMessage(500446); // That is too far away.
            }
        }

        public ServerGiftBag(Serial serial) : base(serial)
        {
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

    public class GiftedBag : Bag
    {
        private DateTime m_DecayTime;
        private Mobile m_Donator;

        [Constructable]
        public GiftedBag(Mobile donator)
        {
            m_Donator = donator;
            m_DecayTime = DateTime.UtcNow.AddHours(70);

            Name = $"a gifted bag by {donator.Name}";
            Movable = false;
            Stackable = false;

            UpdateName();
        }

        private void UpdateName()
        {
            TimeSpan remaining = m_DecayTime - DateTime.UtcNow;
            if (remaining.TotalSeconds > 0)
            {
                int hours = (int)remaining.TotalHours;
                int minutes = remaining.Minutes;
                Name = $"a gifted bag by {m_Donator.Name} [{hours}h {minutes}m]";
            }
            else
            {
                Name = $"a gifted bag by {m_Donator.Name} [EXPIRED]";
            }
        }

        public override void OnDoubleClick(Mobile from)
        {
            UpdateName();
            base.OnDoubleClick(from);
        }

        public override bool OnDragDrop(Mobile from, Item dropped)
        {
            UpdateName();
            return base.OnDragDrop(from, dropped);
        }

        public override bool OnDragDropInto(Mobile from, Item item, Point3D p)
        {
            UpdateName();
            return base.OnDragDropInto(from, item, p);
        }

        public override void OnItemRemoved(Item item)
        {
            base.OnItemRemoved(item);
            UpdateName();

            // If bag is empty, delete it
            if (Items.Count == 0)
            {
                Delete();
            }
        }

        public override void OnItemAdded(Item item)
        {
            base.OnItemAdded(item);
            UpdateName();
        }

        public GiftedBag(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
            writer.Write(m_DecayTime);
            writer.Write(m_Donator);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_DecayTime = reader.ReadDateTime();
            m_Donator = reader.ReadMobile();

            // Check if expired
            if (DateTime.UtcNow >= m_DecayTime)
            {
                Delete();
            }
            else
            {
                // Set up timer to delete when expired
                Timer.DelayCall(m_DecayTime - DateTime.UtcNow, Delete);
            }
        }
    }

    [Furniture]
    [Flipable(0x2811, 0x2812)]
    public class CommunityChest : LockableContainer
    {
        [Constructable]
        public CommunityChest() : base(0x2811)
        {
            Name = "Community Chest";
            GumpID = 74; // Normal chest gump
            Weight = 2.0;

            // Add random reagents (20-50 each)
            FillWithRandomReagents();

            // Add empty bottles (20-120 each)
            FillWithEmptyBottles();
        }

        private void FillWithRandomReagents()
        {
            Random rand = new Random();

            // List of reagent types
            Type[] reagentTypes = new Type[]
            {
                typeof(BlackPearl),
                typeof(Bloodmoss),
                typeof(Garlic),
                typeof(Ginseng),
                typeof(MandrakeRoot),
                typeof(Nightshade),
                typeof(SulfurousAsh),
                typeof(SpidersSilk),
                typeof(BatWing),
                typeof(GraveDust),
                typeof(DaemonBlood),
                typeof(NoxCrystal),
                typeof(PigIron)
            };

            foreach (Type reagentType in reagentTypes)
            {
                int amount = rand.Next(20, 51); // 20-50
                Item reagent = (Item)Activator.CreateInstance(reagentType, amount);
                DropItem(reagent);
            }
        }

        private void FillWithEmptyBottles()
        {
            Random rand = new Random();
            int amount = rand.Next(20, 121); // 20-120
            Bottle bottles = new Bottle(amount);
            DropItem(bottles);
        }

        public override bool OnDragDrop(Mobile from, Item dropped)
        {
            // Create a gifted bag for this donation
            GiftedBag bag = new GiftedBag(from);
            bag.DropItem(dropped);

            // Add the bag to the chest
            DropItem(bag);

            from.SendMessage("Your generous donation has been placed in a special bag!");
            from.SendSound(GetDroppedSound(dropped), GetWorldLocation());

            return true;
        }

        public override bool OnDragDropInto(Mobile from, Item item, Point3D p)
        {
            // Create a gifted bag for this donation
            GiftedBag bag = new GiftedBag(from);
            bag.DropItem(item);

            // Add the bag to the chest
            DropItem(bag);

            from.SendMessage("Your generous donation has been placed in a special bag!");
            from.SendSound(GetDroppedSound(item), GetWorldLocation());

            return true;
        }

        public CommunityChest(Serial serial) : base(serial)
        {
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
}
