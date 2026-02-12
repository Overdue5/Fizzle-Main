using System;
using System.Text.RegularExpressions;
using Server.Items;

namespace Server.Mobiles
{
	public class Paragon
	{
		public static double ChestChance = .10;         // Chance that a paragon will carry a paragon chest
		public static Map[] Maps         = new Map[]    // Maps that paragons will spawn on
		{
			Map.Felucca,
			Map.Trammel,
			Map.Ilshenar,
			Map.Malas,
			Map.Tokuno,
			Map.TerMur
		};

		public static Type[] Artifacts = new Type[]
		{
			typeof( OrcishVisage ), typeof( PolarBearMask )
		};

	public static int    Hue   = 2026;        // Paragon hue
		
		// Buffs
		public static double HitsBuff   = 5.0;
		public static double StrBuff    = 1.05;
		public static double IntBuff    = 1.20;
		public static double DexBuff    = 1.20;
		public static double SkillsBuff = 1.20;
		public static double SpeedBuff  = 1.20;
		public static double FameBuff   = 1.40;
		public static double KarmaBuff  = 1.40;
		public static int    DamageBuff = 5;

	public static void Convert( BaseCreature bc )
	{
		if ( bc.IsParagon )
			return;

		bc.Hue = Hue;

		// Play spawn effects
		Effects.SendLocationParticles(EffectItem.Create(bc.Location, bc.Map, EffectItem.DefaultDuration), 0x3728, 10, 10, 2023);
		Effects.SendLocationParticles(EffectItem.Create(bc.Location, bc.Map, EffectItem.DefaultDuration), 0x376A, 10, 30, 1157);
		Effects.PlaySound(bc.Location, bc.Map, 0x1FE);

		// Send message to nearby players
		foreach (Mobile m in bc.GetMobilesInRange(12))
		{
			if (m is PlayerMobile)
				m.SendMessage(0x22, "A Paragon has spawned!");
		}

			if ( bc.HitsMaxSeed >= 0 )
				bc.HitsMaxSeed = (int)( bc.HitsMaxSeed * HitsBuff );
			
			bc.RawStr = (int)( bc.RawStr * StrBuff );
			bc.RawInt = (int)( bc.RawInt * IntBuff );
			bc.RawDex = (int)( bc.RawDex * DexBuff );

			bc.Hits = bc.HitsMax;
			bc.Mana = bc.ManaMax;
			bc.Stam = bc.StamMax;

			for( int i = 0; i < bc.Skills.Length; i++ )
			{
				Skill skill = bc.Skills[i];

				if ( skill.Base > 0.0 )
					skill.Base *= SkillsBuff;
			}

			bc.PassiveSpeed /= SpeedBuff;
			bc.ActiveSpeed /= SpeedBuff;

			bc.DamageMin += DamageBuff;
			bc.DamageMax += DamageBuff;

			if ( bc.Fame > 0 )
				bc.Fame = (int)( bc.Fame * FameBuff );

			if ( bc.Fame > 32000 )
				bc.Fame = 32000;

			// TODO: Mana regeneration rate = Sqrt( buffedFame ) / 4

			if ( bc.Karma != 0 )
			{
				bc.Karma = (int)( bc.Karma * KarmaBuff );

				if( Math.Abs( bc.Karma ) > 32000 )
					bc.Karma = 32000 * Math.Sign( bc.Karma );
			}
		}

		public static void UnConvert( BaseCreature bc )
		{
			if ( !bc.IsParagon )
				return;

			bc.Hue = 0;

			if ( bc.HitsMaxSeed >= 0 )
				bc.HitsMaxSeed = (int)( bc.HitsMaxSeed / HitsBuff );
			
			bc.RawStr = (int)( bc.RawStr / StrBuff );
			bc.RawInt = (int)( bc.RawInt / IntBuff );
			bc.RawDex = (int)( bc.RawDex / DexBuff );

			bc.Hits = bc.HitsMax;
			bc.Mana = bc.ManaMax;
			bc.Stam = bc.StamMax;

			for( int i = 0; i < bc.Skills.Length; i++ )
			{
				Skill skill = bc.Skills[i];

				if ( skill.Base > 0.0 )
					skill.Base /= SkillsBuff;
			}
			
			bc.PassiveSpeed *= SpeedBuff;
			bc.ActiveSpeed *= SpeedBuff;

			bc.DamageMin -= DamageBuff;
			bc.DamageMax -= DamageBuff;

			if ( bc.Fame > 0 )
				bc.Fame = (int)( bc.Fame / FameBuff );
			if ( bc.Karma != 0 )
				bc.Karma = (int)( bc.Karma / KarmaBuff );
		}

