using System;
using System.Collections.Generic;
using System.Linq;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Regions;

namespace Scripts.Custom.Sus.Events.CaveWars
{
    public class CaveWars
    {
        #region Fields

        private static readonly TimeSpan WaitingTime = TimeSpan.FromMinutes(1);
        private static readonly Point3D WaitingRoomLocation = new Point3D(5280, 1185, 0); // Requested waiting room location
        private static readonly Map WaitingRoomMap = Map.Felucca;

        private static List<CaveWarsParticipant> m_Participants = new List<CaveWarsParticipant>();
        private static Timer m_WaitingTimer;
        private static bool m_IsActive;

        // Spawn points will be loaded from CaveWarsSpawnMarker items

        #endregion Fields

        #region Properties

        public static bool IsActive => m_IsActive;
        public static List<CaveWarsParticipant> Participants => m_Participants;

        #endregion Properties

        #region Public Methods

        public static void Initialize()
        {
            // Initialize the start command
            StartCaveWarsCommand.Initialize();
        }

        public static void OnWorldLoad()
        {
            // Create the entrance moongate in Britain after world load
            // CreateEntranceMoongate(); // Commented out to remove entrance gate
        }

        public static void JoinEvent(PlayerMobile player)
        {
            Console.WriteLine($"[CaveWars] JoinEvent called for player {player.Name}");

            if (m_IsActive)
            {
                Console.WriteLine($"[CaveWars] Event is active, rejecting {player.Name}");
                player.SendMessage("CaveWars is already in progress. Please wait for the next round.");
                return;
            }

            if (m_Participants.Any(p => p.Player == player))
            {
                Console.WriteLine($"[CaveWars] Player {player.Name} already registered");
                player.SendMessage("You are already registered for CaveWars.");
                return;
            }

            if (m_Participants.Count >= 15)
            {
                Console.WriteLine($"[CaveWars] Event full ({m_Participants.Count}/15), rejecting {player.Name}");
                player.SendMessage("CaveWars is full (15 players maximum). Please wait for the next round.");
                return;
            }

            // Store player's current gear and location
            var participant = new CaveWarsParticipant(player);
            participant.StoreEquipment();

            // Move to waiting room
            player.MoveToWorld(WaitingRoomLocation, WaitingRoomMap);

            // Equip event gear
            EquipPlayerForEvent(player);

            m_Participants.Add(participant);
            player.SendMessage("Welcome to CaveWars! The event will begin in 1 minute.");

            // Start timer if this is the first participant
            if (m_Participants.Count == 1)
            {
                StartWaitingTimer();
            }
        }

        public static void LeaveEvent(PlayerMobile player)
        {
            var participant = m_Participants.FirstOrDefault(p => p.Player == player);
            if (participant != null)
            {
                participant.RestoreEquipment();
                m_Participants.Remove(participant);
                player.SendMessage("You have left CaveWars.");
            }
        }

        #endregion Public Methods

        #region Private Methods

        private static void CreateEntranceMoongate()
        {
            // Create moongate in Britain - adjust coordinates as needed
            var moongate = new CaveWarsMoongate();
            moongate.MoveToWorld(new Point3D(1420, 1700, 0), Map.Felucca); // Near Britain bank
            moongate.Name = "CaveWars Entrance";
            Console.WriteLine($"[CaveWars] Created entrance moongate at {moongate.Location}");
        }

