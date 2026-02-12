using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
    public class SupplyStone : Item
    {
        [Constructable]
        public SupplyStone() : base(0xED4) // Stone appearance
        {
            Name = "Supply Stone";
            Hue = 1153; // Bright blue hue
            Weight = 1.0;
            LootType = LootType.Blessed;
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(this, 2))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            if (from is PlayerMobile pm)
            {
                // Remove existing equipment first
                RemoveExistingEquipment(pm);

                // Give full invulnerable armor set
                GiveInvulnerableArmor(pm);

                // Give weapons
                GiveWeapons(pm);

                // Give regeneration bag
                GiveRegenerationBag(pm);

                // Give bandages
                GiveBandages(pm);

                // Effects and message
                pm.FixedParticles(0x376A, 9, 32, 5005, EffectLayer.Waist);
                pm.PlaySound(0x1E4);
                pm.SendMessage(33, "You have been fully equipped with invulnerable gear!");
            }
        }

        private void RemoveExistingEquipment(PlayerMobile pm)
        {
            // Remove existing armor and weapons
            Item[] items = new Item[pm.Items.Count];
            pm.Items.CopyTo(items, 0);

            foreach (Item item in items)
            {
                if (item is BaseArmor || item is BaseWeapon || item is BaseShield)
                {
                    item.Delete();
                }
            }
        }

        private void GiveInvulnerableArmor(PlayerMobile pm)
        {
            // Create invulnerable armor set (100% physical resistance)
            InvulnerablePlateHelm helm = new InvulnerablePlateHelm();
            InvulnerablePlateArms arms = new InvulnerablePlateArms();
            InvulnerablePlateChest chest = new InvulnerablePlateChest();
            InvulnerablePlateGloves gloves = new InvulnerablePlateGloves();
            InvulnerablePlateGorget gorget = new InvulnerablePlateGorget();
            InvulnerablePlateLegs legs = new InvulnerablePlateLegs();

            pm.AddToBackpack(helm);
            pm.AddToBackpack(arms);
            pm.AddToBackpack(chest);
            pm.AddToBackpack(gloves);
            pm.AddToBackpack(gorget);
            pm.AddToBackpack(legs);

            pm.SendMessage(66, "Invulnerable armor set added to your backpack!");
        }

        private void GiveWeapons(PlayerMobile pm)
        {
            // Give various powerful weapons
            InvulnerableBroadsword sword = new InvulnerableBroadsword();
            InvulnerableBow bow = new InvulnerableBow();
            InvulnerableMace mace = new InvulnerableMace();
            InvulnerableSpear spear = new InvulnerableSpear();

            pm.AddToBackpack(sword);
            pm.AddToBackpack(bow);
            pm.AddToBackpack(mace);
            pm.AddToBackpack(spear);

            // Give arrows for the bow
            Arrow arrows = new Arrow(500);
            pm.AddToBackpack(arrows);

            pm.SendMessage(66, "Invulnerable weapons added to your backpack!");
        }

        private void GiveRegenerationBag(PlayerMobile pm)
        {
            Bag regBag = new Bag();
            regBag.Name = "Regeneration Bag";
            regBag.Hue = 1153;

            // Fill with regeneration items
            regBag.AddItem(new GreaterHealPotion(50));
            regBag.AddItem(new GreaterCurePotion(50));
            regBag.AddItem(new GreaterStrengthPotion(50));
            regBag.AddItem(new TotalRefreshPotion(50));
            regBag.AddItem(new Garlic(50));
            regBag.AddItem(new Ginseng(50));
            regBag.AddItem(new MandrakeRoot(50));

            pm.AddToBackpack(regBag);
            pm.SendMessage(66, "Regeneration bag added to your backpack!");
        }

        private void GiveBandages(PlayerMobile pm)
        {
            Bandage bandages = new Bandage(500);
            pm.AddToBackpack(bandages);
            pm.SendMessage(66, "500 bandages added to your backpack!");
        }

        public SupplyStone(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // Custom invulnerable armor pieces
    public class InvulnerablePlateHelm : PlateHelm
    {
        [Constructable]
        public InvulnerablePlateHelm()
        {
            Name = "Invulnerable Helm";
            Hue = 1153;
            LootType = LootType.Blessed;

            // Set to maximum resistances
            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateHelm(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerablePlateArms : PlateArms
    {
        [Constructable]
        public InvulnerablePlateArms()
        {
            Name = "Invulnerable Arms";
            Hue = 1153;
            LootType = LootType.Blessed;

            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateArms(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerablePlateChest : PlateChest
    {
        [Constructable]
        public InvulnerablePlateChest()
        {
            Name = "Invulnerable Chest";
            Hue = 1153;
            LootType = LootType.Blessed;

            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateChest(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerablePlateGloves : PlateGloves
    {
        [Constructable]
        public InvulnerablePlateGloves()
        {
            Name = "Invulnerable Gloves";
            Hue = 1153;
            LootType = LootType.Blessed;

            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateGloves(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerablePlateGorget : PlateGorget
    {
        [Constructable]
        public InvulnerablePlateGorget()
        {
            Name = "Invulnerable Gorget";
            Hue = 1153;
            LootType = LootType.Blessed;

            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateGorget(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
            {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerablePlateLegs : PlateLegs
    {
        [Constructable]
        public InvulnerablePlateLegs()
        {
            Name = "Invulnerable Legs";
            Hue = 1153;
            LootType = LootType.Blessed;

            PhysicalBonus = 100;
            FireBonus = 100;
            ColdBonus = 100;
            PoisonBonus = 100;
            EnergyBonus = 100;
        }

        public InvulnerablePlateLegs(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // Custom invulnerable weapons
    public class InvulnerableBroadsword : Broadsword
    {
        [Constructable]
        public InvulnerableBroadsword()
        {
            Name = "Invulnerable Broadsword";
            Hue = 1153;
            LootType = LootType.Blessed;

            WeaponAttributes.HitLeechHits = 100;
            WeaponAttributes.HitLeechMana = 100;
            WeaponAttributes.HitLeechStam = 100;
            Attributes.WeaponSpeed = 50;
            Attributes.WeaponDamage = 100;
        }

        public InvulnerableBroadsword(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerableBow : Bow
    {
        [Constructable]
        public InvulnerableBow()
        {
            Name = "Invulnerable Bow";
            Hue = 1153;
            LootType = LootType.Blessed;

            WeaponAttributes.HitLeechHits = 100;
            WeaponAttributes.HitLeechMana = 100;
            WeaponAttributes.HitLeechStam = 100;
            Attributes.WeaponSpeed = 50;
            Attributes.WeaponDamage = 100;
        }

        public InvulnerableBow(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerableMace : Mace
    {
        [Constructable]
        public InvulnerableMace()
        {
            Name = "Invulnerable Mace";
            Hue = 1153;
            LootType = LootType.Blessed;

            WeaponAttributes.HitLeechHits = 100;
            WeaponAttributes.HitLeechMana = 100;
            WeaponAttributes.HitLeechStam = 100;
            Attributes.WeaponSpeed = 50;
            Attributes.WeaponDamage = 100;
        }

        public InvulnerableMace(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    public class InvulnerableSpear : Spear
    {
        [Constructable]
        public InvulnerableSpear()
        {
            Name = "Invulnerable Spear";
            Hue = 1153;
            LootType = LootType.Blessed;

            WeaponAttributes.HitLeechHits = 100;
            WeaponAttributes.HitLeechMana = 100;
            WeaponAttributes.HitLeechStam = 100;
            Attributes.WeaponSpeed = 50;
            Attributes.WeaponDamage = 100;
        }

        public InvulnerableSpear(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