	public static string[] ExcludedTypes = new string[]
	{
		"Dog", "Cat", "Horse", "Llama",
		"Bird", "TropicalBird", "Chicken", "Eagle", "Crane", "Phoenix",
		"BritishGuard"
	};

	public static bool CheckConvert( BaseCreature bc )
	{
		return CheckConvert( bc, bc.Location, bc.Map );
	}

	public static bool CheckConvert( BaseCreature bc, Point3D location, Map m )
	{
		if ( Array.IndexOf( Maps, m ) < 0 )
			return false;

		if ( bc.GetType().IsSubclassOf( typeof( Server.Mobiles.BaseVendor ) ) )
			return false;

		if ( bc.GetType().IsSubclassOf( typeof( Server.Mobiles.BaseGuard ) ) )
			return false;

		if ( bc.GetType().IsSubclassOf( typeof( Server.Mobiles.BaseShieldGuard ) ) )
			return false;

		if ( bc.GetType().IsSubclassOf( typeof( Server.Factions.BaseFactionGuard ) ) )
			return false;

		if ( Array.IndexOf( ExcludedTypes, bc.GetType().Name ) >= 0 )
			return false;

		// 5% chance to become Paragon
		return 0.05 > Utility.RandomDouble();
	}

		public static bool CheckArtifactChance( Mobile m, BaseCreature bc )
		{
			if ( !Core.AOS )
				return false;

			double fame = bc.Fame;

			if ( fame > 32000 )
				fame = 32000;

			double chance = 1 / ( Math.Max( 10, 100 * ( 0.83 - Math.Round( Math.Log( Math.Round( fame / 6000, 3 ) + 0.001, 10 ), 3 ) ) ) * ( 100 - Math.Sqrt( m.Luck ) ) / 100.0 );

			return chance > Utility.RandomDouble();
		}

		public static void GiveArtifactTo( Mobile m )
		{
			if (Artifacts.Length == 0)
				return;

			Item item = (Item)Activator.CreateInstance( Artifacts[Utility.Random(Artifacts.Length)] );

			if ( m.AddToBackpack( item ) )
				m.SendMessage( "As a reward for slaying the mighty paragon, an artifact has been placed in your backpack." );
			else
				m.SendMessage( "As your backpack is full, your reward for destroying the legendary paragon has been placed at your feet." );
		}

