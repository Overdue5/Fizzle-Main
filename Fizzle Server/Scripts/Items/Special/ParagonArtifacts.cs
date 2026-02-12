using System;
using Server;

namespace Server.Items
{
    public class ParagonSword : BaseSword
    {
        [Constructable]
        public ParagonSword() : base(0xF5E)
        {
            Weight = 6.0;
            Name = "Sword of the Paragon";
            Hue = 1157; // Rare hue
            WeaponAttributes.HitLeechHits = 20;
            WeaponAttributes.HitLeechMana = 20;
            Attributes.BonusStr = 10;
            Attributes.BonusDex = 5;
            Attributes.WeaponSpeed = 20;
            Attributes.WeaponDamage = 50;
        }

        public ParagonSword(Serial serial) : base(serial)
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

    public class ParagonShield : BaseShield
    {
        [Constructable]
        public ParagonShield() : base(0x1B72)
        {
            Weight = 6.0;
            Name = "Shield of the Paragon";
            Hue = 1175; // Rare hue
            Attributes.DefendChance = 15;
            Attributes.BonusHits = 20;
            Attributes.ReflectPhysical = 10;
            ArmorAttributes.SelfRepair = 3;
        }

        public ParagonShield(Serial serial) : base(serial)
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

    public class ParagonRing : BaseJewel
    {
        [Constructable]
        public ParagonRing() : base(0x4CDB, Layer.Ring)
        {
            Name = "Ring of the Paragon";
            Hue = 1260; // Rare hue
            Attributes.BonusInt = 10;
            Attributes.BonusMana = 20;
            Attributes.LowerManaCost = 10;
            Attributes.SpellDamage = 15;
            Resistances.Poison = 10;
        }

        public ParagonRing(Serial serial) : base(serial)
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

    public class ParagonAmulet : BaseJewel
    {
        [Constructable]
        public ParagonAmulet() : base(0x4CDB, Layer.Neck)
        {
            Name = "Amulet of the Paragon";
            Hue = 1366; // Rare hue
            Attributes.BonusStr = 5;
            Attributes.BonusHits = 15;
            Attributes.WeaponDamage = 10;
            Attributes.DefendChance = 10;
            Resistances.Physical = 5;
            Resistances.Fire = 5;
            Resistances.Cold = 5;
            Resistances.Poison = 5;
            Resistances.Energy = 5;
        }

        public ParagonAmulet(Serial serial) : base(serial)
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

    public class ParagonRobe : BaseOuterTorso
    {
        [Constructable]
        public ParagonRobe() : base(0x1F03)
        {
            Weight = 3.0;
            Name = "Robe of the Paragon";
            Hue = 1380; // Rare hue
            Attributes.BonusInt = 15;
            Attributes.LowerManaCost = 8;
            Attributes.SpellDamage = 10;
            Attributes.RegenMana = 2;
            Resistances.Fire = 10;
            Resistances.Energy = 10;
        }

        public ParagonRobe(Serial serial) : base(serial)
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
}
