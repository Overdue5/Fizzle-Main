using System;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class DungeonChest : TreasureChest
    {
        private DungeonLevel m_DungeonLevel;
        private Timer m_DecayTimer;

        [CommandProperty(AccessLevel.GameMaster)]
        public new DungeonLevel Level
        {
            get => m_DungeonLevel;
            set
            {
                m_DungeonLevel = value;
                SetLockLevel();
                GenerateTreasure();
            }
        }

        public override string DefaultName
        {
            get
            {
                if (Locked)
                    return $"a locked dungeon chest level {(int)m_DungeonLevel + 1}";

                return $"a dungeon chest level {(int)m_DungeonLevel + 1}";
            }
        }

        public DungeonChest(int itemID, DungeonLevel level) : base(itemID, (TreasureLevel)level)
        {
            m_DungeonLevel = level;
            Locked = true;
            Movable = false;
            SetLockLevel();
            SetRandomTrap();
            GenerateTreasure();
            StartDecayTimer();
        }

        public DungeonChest(Serial serial) : base(serial)
        {
        }

        protected void SetRandomTrap()
        {
            // Random chance for trap
            if (Utility.Random(100) < 50) // 50% chance for trap
            {
                TrapType = (TrapType)Utility.Random(1, 4); // Skip None
                TrapLevel = (int)m_DungeonLevel + 1; // 1-5
                TrapPower = TrapLevel * 10; // 10-50
            }
        }

        protected override void SetLockLevel()
        {
            switch (m_DungeonLevel)
            {
                case DungeonLevel.Level1:
                    RequiredSkill = LockLevel = 30;
                    break;
                case DungeonLevel.Level2:
                    RequiredSkill = LockLevel = 50;
                    break;
                case DungeonLevel.Level3:
                    RequiredSkill = LockLevel = 70;
                    break;
                case DungeonLevel.Level4:
                    RequiredSkill = LockLevel = 90;
                    break;
                case DungeonLevel.Level5:
                    RequiredSkill = LockLevel = 100;
                    break;
            }
        }

        protected override void GenerateTreasure()
        {
            int MinGold = 1;
            int MaxGold = 2;
            int gems = 1;
            int items = 1;

            switch (m_DungeonLevel)
            {
                case DungeonLevel.Level1:
                    MinGold = 500;
                    MaxGold = 1000;
                    gems = 3;
                    items = 1;
                    break;
                case DungeonLevel.Level2:
                    MinGold = 1000;
                    MaxGold = 2000;
                    gems = 5;
                    items = 2;
                    break;
                case DungeonLevel.Level3:
                    MinGold = 2000;
                    MaxGold = 4000;
                    gems = 7;
                    items = 3;
                    break;
                case DungeonLevel.Level4:
                    MinGold = 4000;
                    MaxGold = 8000;
                    gems = 9;
                    items = 4;
                    break;
                case DungeonLevel.Level5:
                    MinGold = 8000;
                    MaxGold = 15000;
                    gems = 12;
                    items = 5;
                    break;
            }

            DropItem(new Gold(MinGold, MaxGold));

            for (int i = 0; i < gems; i++)
            {
                DropItem(Loot.RandomGem());
            }

            // Add random reagents
            int reagentCount = (int)m_DungeonLevel; // 1-5
            for (int i = 0; i < reagentCount; i++)
            {
                Item reagent = Loot.RandomReagent();
                if (reagent != null)
                    DropItem(reagent);
            }

            for (int i = 0; i < items; i++)
            {
                Item item = Loot.RandomArmorOrShieldOrWeaponOrJewelry();
                if (item != null)
                {
                    // Set pre-AOS enhancement levels based on chest level
                    int enhancementLevel = (int)m_DungeonLevel + 2; // Level 1: 2, Level 5: 6

                    if (item is BaseWeapon weapon)
                    {
                        weapon.DamageLevel = (WeaponDamageLevel)enhancementLevel;
                        weapon.AccuracyLevel = (WeaponAccuracyLevel)enhancementLevel;
                        weapon.DurabilityLevel = (WeaponDurabilityLevel)enhancementLevel;
                    }
                    else if (item is BaseArmor armor)
                    {
                        armor.ProtectionLevel = (ArmorProtectionLevel)enhancementLevel;
                        armor.Durability = (ArmorDurabilityLevel)enhancementLevel;
                    }

                    // Add random attributes based on level with increasing chance
                    int modifierChance = ((int)m_DungeonLevel + 1) * 10; // 10%, 20%, 30%, 40%, 50%

                    if (Utility.Random(100) < modifierChance)
                    {
                        int attributeCount, min, max;
                        GetRandomAOSStats(out attributeCount, out min, out max);

                        if (item is BaseWeapon w)
                        {
                            BaseRunicTool.ApplyAttributesTo(w, attributeCount, min, max);
                        }
                        else if (item is BaseArmor a)
                        {
                            BaseRunicTool.ApplyAttributesTo(a, attributeCount, min, max);
                        }
                        else if (item is BaseHat hat)
                        {
                            BaseRunicTool.ApplyAttributesTo(hat, attributeCount, min, max);
                        }
                        else if (item is BaseJewel jewel)
                        {
                            BaseRunicTool.ApplyAttributesTo(jewel, attributeCount, min, max);
                        }
                    }

                    DropItem(item);
                }
            }

            // For level 5, add a random artifact
            if (m_DungeonLevel == DungeonLevel.Level5)
            {
                Item artifact = DemonKnight.CreateRandomArtifact();
                if (artifact != null)
                    DropItem(artifact);
            }

            // Chance for wands
            int wandChance = ((int)m_DungeonLevel + 1) * 10; // 20%, 30%, 40%, 50%, 60%
            if (Utility.Random(100) < wandChance)
            {
                LootPackItem[] wandItems = LootPack.RandomWandItems;
                int rnd = Utility.Random(wandItems.Length);
                Item wand = wandItems[rnd].Construct(false, false);
                if (wand != null)
                    DropItem(wand);
            }
        }

        private static void GetRandomAOSStats(out int attributeCount, out int min, out int max)
        {
            int rnd = Utility.Random(15);

            if (rnd < 1)
            {
                attributeCount = Utility.RandomMinMax(2, 6);
                min = 20; max = 70;
            }
            else if (rnd < 3)
            {
                attributeCount = Utility.RandomMinMax(2, 4);
                min = 20; max = 50;
            }
            else if (rnd < 6)
            {
                attributeCount = Utility.RandomMinMax(2, 3);
                min = 20; max = 40;
            }
            else if (rnd < 10)
            {
                attributeCount = Utility.RandomMinMax(1, 2);
                min = 10; max = 30;
            }
            else
            {
                attributeCount = 1;
                min = 10; max = 20;
            }
        }

        public override void OnLockPickFail(Mobile from)
        {
            // Trigger trap
            DoTrapDamage(from, m_DungeonLevel);
        }

        private void StartDecayTimer()
        {
            if (m_DecayTimer == null)
                m_DecayTimer = new DecayTimer(this);
            else
                m_DecayTimer.Stop();

            m_DecayTimer.Start();
        }

        private void DoTrapDamage(Mobile to, DungeonLevel level)
        {
            int baseDamage = 10 + ((int)level * 10); // 20,30,40,50,60
            int damage = Utility.RandomMinMax(baseDamage, baseDamage + 10);

            switch (Utility.Random(4))
            {
                case 0:
                    Effects.SendLocationEffect(to, to.Map, 0x113A, 20, 10);
                    to.PlaySound(0x231);
                    to.LocalOverheadMessage(MessageType.Regular, 0x44, 1010523); // A toxic vapor envelops thee.
                    to.ApplyPoison(to, Poison.Regular);
                    break;
                case 1:
                    Effects.SendLocationEffect(to, to.Map, 0x3709, 30);
                    to.PlaySound(0x54);
                    to.LocalOverheadMessage(MessageType.Regular, 0xEE, 1010524); // Searing heat scorches thy skin.
                    AOS.Damage(to, to, damage, 0, 100, 0, 0, 0);
                    break;
                case 2:
                    to.PlaySound(0x223);
                    to.LocalOverheadMessage(MessageType.Regular, 0x62, 1010525); // Pain lances through thee from a sharp metal blade.
                    AOS.Damage(to, to, damage, 100, 0, 0, 0, 0);
                    break;
                default:
                    to.BoltEffect(0);
                    to.LocalOverheadMessage(MessageType.Regular, 0xDA, 1010526); // Lightning arcs through thy body.
                    AOS.Damage(to, to, damage, 0, 0, 0, 0, 100);
                    break;
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(1); // version
            writer.Write((int)m_DungeonLevel);
            writer.Write(m_DecayTimer != null && m_DecayTimer.Running);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_DungeonLevel = (DungeonLevel)reader.ReadInt();

            if (version >= 1)
            {
                bool startTimer = reader.ReadBool();
                if (startTimer)
                    StartDecayTimer();
            }
        }

        private class DecayTimer : Timer
        {
            private readonly DungeonChest m_Chest;

            public DecayTimer(DungeonChest chest) : base(TimeSpan.FromMinutes(15.0))
            {
                m_Chest = chest;
                Priority = TimerPriority.OneMinute;
            }

            protected override void OnTick()
            {
                if (m_Chest != null && !m_Chest.Deleted)
                {
                    m_Chest.Delete();
                }
            }
        }

        public enum DungeonLevel
        {
            Level1,
            Level2,
            Level3,
            Level4,
            Level5
        }
    }

    public class DungeonChestLevel1 : DungeonChest
    {
        [Constructable]
        public DungeonChestLevel1() : base(0xE41, DungeonLevel.Level1)
        {
        }

        public DungeonChestLevel1(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class DungeonChestLevel2 : DungeonChest
    {
        [Constructable]
        public DungeonChestLevel2() : base(0xE41, DungeonLevel.Level2)
        {
        }

        public DungeonChestLevel2(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class DungeonChestLevel3 : DungeonChest
    {
        [Constructable]
        public DungeonChestLevel3() : base(0xE41, DungeonLevel.Level3)
        {
        }

        public DungeonChestLevel3(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class DungeonChestLevel4 : DungeonChest
    {
        [Constructable]
        public DungeonChestLevel4() : base(0xE41, DungeonLevel.Level4)
        {
        }

        public DungeonChestLevel4(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class DungeonChestLevel5 : DungeonChest
    {
        [Constructable]
        public DungeonChestLevel5() : base(0xE41, DungeonLevel.Level5)
        {
        }

        public DungeonChestLevel5(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // The random level item
    public class RandomDungeonChest : Item
    {
        [Constructable]
        public RandomDungeonChest() : base(0xE41) // Same graphic as chest
        {
            Name = "a random dungeon chest";
            Movable = false;
        }

        public RandomDungeonChest(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this.GetWorldLocation(), 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            // Add effect and sound
            Effects.SendLocationEffect(from.Location, from.Map, 0x376A, 9, 32);
            from.PlaySound(0x1F5);

            DungeonChest.DungeonLevel level = (DungeonChest.DungeonLevel)Utility.Random(5);
            DungeonChest chest = null;

            switch (level)
            {
                case DungeonChest.DungeonLevel.Level1:
                    chest = new DungeonChestLevel1();
                    break;
                case DungeonChest.DungeonLevel.Level2:
                    chest = new DungeonChestLevel2();
                    break;
                case DungeonChest.DungeonLevel.Level3:
                    chest = new DungeonChestLevel3();
                    break;
                case DungeonChest.DungeonLevel.Level4:
                    chest = new DungeonChestLevel4();
                    break;
                case DungeonChest.DungeonLevel.Level5:
                    chest = new DungeonChestLevel5();
                    break;
            }

            if (chest != null)
            {
                chest.MoveToWorld(from.Location, from.Map);
                this.Delete();
                from.SendMessage($"A dungeon chest level {(int)level + 1} appears!");
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
