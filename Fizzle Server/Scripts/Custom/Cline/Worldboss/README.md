# World Boss System

This is a dynamic boss spawning system for dungeons in Ultima Online. It adds challenging world bosses that spawn at random intervals, have special abilities, and drop valuable loot and artifacts.

## Features

- Random boss spawning in dungeon pedestals
- Multiple boss types with unique attacks
- Automatic reward distribution to top damage dealers
- Discord webhook notifications
- Epic death sequences with portals and magical effects
- Temporal chests that unlock after boss death
- Reward NPCs that appear after combat

## Installation

1. Drop all these files into your `Scripts/Custom/Cline/Worldboss/` folder:
   - WorldBoss.cs
   - WorldBossEvent.cs
   - WorldBossPedestal.cs
   - WorldBossRewardNPC.cs
   - Boss.cs

2. Add this to your `Scripts/Misc/Broadcasts.cs` file (or wherever you initialize scripts):
   ```csharp
   Server.Engines.WorldBoss.WorldBossEvent.Initialize();
   Server.Engines.WorldBoss.TeleportToPedestalsCommand.Initialize();
   ```

3. Compile your shard with `[scripts` or however you recompile normally.

4. Place pedestals in your dungeons:
   - `[add WorldBossPedestal` - this spawns an invisible pedestal
   - Place at least one in each dungeon where you want bosses to spawn
   - The pedestal will automatically start a timer and spawn bosses periodically

## How Bosses Work

Bosses spawn randomly at pedestal locations in dungeons. They have:
- Tons of health (50k-75k depending on the boss type)
- High resistances to everything
- Special abilities that trigger every 20-45 seconds
- Epic loot tables with artifacts and scrolls
- A smoking metal chest that appears when they die (unlocks after 1 minute)
- Top 3 damage dealers get special rewards and announcements
- Everyone who participates gets some gold

After the boss dies, a reward NPC appears with additional prizes for nearby players.

## Commands

- `[SummonWorldBoss` - Forces a boss to spawn at a random pedestal (GM only)
- `[StopWorldBoss` - Kills the active boss and stops the event (GM only)
- `[TeleportToWorldBoss` or `[TeleportToBoss` - Teleports you to the active boss (GM only)
- `[TeleportToPedestals` - Teleports you to a random boss pedestal (GM only)

## Boss Types

Currently there are 6 boss types:
- **Boss** - Generic badass dungeon boss with full plate armor
- **Ancient Terror** - Daemon-like boss that summons minions
- **Shadow Overlord** - Stealthy boss that teleports and ambushes
- **Flame Tyrant** - Fire elemental with meteor showers and breath attacks
- **Ice Wraith** - Cold boss that freezes players and summons snow elementals
- **Void Behemoth** - Heavy hitter with void rifts and shaking attacks

All bosses are immune to poison, bard abilities, provocation, and area peace.

## Customization

- Change spawn intervals in the pedestal properties
- Modify boss stats in WorldBoss.cs
- Adjust loot tables in the BaseWorldBoss.GenerateLoot()
- Add new boss types by inheriting from BaseWorldBoss

## Notes

- Bosses only spawn in dungeons (regions with DungeonRegion)
- Pedestals are invisible but you can double-click them to see info
- The system sends Discord messages when bosses spawn and die (hook up your webhooks in WorldBossEvent.cs)
- Respawn timer is 6 hours after a boss dies
- Temporal chests smoke for 1 minute then unlock
- Rewards are distributed to players within 10 tiles of the corpse

If you break it or find bugs, fix it yourself or something. Enjoy the chaos!
