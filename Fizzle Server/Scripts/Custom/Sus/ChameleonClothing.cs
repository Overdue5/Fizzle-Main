using System;
using Server;
using Server.Mobiles;

namespace Server.Items
{
    [Flipable(0x1F03, 0x1F04)]
    public class ChameleonRobe : Robe
    {
        private Timer m_CheckTimer;

        [Constructable]
        public ChameleonRobe() : base(0)
        {
            LootType = LootType.Blessed;
        }

        public ChameleonRobe(Serial serial) : base(serial)
        {
        }

        public override string DefaultName => "Chameleon Robe";

        public override void OnAdded(object parent)
        {
            base.OnAdded(parent);

            UpdateHue();

            if (m_CheckTimer == null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        public override void OnRemoved(object parent)
        {
            base.OnRemoved(parent);

            if (m_CheckTimer != null)
            {
                m_CheckTimer.Stop();
                m_CheckTimer = null;
            }

            Hue = 0;
        }

        private void UpdateHue()
        {
            if (Parent is Mobile mobile)
            {
                if (mobile.Mount != null)
                {
                    if (mobile.Mount is Mobile mobMount)
                        Hue = mobMount.Hue;
                    else if (mobile.Mount is Item itemMount)
                        Hue = itemMount.Hue;
                }
                else
                {
                    Hue = 0;
                }
            }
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

            if (Parent != null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        private class CheckTimer : Timer
        {
            private readonly ChameleonRobe m_Robe;

            public CheckTimer(ChameleonRobe robe) : base(TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(1.0))
            {
                m_Robe = robe;
            }

            protected override void OnTick()
            {
                if (m_Robe.Parent == null || m_Robe.Deleted)
                {
                    Stop();
                    return;
                }

                m_Robe.UpdateHue();
            }
        }
    }

    [Flipable(0x1f01, 0x1f02)]
    public class ChameleonDress : PlainDress
    {
        private Timer m_CheckTimer;

        [Constructable]
        public ChameleonDress() : base(0)
        {
            LootType = LootType.Blessed;
        }

        public ChameleonDress(Serial serial) : base(serial)
        {
        }

        public override string DefaultName => "Chameleon Dress";

        public override void OnAdded(object parent)
        {
            base.OnAdded(parent);

            UpdateHue();

            if (m_CheckTimer == null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        public override void OnRemoved(object parent)
        {
            base.OnRemoved(parent);

            if (m_CheckTimer != null)
            {
                m_CheckTimer.Stop();
                m_CheckTimer = null;
            }

            Hue = 0;
        }

        private void UpdateHue()
        {
            if (Parent is Mobile mobile)
            {
                if (mobile.Mount != null)
                {
                    if (mobile.Mount is Mobile mobMount)
                        Hue = mobMount.Hue;
                    else if (mobile.Mount is Item itemMount)
                        Hue = itemMount.Hue;
                }
                else
                {
                    Hue = 0;
                }
            }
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

            if (Parent != null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        private class CheckTimer : Timer
        {
            private readonly ChameleonDress m_Dress;

            public CheckTimer(ChameleonDress dress) : base(TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(1.0))
            {
                m_Dress = dress;
            }

            protected override void OnTick()
            {
                if (m_Dress.Parent == null || m_Dress.Deleted)
                {
                    Stop();
                    return;
                }

                m_Dress.UpdateHue();
            }
        }
    }

    [Flipable(0x1516, 0x1531)]
    public class ChameleonSkirt : Skirt
    {
        private Timer m_CheckTimer;

        [Constructable]
        public ChameleonSkirt() : base(0)
        {
            LootType = LootType.Blessed;
        }

        public ChameleonSkirt(Serial serial) : base(serial)
        {
        }

        public override string DefaultName => "Chameleon Skirt";

        public override void OnAdded(object parent)
        {
            base.OnAdded(parent);

            UpdateHue();

            if (m_CheckTimer == null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        public override void OnRemoved(object parent)
        {
            base.OnRemoved(parent);

            if (m_CheckTimer != null)
            {
                m_CheckTimer.Stop();
                m_CheckTimer = null;
            }

            Hue = 0;
        }

        private void UpdateHue()
        {
            if (Parent is Mobile mobile)
            {
                if (mobile.Mount != null)
                {
                    if (mobile.Mount is Mobile mobMount)
                        Hue = mobMount.Hue;
                    else if (mobile.Mount is Item itemMount)
                        Hue = itemMount.Hue;
                }
                else
                {
                    Hue = 0;
                }
            }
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

            if (Parent != null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        private class CheckTimer : Timer
        {
            private readonly ChameleonSkirt m_Skirt;

            public CheckTimer(ChameleonSkirt skirt) : base(TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(1.0))
            {
                m_Skirt = skirt;
            }

            protected override void OnTick()
            {
                if (m_Skirt.Parent == null || m_Skirt.Deleted)
                {
                    Stop();
                    return;
                }

                m_Skirt.UpdateHue();
            }
        }
    }

    [Flipable(0x1f7b, 0x1f7c)]
    public class ChameleonDoublet : Doublet
    {
        private Timer m_CheckTimer;

        [Constructable]
        public ChameleonDoublet() : base(0)
        {
            LootType = LootType.Blessed;
        }

        public ChameleonDoublet(Serial serial) : base(serial)
        {
        }

        public override string DefaultName => "Chameleon Doublet";

        public override void OnAdded(object parent)
        {
            base.OnAdded(parent);

            UpdateHue();

            if (m_CheckTimer == null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        public override void OnRemoved(object parent)
        {
            base.OnRemoved(parent);

            if (m_CheckTimer != null)
            {
                m_CheckTimer.Stop();
                m_CheckTimer = null;
            }

            Hue = 0;
        }

        private void UpdateHue()
        {
            if (Parent is Mobile mobile)
            {
                if (mobile.Mount != null)
                {
                    if (mobile.Mount is Mobile mobMount)
                        Hue = mobMount.Hue;
                    else if (mobile.Mount is Item itemMount)
                        Hue = itemMount.Hue;
                }
                else
                {
                    Hue = 0;
                }
            }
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

            if (Parent != null)
            {
                m_CheckTimer = new CheckTimer(this);
                m_CheckTimer.Start();
            }
        }

        private class CheckTimer : Timer
        {
            private readonly ChameleonDoublet m_Doublet;

            public CheckTimer(ChameleonDoublet doublet) : base(TimeSpan.FromSeconds(1.0), TimeSpan.FromSeconds(1.0))
            {
                m_Doublet = doublet;
            }

            protected override void OnTick()
            {
                if (m_Doublet.Parent == null || m_Doublet.Deleted)
                {
                    Stop();
                    return;
                }

                m_Doublet.UpdateHue();
            }
        }
    }
}