        private static void EquipPlayerForEvent(PlayerMobile player)
        {
            // Create a special bag to store all items
            var storageBag = new Bag();
            storageBag.Name = "CaveWars Equipment Storage";
            storageBag.Hue = 1153; // Purple hue to match event theme

            // Move ALL backpack items to storage bag
            if (player.Backpack != null)
            {
                var backpackItems = new List<Item>(player.Backpack.Items);
                foreach (var item in backpackItems)
                {
                    if (!item.Deleted)
                    {
                        storageBag.AddItem(item);
                    }
                }
            }

            // Move equipped items to storage bag
            var equippedItems = new List<Item>();
            foreach (var item in player.Items.Where(i => i.Parent == null))
            {
                if (item.Layer != Layer.Backpack)
                {
                    equippedItems.Add(item);
                }
            }

            foreach (var item in equippedItems)
            {
                if (!item.Deleted)
                {
                    storageBag.AddItem(item);
                }
            }

            // Move existing bank items to storage bag
            if (player.BankBox != null)
            {
                var bankItems = new List<Item>(player.BankBox.Items);
                foreach (var item in bankItems)
                {
                    if (!item.Deleted)
                    {
                        storageBag.AddItem(item);
                    }
                }
            }

            // Handle mount - shrink it and put in storage bag
            if (player.Mount != null)
            {
                IMount mount = player.Mount;
                BaseCreature bc = mount as BaseCreature;
                if (bc != null)
                {
                    mount.Rider = null;

                    // Create a shrunk mount item and add to storage bag
                    var shrunkMount = new Server.Cline.ShrinkItem(bc);
                    storageBag.AddItem(shrunkMount);
                }
            }

            // Put the storage bag in the bank
            player.BankBox.AddItem(storageBag);

            // Set stats to 100
            player.RawStr = 100;
            player.RawDex = 100;
            player.RawInt = 100;
            player.Kills = 100;

            // Full heal and mana
            player.Hits = player.HitsMax;
            player.Mana = player.ManaMax;
            player.Stam = player.StamMax;

            // Equip event gear
            player.AddItem(new PlateHelm());
            player.AddItem(new PlateChest());
            player.AddItem(new PlateArms());
            player.AddItem(new PlateLegs());
            player.AddItem(new PlateGloves());
            player.AddItem(new PlateGorget());

            // Add weapon
            var weapon = new Kryss();
            weapon.Name = "CaveWars Weapon";
            player.AddItem(weapon);

            // Add shield
            var shield = new MetalShield();
            shield.Name = "CaveWars Shield";
            player.AddItem(shield);

            // Fill backpack with supplies
            for (int i = 0; i < 50; i++)
            {
                player.Backpack.AddItem(new Bandage());
            }

            for (int i = 0; i < 20; i++)
            {
                player.Backpack.AddItem(new GreaterHealPotion());
                player.Backpack.AddItem(new GreaterCurePotion());
                player.Backpack.AddItem(new TotalRefreshPotion());
            }

            // Add visual effect
            player.FixedParticles(0x376A, 9, 32, 5030, EffectLayer.Waist);
            player.PlaySound(0x1F7);
        }

        private static void StartWaitingTimer()
        {
            if (m_WaitingTimer != null)
                m_WaitingTimer.Stop();

            m_WaitingTimer = Timer.DelayCall(WaitingTime, StartEvent);

            // Start countdown announcements
            World.Broadcast(0x35, true, "CaveWars event has started! 1 minute until the battle begins!");
            StartCountdownAnnouncements();
        }

        private static void StartCountdownAnnouncements()
        {
            // 30 seconds remaining
            Timer.DelayCall(TimeSpan.FromSeconds(30), () =>
            {
                if (m_Participants.Count > 0 && !m_IsActive)
                {
                    World.Broadcast(0x35, true, "CaveWars: 30 seconds remaining to join! Current participants: " + m_Participants.Count);
                }
            });

            // 10 seconds remaining
            Timer.DelayCall(TimeSpan.FromSeconds(50), () =>
            {
                if (m_Participants.Count > 0 && !m_IsActive)
                {
                    World.Broadcast(0x35, true, "CaveWars: 10 seconds remaining! Get ready for battle!");
                }
            });
        }

        private static void StartEvent()
        {
            if (m_Participants.Count <= 1) // Changed to "more than 1" (2+ players)
            {
                // Not enough players, refund everyone and teleport back to Britain
                foreach (var participant in m_Participants)
                {
                    participant.RestoreEquipment();
                    participant.Player.SendMessage("Not enough players for CaveWars. Event cancelled.");
                    // Teleport back to Britain bank
                    participant.Player.MoveToWorld(new Point3D(1420, 1700, 0), Map.Felucca);
                }
                m_Participants.Clear();
                return;
            }

            m_IsActive = true;

            // Randomly teleport players to spawn points from markers
            var spawnPoints = new List<Point3D>(CaveWarsSpawnMarker.GetSpawnPoints());
            var random = new Random();

            foreach (var participant in m_Participants)
            {
                if (spawnPoints.Count > 0)
                {
                    int index = random.Next(spawnPoints.Count);
                    var spawnPoint = spawnPoints[index];
                    spawnPoints.RemoveAt(index);

                    // Freeze player for 15 seconds at spawn
                    participant.Player.Frozen = true;
                    participant.Player.MoveToWorld(spawnPoint, WaitingRoomMap);

                    // Start 15-second countdown
                    StartSpawnCountdown(participant.Player);
                }
                else
                {
                    // No more spawn points, teleport to default location
                    participant.Player.Frozen = true;
                    participant.Player.MoveToWorld(WaitingRoomLocation, WaitingRoomMap);
                    StartSpawnCountdown(participant.Player);
                }
            }

            World.Broadcast(0x35, true, $"CaveWars has begun! {m_Participants.Count} warriors battle in the caves!");

            // Register death handler for corpse deletion
            EventSink.PlayerDeath += OnPlayerDeath;

            // Start periodic winner check every 30 seconds
            StartWinnerCheck();

            // Set overtime announcement at 10 minutes
            Timer.DelayCall(TimeSpan.FromMinutes(10), SendOvertimeAnnouncement);

            // Set timer for event end (30 minutes?) - backup timer
            Timer.DelayCall(TimeSpan.FromMinutes(30), EndEvent);
        }

