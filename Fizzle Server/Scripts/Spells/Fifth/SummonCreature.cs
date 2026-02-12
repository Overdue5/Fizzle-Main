using System;
using Server.Custom.Polymorph;
using Server.Items;
using Server.Mobiles;

namespace Server.Spells.Fifth
{
    public class SummonCreatureSpell : MagerySpell
    {
        public override SpellCircle Circle => SpellCircle.Fifth;
        public override int Sound => 0x215;

        private readonly bool m_HasNoTarget;
        public override bool CanTargetGround => true;
        public override bool HasNoTarget => m_HasNoTarget;

        private static readonly SpellInfo m_Info = new SpellInfo(
                "Summon Creature", "Kal Xen",
                263,
                9040,
                Reagent.Bloodmoss,
                Reagent.MandrakeRoot,
                Reagent.SpidersSilk
            );

        private readonly SummonCreatureEntry m_SummonCreatureEntry;

        public SummonCreatureSpell(Mobile caster, Item scroll) : base(caster, scroll, m_Info)
        {
			m_HasNoTarget = true;
        }

        public SummonCreatureSpell(Mobile caster, Item scroll, SummonCreatureEntry summonCreatureEntry) : base(caster, scroll, m_Info)
        {
            m_SummonCreatureEntry = summonCreatureEntry;
            Caster.SendAsciiMessage("Where do you wish to summon the creature?");
			m_HasNoTarget = false;
        }

        public override void OnPlayerCast()
        {
            Target((IPoint3D)SphereSpellTarget);
        }

        public override void OnCast()
        {
            Target(Caster.Location);
        }

        public override bool CheckCast()
        {
            if (m_SummonCreatureEntry == null)
            {
                Caster.SendMenu(new SummonCreatureMenu(Caster, Scroll));
                return false;
            }

            return base.CheckCast();
        }

        public void Target(IPoint3D p)
        {
            if (!Caster.CanSee(p) || !Caster.InLOS(p))
            {
                Caster.SendAsciiMessage("Target is not in line of sight.");
                DoFizzle();
            }
            else if (CheckSequence())
            {
                // Check if trying to summon restricted creatures in dungeons
                if (m_SummonCreatureEntry != null && Server.Cline.DungeonMountSystem.IsDungeonRegion(Caster.Region))
                {
                    Type creatureType = m_SummonCreatureEntry.Creature;
                    if (creatureType == typeof(Horse) || creatureType == typeof(PolarBear))
                    {
                        Caster.SendAsciiMessage("You cannot summon this creature in a dungeon.");
                        DoFizzle();
                        FinishSequence();
                        return;
                    }
                }

                BaseCreature creature = null;

                if (m_SummonCreatureEntry != null)
                    creature = (BaseCreature)Activator.CreateInstance(m_SummonCreatureEntry.Creature);

                if (creature != null)
                    Summon(creature, Caster, Sound, TimeSpan.FromSeconds(60 + (Caster.Skills.Magery.Base * 2)), new Point3D(p));
            }

            FinishSequence();
        }

        public void Summon(BaseCreature creature, Mobile caster, int sound, TimeSpan duration, Point3D spawnAt)
        {
            Map map = caster.Map;

            if (map == null)
                return;

            if (map.CanFit(spawnAt.X, spawnAt.Y, spawnAt.Z, 1, true, false, true))
            {
                BaseCreature.Summon(creature, caster, spawnAt, sound, duration);
                return;
            }

            creature.Delete();
            caster.SendLocalizedMessage(501942); // That location is blocked.
        }
    }
}
