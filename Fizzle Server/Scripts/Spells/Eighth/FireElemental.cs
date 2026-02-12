using System;
using Server.Items;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Spells.Eighth
{
    public class FireElementalSpell : MagerySpell
    {
        public override SpellCircle Circle => SpellCircle.Eighth;
        public override int Sound => 0x217;

        public override bool HasNoTarget => true;

        private static readonly SpellInfo m_Info = new SpellInfo(
				"Fire Elemental", "Kal Vas Xen Flam",
				269,
                9050,
                true,
				Reagent.Bloodmoss,
				Reagent.MandrakeRoot,
				Reagent.SpidersSilk,
				Reagent.SulfurousAsh
			);

		public FireElementalSpell( Mobile caster, Item scroll ) : base( caster, scroll, m_Info )
		{
		}

		public override bool CheckCast()
		{
			if ( !base.CheckCast() )
				return false;

			if (HasSummonedElemental(Caster))
			{
				Caster.SendMessage("You already have a summoned elemental or daemon.");
				return false;
			}

			return true;
		}

		private bool HasSummonedElemental(Mobile caster)
		{
			foreach (Mobile m in World.Mobiles.Values)
			{
				if (m is BaseCreature bc && bc.SummonMaster == caster && bc.Summoned)
				{
					if (m is AirElemental || m is Daemon || m is EarthElemental || m is FireElemental || m is WaterElemental)
						return true;
				}
			}
			return false;
		}

        public override void OnCast()
        {
            if (Caster is PlayerMobile)
            {
                Target((IPoint3D)SphereSpellTarget);
            }
            else
                Caster.Target = new InternalTarget(this);
        }

        public void Target(IPoint3D p)
        {
            Map map = Caster.Map;

            SpellHelper.GetSurfaceTop(ref p);

            if (SphereSpellTarget is BaseWand)
            {
                BaseWand bw = SphereSpellTarget as BaseWand;
                bw.RechargeWand(Caster, this);
            }
            else if ((map == null || !map.CanSpawnMobile(p.X, p.Y, p.Z)) && !(SphereSpellTarget is Mobile))
            {
                Caster.SendLocalizedMessage(501942); // That location is blocked.
            }
            else if (/*SpellHelper.CheckTown(p, Caster) && */CheckSequence())
            {
                TimeSpan duration;

                if (Core.AOS)
                    duration = TimeSpan.FromSeconds(90.0);
                else
                    duration = TimeSpan.FromSeconds(Utility.Random(300, 240));

                if (Caster.InLOS(p))
                {
                    BaseCreature elemental = new FireElemental();
                    elemental.ControlSlots = 3;
                    SpellHelper.Summon(elemental, Caster, Sound, duration, false, false, new Point3D(p));
                }
                else
                    Caster.SendAsciiMessage("You can't see that.");
            }

            FinishSequence();
        }

        private class InternalTarget : Target
        {
            private FireElementalSpell m_Owner;

            public InternalTarget(FireElementalSpell owner)
                : base(12, true, TargetFlags.None)
            {
                m_Owner = owner;
            }

            protected override void OnTarget(Mobile from, object o)
            {
                if (o is IPoint3D)
                    m_Owner.Target((IPoint3D)o);
            }

            protected override void OnTargetOutOfLOS(Mobile from, object o)
            {
                from.SendLocalizedMessage(501943); // Target cannot be seen. Try again.
                from.Target = new InternalTarget(m_Owner);
                from.Target.BeginTimeout(from, TimeoutTime - DateTime.UtcNow);
                m_Owner = null;
            }

            protected override void OnTargetFinish(Mobile from)
            {
                if (m_Owner != null)
                    m_Owner.FinishSequence();
            }
        }
	}
}
