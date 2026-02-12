using Server.Mobiles;

namespace Server.Custom.Zed
{
    public static class CheckNotorietyForEvents
    {
        public static bool PlayersInEvents(Mobile attaker, Mobile defender)
        {
            // BattleChest system removed - always return false
            return false;
        }

        private static Mobile GetOwner(Mobile mob)
        {
            if (mob is PlayerMobile)
                return mob;
            if (mob is BaseCreature bc)
                if (bc.LastOwner != null)
                    return bc.LastOwner;
                else if (bc.Summoned && bc.SummonMaster != null)
                    return bc.SummonMaster;
                else if (bc.BardMaster != null)
                    return bc.BardMaster;
            return mob;
        }
    }
    
}