        private static void SendOvertimeAnnouncement()
        {
            if (!m_IsActive)
                return;

            World.Broadcast(0x35, true, "CaveWars has entered OVERTIME! Monsters will now spawn to speed up the battle!");

            // Trigger monster spawns from CaveWars spawners
            SpawnOvertimeMonsters();
        }

        private static void SpawnOvertimeMonsters()
        {
            // Find all CaveWars spawners and make them spawn monsters
            foreach (var item in World.Items.Values)
            {
                if (item is CaveWarsSpawner spawner && !item.Deleted)
                {
                    spawner.SpawnMonsters();
                }
            }
        }

        private static void OnPlayerDeath(PlayerDeathEventArgs e)
        {
            if (!m_IsActive)
                return;

            var player = e.Mobile as PlayerMobile;
            if (player == null)
                return;

            // Check if the dead player is a CaveWars participant
            var participant = m_Participants.FirstOrDefault(p => p.Player == player);
            if (participant != null)
            {
                // Add smoke effect at death location
                player.FixedParticles(0x3728, 10, 15, 5042, EffectLayer.Head); // Smoke effect
                player.PlaySound(0x208); // Smoke sound

                // Schedule corpse deletion for the next tick to ensure it's created
                Timer.DelayCall(() =>
                {
                    if (player.Corpse != null && !player.Corpse.Deleted)
                    {
                        player.Corpse.Delete();
                    }
                });
            }
        }

        private static void StartSpawnCountdown(PlayerMobile player)
        {
            StartSpawnCountdownRecursive(player, 15);
        }

        private static void StartSpawnCountdownRecursive(PlayerMobile player, int countdown)
        {
            if (player == null || player.Deleted || player.Map == Map.Internal)
                return;

            player.SendMessage($"CaveWars starting in {countdown} seconds...");

            if (countdown > 0)
            {
                // Continue countdown
                Timer.DelayCall(TimeSpan.FromSeconds(1), () =>
                {
                    StartSpawnCountdownRecursive(player, countdown - 1);
                });
            }
            else
            {
                // Unfreeze player
                player.Frozen = false;
                player.SendMessage("CaveWars has begun! Fight!");
            }
        }

        private static void StartWinnerCheck()
        {
            Timer.DelayCall(TimeSpan.FromSeconds(30), () =>
            {
                if (!m_IsActive)
                    return;

                // Check if only 1 player remains
                var survivors = m_Participants.Where(p => p.Player.Alive && p.Player.Map != Map.Internal).ToList();

                if (survivors.Count <= 1)
                {
                    // End the event early
                    EndEventEarly(survivors);
                }
                else
                {
                    // Continue checking
                    StartWinnerCheck();
                }
            });
        }

        private static void EndEventEarly(List<CaveWarsParticipant> survivors)
        {
            m_IsActive = false;

            // Unregister death handler
            EventSink.PlayerDeath -= OnPlayerDeath;

            if (survivors.Count == 1)
            {
                var winner = survivors[0];
                World.Broadcast(0x35, true, $"{winner.Player.Name} has won CaveWars!");

                // Give reward
                var reward = new CaveWarsReward();
                winner.Player.AddToBackpack(reward);
            }
            else
            {
                World.Broadcast(0x35, true, "CaveWars ended with no survivors!");
            }

            // Process all participants
            foreach (var participant in m_Participants)
            {
                if (participant.Player.Map != Map.Internal)
                {
                    var player = participant.Player;

                    // Resurrect dead players
                    if (!player.Alive)
                    {
                        player.Resurrect();
                    }

                    // Set full health
                    player.Hits = player.HitsMax;

                    // Delete event supplies (bandages and potions)
                    CleanupEventSupplies(player);

                    // Restore original equipment and location
                    participant.RestoreEquipment();

                    // Send back to waiting room
                    player.MoveToWorld(WaitingRoomLocation, WaitingRoomMap);
                }
            }

            // Delete the entrance moongate
            DeleteEntranceMoongate();

            // Delete all spawners
            DeleteAllSpawners();

            m_Participants.Clear();
        }

        private static void CleanupEventSupplies(PlayerMobile player)
        {
            if (player.Backpack != null)
            {
                // Remove bandages
                var bandages = player.Backpack.FindItemsByType(typeof(Bandage));
                foreach (var bandage in bandages)
                {
                    bandage.Delete();
                }

                // Remove potions
                var potions = player.Backpack.FindItemsByType(typeof(BasePotion));
                foreach (var potion in potions)
                {
                    potion.Delete();
                }
            }
        }