		public static void PackParagonLoot( BaseCreature bc, int level )
		{
			Container pack = bc.Backpack;

			if (pack == null)
			{
				pack = new Backpack { Movable = false };
				bc.AddItem(pack);
			}

			// Pack gold
			pack.DropItem(new Gold(level * 1000));

			// Pack scrolls
			for (int i = 0; i < level * 2; ++i)
				pack.DropItem(Loot.RandomScroll(0, 63, SpellbookType.Regular));

			// Pack magical items
			for (int i = 0; i < level * 3; ++i)
			{
				Item item = Core.AOS ? Loot.RandomArmorOrShieldOrWeaponOrJewelry() : Loot.RandomArmorOrShieldOrWeapon();

				if (item is BaseWeapon weapon)
				{
					if (Core.AOS)
					{
						GetRandomAOSStats(out int attributeCount, out int min, out int max);
						BaseRunicTool.ApplyAttributesTo(weapon, attributeCount, min, max);
					}
					else
					{
						weapon.DamageLevel = (WeaponDamageLevel)Utility.Random(6);
						weapon.AccuracyLevel = (WeaponAccuracyLevel)Utility.Random(6);
						weapon.DurabilityLevel = (WeaponDurabilityLevel)Utility.Random(6);
					}
					pack.DropItem(item);
				}
				else if (item is BaseArmor armor)
				{
					if (Core.AOS)
					{
						GetRandomAOSStats(out int attributeCount, out int min, out int max);
						BaseRunicTool.ApplyAttributesTo(armor, attributeCount, min, max);
					}
					else
					{
						armor.ProtectionLevel = (ArmorProtectionLevel)Utility.Random(6);
						armor.Durability = (ArmorDurabilityLevel)Utility.Random(6);
					}
					pack.DropItem(item);
				}
				else if (item is BaseHat hat)
				{
					if (Core.AOS)
					{
						GetRandomAOSStats(out int attributeCount, out int min, out int max);
						BaseRunicTool.ApplyAttributesTo(hat, attributeCount, min, max);
					}
					pack.DropItem(item);
				}
				else if (item is BaseJewel jewel)
				{
					GetRandomAOSStats(out int attributeCount, out int min, out int max);
					BaseRunicTool.ApplyAttributesTo(jewel, attributeCount, min, max);
					pack.DropItem(item);
				}
			}

			// Pack reagents
			for (int i = 0; i < level * 2; i++)
			{
				Item item = Loot.RandomPossibleReagent();
				item.Amount = Utility.RandomMinMax(80, 120);
				pack.DropItem(item);
			}

			// Pack gems
			for (int i = 0; i < level * 2; i++)
				pack.DropItem(Loot.RandomGem());

			// 50% chance to drop a statue of the creature
			if (Utility.RandomDouble() < 0.5)
			{
				Item statue = GetCreatureStatue(bc);
				if (statue != null)
					pack.DropItem(statue);
			}

			// 30% chance to drop rare hair dye
			if (Utility.RandomDouble() < 0.3)
			{
				pack.DropItem(new RareHairDye());
			}

			// 30% chance to drop rare beard dye
			if (Utility.RandomDouble() < 0.3)
			{
				pack.DropItem(new RareBeardDye());
			}

			// Pack treasure map
			pack.DropItem(new TreasureMap(level + 2, Map.Felucca));
		}