        private static void DeleteEntranceMoongate()
        {
            // Find and delete the CaveWars entrance moongate
            foreach (var item in World.Items.Values)
            {
                if (item is CaveWarsMoongate moongate && !item.Deleted)
                {
                    moongate.Delete();
                    break; // Only delete one moongate
                }
            }
        }

        private static void DeleteAllSpawners()
        {
            // Find and delete all CaveWars spawners
            var spawnersToDelete = new System.Collections.Generic.List<CaveWarsSpawner>();

            foreach (var item in World.Items.Values)
            {
                if (item is CaveWarsSpawner spawner && !item.Deleted)
                {
                    spawnersToDelete.Add(spawner);
                }
            }

            // Delete them outside the enumeration
            foreach (var spawner in spawnersToDelete)
            {
                spawner.Delete();
            }
        }

        private static void EndEvent()
        {
            m_IsActive = false;

            // Unregister death handler
            EventSink.PlayerDeath -= OnPlayerDeath;

            // Find winner (last player standing)
            var survivors = m_Participants.Where(p => p.Player.Alive && p.Player.Map != Map.Internal).ToList();

            if (survivors.Count == 1)
            {
                var winner = survivors[0];
                World.Broadcast(0x35, true, $"{winner.Player.Name} has won CaveWars!");

                // Give reward
                var reward = new CaveWarsReward();
                winner.Player.AddToBackpack(reward);
            }
            else if (survivors.Count > 1)
            {
                World.Broadcast(0x35, true, "CaveWars ended in a tie!");
            }
            else
            {
                World.Broadcast(0x35, true, "CaveWars ended with no survivors!");
            }

            // Restore all participants
            foreach (var participant in m_Participants)
            {
                if (participant.Player.Map != Map.Internal)
                {
                    participant.RestoreEquipment();
                    participant.Player.MoveToWorld(new Point3D(1420, 1700, 0), Map.Felucca); // Back to Britain
                }
            }

            m_Participants.Clear();
        }

        #endregion Private Methods
    }

    public class CaveWarsParticipant
    {
        public PlayerMobile Player { get; }
        public List<Item> StoredItems { get; } = new List<Item>();
        public Point3D OriginalLocation { get; }
        public Map OriginalMap { get; }
        public int OriginalStr { get; }
        public int OriginalDex { get; }
        public int OriginalInt { get; }
        public int OriginalKills { get; }
        public IMount OriginalMount { get; }

        public CaveWarsParticipant(PlayerMobile player)
        {
            Player = player;
            OriginalLocation = player.Location;
            OriginalMap = player.Map;
            OriginalStr = player.RawStr;
            OriginalDex = player.RawDex;
            OriginalInt = player.RawInt;
            OriginalKills = player.Kills;
            OriginalMount = player.Mount;
        }

        public void StoreEquipment()
        {
            // Store ALL items (equipped and in backpack/bank)
            foreach (var item in Player.Items.Where(i => i.Parent == null))
            {
                StoredItems.Add(item);
            }

            // Also store backpack contents
            if (Player.Backpack != null)
            {
                foreach (var item in Player.Backpack.Items.Where(i => i != null && !i.Deleted))
                {
                    StoredItems.Add(item);
                }
            }

            // Store bank box contents
            if (Player.BankBox != null)
            {
                foreach (var item in Player.BankBox.Items.Where(i => i != null && !i.Deleted))
                {
                    StoredItems.Add(item);
                }
            }
        }

        public void RestoreEquipment()
        {
            // Restore stats
            Player.RawStr = OriginalStr;
            Player.RawDex = OriginalDex;
            Player.RawInt = OriginalInt;
            Player.Kills = OriginalKills;

            // Dismount if currently mounted
            if (Player.Mount != null)
            {
                IMount mount = Player.Mount;
                mount.Rider = null;
            }

            // Remount if was originally mounted
            if (OriginalMount != null)
            {
                OriginalMount.Rider = Player;
            }

            // Remove event gear
            var itemsToRemove = new List<Item>();
            foreach (var item in Player.Items.Where(i => i.Parent == null))
            {
                if (item.Name?.Contains("CaveWars") == true)
                {
                    itemsToRemove.Add(item);
                }
            }

            foreach (var item in itemsToRemove)
            {
                item.Delete();
            }

            // Clear current inventory
            var currentItems = new List<Item>(Player.Items.Where(i => i.Parent == null));
            foreach (var item in currentItems)
            {
                if (!item.Deleted)
                    item.Delete();
            }

            // Restore original items to their proper locations
            foreach (var item in StoredItems)
            {
                if (!item.Deleted)
                {
                    Player.AddItem(item);
                }
            }

            StoredItems.Clear();
        }
    }
}