		private static Item GetCreatureStatue(BaseCreature bc)
		{
			string typeName = bc.GetType().Name;
			Item statue = null;

			switch (typeName)
			{
				case "Gargoyle": statue = new GargoyleStatue(); break;
				case "StoneGargoyle": statue = new StoneGargoyleStatue(); break;
				case "GargoyleDestroyer": statue = new GargoyleStatue(); break;
				case "GargoyleEnforcer": statue = new GargoyleStatue(); break;
				case "Dragon": statue = new DragonStatue(); break;
				case "Drake": statue = new DragonStatue(); break;
				case "Wyvern": statue = new WyvernStatue(); break;
				case "Daemon": statue = new DaemonStatue(); break;
				case "Balron": statue = new DaemonStatue(); break;
				case "Succubus": statue = new DaemonStatue(); break;
				case "Imp": statue = new ImpStatue(); break;
				case "Orc": statue = new OrcStatue(); break;
				case "OrcCaptain": statue = new OrcCaptainStatue(); break;
				case "OrcLord": statue = new OrcLordStatue(); break;
				case "OrcShaman": statue = new OrcShamanStatue(); break;
				case "Troll": statue = new TitanStatue(); break;
				case "Ogre": statue = new OgreLordStatue(); break;
				case "Cyclops": statue = new CyclopsStatue(); break;
				case "Titan": statue = new TitanStatue(); break;
				case "GiantSpider": statue = new GiantSpiderStatue(); break;
				case "DreadSpider": statue = new DreadSpiderStatue(); break;
				case "FrostSpider": statue = new FrostSpiderStatue(); break;
				case "BlackWidow": statue = new BlackWidowSpiderStatue(); break;
				case "Skeleton": statue = new SkeletonStatue(); break;
				case "SkeletonKnight": statue = new SkeletonKnightStatue(); break;
				case "SkeletonMage": statue = new SkeletonMageStatue(); break;
				case "Lich": statue = new LicheStatue(); break;
				case "LichLord": statue = new LicheLordStatue(); break;
				case "Zombie": statue = new ZombieStatue(); break;
				case "Mummy": statue = new MummyStatue(); break;
				case "Ghoul": statue = new GhoulStatue(); break;
				case "RottingCorpse": statue = new RottingCorpseStatue(); break;
				case "HeadlessOne": statue = new HeadlessStatue(); break;
				case "Wolf": statue = new WolfStatue(); break;
				case "DireWolf": statue = new DireWolfStatue(); break;
				case "GrayWolf": statue = new GrayWolfStatue(); break;
				case "TimberWolf": statue = new TimberWolfStatue(); break;
				case "HellHound": statue = new HellHoundStatue(); break;
				case "Cougar": statue = new CougarStatue(); break;
				case "Panther": statue = new PantherStatue(); break;
				case "Hellcat": statue = new HellcatStatue(); break;
				case "SnowLeopard": statue = new SnowLeopardStatue(); break;
				case "GrizzlyBear": statue = new DireWolfStatue(); break; // Closest match
				case "PolarBear": statue = new DireWolfStatue(); break;
				case "Slime": statue = new SlimeStatue(); break;
				case "Mongbat": statue = new MongbatStatue(); break;
				case "Gazer": statue = new GazerStatue(); break;
				case "ElderGazer": statue = new GazerStatue(); break;
				case "Ratman": statue = new RatmanStatue(); break;
				case "RatmanArcher": statue = new RatmanStatue(); break;
				case "RatmanMage": statue = new RatmanStatue(); break;
				case "OphidianWarrior": statue = new OphidianWarriorStatue(); break;
				case "OphidianArcher": statue = new OphidianWarriorStatue(); break;
				case "OphidianMage": statue = new OphidianMageStatue(); break;
				case "OphidianKnight": statue = new OphidianKnightStatue(); break;
				case "OphidianArchmage": statue = new OphidianArchmageStatue(); break;
				case "OphidianMatriarch": statue = new OphidianQueenStatue(); break;
				case "TerathanWarrior": statue = new TerathanWarriorStatue(); break;
				case "TerathanDrone": statue = new TerathanDroneStatue(); break;
				case "TerathanAvenger": statue = new TerathanAvengerStatue(); break;
				case "TerathanMatriarch": statue = new TerathanQueenStatue(); break;
				case "SolenWarrior": statue = new SolenWarriorStatue(); break;
				case "SolenWorker": statue = new SolenWorkerStatue(); break;
				case "SolenQueen": statue = new SolenQueenStatue(); break;
				case "RuneBeetle": statue = new RuneBeetleStatue(); break;
				case "FireElemental": statue = new FireElementalStatue(); break;
				case "WaterElemental": statue = new WaterElementalStatue(); break;
				case "EarthElemental": statue = new FireElementalStatue(); break; // Closest match
				case "AirElemental": statue = new FireElementalStatue(); break;
				case "IceElemental": statue = new IceElementalStatue(); break;
				case "PoisonElemental": statue = new PoisonElementalStatue(); break;
				case "BloodElemental": statue = new BloodElementalStatue(); break;
				case "AcidElemental": statue = new AcidElementalStatue(); break;
				case "SnowElemental": statue = new SnowElementalStatue(); break;
				case "SandVortex": statue = new SandVortexStatue(); break;
				case "Kraken": statue = new KrakenStatue(); break;
				case "SeaHorse": statue = new SeaHorseStatue(); break;
				case "GiantFrog": statue = new GiantFrogStatue(); break;
				case "GiantToad": statue = new GiantFrogStatue(); break;
				case "BullFrog": statue = new GiantFrogStatue(); break;
				case "GiantSnake": statue = new GiantSnakeStatue(); break;
				case "GiantSerpent": statue = new GiantSnakeStatue(); break;
				case "LargeSnake": statue = new GiantSnakeStatue(); break;
				case "Snake": statue = new GiantSnakeStatue(); break;
				case "Corpser": statue = new CorpserStatue(); break;
				case "AncientWyrm": statue = new DragonStatue(); break;
				case "ShadowWyrm": statue = new DragonStatue(); break;
				case "WhiteWyrm": statue = new DragonStatue(); break;
				case "SilverSerpent": statue = new GiantSilverSnakeStatue(); break;
				case "GiantIceSnake": statue = new GiantIceSnakeStatue(); break;
				case "GiantLavaSnake": statue = new GiantLavaSnakeStatue(); break;
				case "LavaSnake": statue = new GiantLavaSnakeStatue(); break;
				case "Scorpion": statue = new GiantScorpionStatue(); break;
				case "Ferret": statue = new FerretStatue(); break;
				case "Squirrel": statue = new SquirrelStatue(); break;
				case "Rabbit": statue = new FerretStatue(); break; // Closest match
				case "Dog": statue = new DogHoundStatue(); break;
				case "Cat": statue = new CougarStatue(); break; // Closest match
				case "Horse": statue = new NightmareStatue(); break; // Closest match
				case "BrownBear": statue = new DireWolfStatue(); break;
				case "BlackBear": statue = new DireWolfStatue(); break;
				case "Gorilla": statue = new SilverbackGorillaStatue(); break;
				case "SilverbackGorilla": statue = new SilverbackGorillaStatue(); break;
				case "Pig": statue = new CougarStatue(); break; // Closest match
				case "Cow": statue = new DireWolfStatue(); break; // Closest match
				case "Goat": statue = new BillyGoatStatue(); break;
				case "Sheep": statue = new BillyGoatStatue(); break; // Closest match
				case "Chicken": statue = new FerretStatue(); break; // Closest match
				case "Eagle": statue = new FerretStatue(); break; // Closest match
				case "Bird": statue = new FerretStatue(); break; // Closest match
				case "GiantRat": statue = new FerretStatue(); break;
				case "Rat": statue = new FerretStatue(); break;
				case "Mouse": statue = new FerretStatue(); break;
				case "VampireBat": statue = new VampireBatStatue(); break;
				case "GiantBat": statue = new VampireBatStatue(); break;
				case "Bat": statue = new VampireBatStatue(); break;
				case "EvilMage": statue = new EvilMageStatue(); break;
				case "EvilMageLord": statue = new EvilMageStatue(); break;
				case "OrcishLord": statue = new OrcLordStatue(); break;
				case "OrcishMage": statue = new OrcShamanStatue(); break;
				case "FrostTroll": statue = new TitanStatue(); break;
				case "SeaSerpent": statue = new KrakenStatue(); break; // Closest match
				case "DeepSeaSerpent": statue = new KrakenStatue(); break;
				case "Serpent": statue = new GiantSnakeStatue(); break;
				case "HordeMinion": statue = new OrcStatue(); break;
				case "EnslavedGoblin": statue = new OrcStatue(); break; // Closest match
				case "Goblin": statue = new OrcStatue(); break; // Closest match
				case "Ettin": statue = new TitanStatue(); break;
				case "HillGiant": statue = new TitanStatue(); break;
				case "FireGiant": statue = new TitanStatue(); break;
				case "FrostGiant": statue = new TitanStatue(); break;
				case "StormGiant": statue = new TitanStatue(); break;
				case "MountainGiant": statue = new TitanStatue(); break;
				case "StoneGiant": statue = new TitanStatue(); break;
				case "CyclopeanWarrior": statue = new CyclopsStatue(); break;
				case "Minotaur": statue = new MinotaurStatue(MinotaurStatueType.AttackSouth); break;
				case "MinotaurCaptain": statue = new MinotaurStatue(MinotaurStatueType.AttackSouth); break;
				case "MinotaurScout": statue = new MinotaurStatue(MinotaurStatueType.AttackSouth); break;
				default: statue = null; break;
			}

			if (statue != null)
			{
				string formattedName = Regex.Replace(typeName, "([a-z])([A-Z])", "$1 $2");
				statue.Name = formattedName + " Statue";
				statue.Hue = Utility.RandomList(1154, 2101);
			}

			return statue;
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
	}
}
