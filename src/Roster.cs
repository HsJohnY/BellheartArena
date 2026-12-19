using System;
using UnityEngine;

namespace BellheartArena
{
    // 坐标是原场景战斗范围附近的落点，使用游戏自带的门口找地面逻辑。
    internal sealed class Duel
    {
        internal readonly string Name, Room, Target;
        internal readonly Vector2 Point;
        internal readonly Action<PlayerData> Setup;
        internal readonly Func<PlayerData, bool> Won;
        internal readonly int Act;
        internal string Key => Room + "/" + Target;

        Duel(int act, string name, string room, float x, float y, string target,
             Action<PlayerData> setup, Func<PlayerData, bool> won = null)
        {
            Act = act; Name = name; Room = room; Target = target;
            Point = new Vector2(x, y); Setup = setup; Won = won;
        }

        internal void Prepare(PlayerData p)
        {
            p.permadeathMode = default;
            p.blackThreadWorld = Act == 3;
            p.act3_wokeUp = p.act3_enclaveWakeSceneCompleted = true;
            p.disablePause = p.disableInventory = p.isInvincible = false;
            p.disableSaveQuit = true;
            p.SeenBindPrompt = true;
            p.atBench = false;
            p.hasDash = p.hasWalljump = p.hasBrolly = p.hasHarpoonDash = p.hasDoubleJump = true;
            p.hasNeedolin = p.hasSuperJump = true;
            p.IsSilkSpoolBroken = false;
            p.HeroCorpseScene = "";
            p.healthBlue = 0;
            p.ResetTempRespawn();
            p.QuestCompletionData = new QuestCompletionData();
            string quest = Target switch
            {
                "Bone Flyer Giant" when Room == "Bone_East_08" => "Beastfly Hunt",
                "Slab Fly Broodmother" => "Broodmother Hunt",
                "Song Knight" => "Song Knight",
                "Abyss Mass" => "Steel Sentinel Pt2",
                "Pinstress Boss" => "Pinstress Battle",
                "Garmond Black Threaded Fighter" => "Garmond Black Threaded",
                "Tormented Trobbio" => "Tormented Trobbio",
                "Bone Hunter Trapper" => "Ant Trapper",
                "Mapper Spar NPC" => "Shakra Final Quest",
                "Bay Gull Huge" => "Giant Gull Hunt",
                "Blue Angel" => "Bay Linecaster",
                "Bay Pirate Boss" when Room == "Bay_Treasure_Island" => "Bay Final Treasure Final",
                "Blue Assistant" => "Extractor Blue",
                "Skull King" => "Skull King",
                _ => null
            };
            if (quest != null) p.QuestCompletionData.SetData(quest, QuestCompletionData.Accepted);
            if (Room == "Peak_07") p.QuestCompletionData.SetData("Pinstress Battle Pre", QuestCompletionData.Completed);
            p.slab_cloak_battle_completed = true;
            Setup(p);
        }

        internal static readonly Duel[] All = {
            new(1, "苔藓之母", "Tut_03", 47, 20, "Mossbone Mother",
                p =>
                {
                    p.completedTutorial = false;
                    p.defeatedMossMother = false;
                    p.encounteredMossMother = true;
                },
                p => p.defeatedMossMother),
            new(1, "钟道兽", "Bone_05", 88, 7, "Bone Beast",
                p =>
                {
                    p.defeatedBellBeast = false;
                    p.encounteredBellBeast = true;
                },
                p => p.defeatedBellBeast),
            new(1, "蕾丝 · 深坞", "Bone_East_12", 84, 10, "Lace Boss1",
                p =>
                {
                    // 深坞还会在到过圣堡或在另一条路线遇见蕾丝后关闭整个 Boss Scene。
                    p.visitedCitadel = p.encounteredLace1Grotto = false;
                    p.defeatedLace1 = p.laceLeftDocks = false;
                    p.encounteredLace1 = true;
                },
                p => p.defeatedLace1),
            new(1, "第四圣咏团", "Bone_East_08", 76, 12, "SG_head",
                p =>
                {
                    p.defeatedSongGolem = p.destroyedSongGolemRock = false;
                    p.encounteredSongGolem = true;
                },
                p => p.defeatedSongGolem),
            new(1, "荒沼翼主", "Greymoor_08", 30, 8, "Vampire Gnat",
                p =>
                {
                    p.defeatedVampireGnatBoss = false;
                    p.allowVampireGnatInAltLoc = p.visitedCitadel = p.visitedBellhart = p.encounteredVampireGnatBoss = true;
                },
                p => p.defeatedVampireGnatBoss),
            new(1, "颅骨暴君 · 髓骨洞窟", "Bone_15", 85, 19, "Skull King",
                p =>
                {
                    p.skullKingAwake = true;
                    p.skullKingWillInvade = p.skullKingInvaded = p.skullKingKilled = p.skullKingDefeated = p.skullKingDefeatedBlackThreaded = false;
                },
                p => p.skullKingDefeated),
            new(1, "颅骨暴君 · 骸底镇", "Bonetown", 262, 10, "Skull King",
                p =>
                {
                    p.churchKeeperIntro = p.visitedBoneBottom = p.seenBonetownDestroyed = p.skullKingInvaded = p.skullKingDefeated = true;
                    p.skullKingWillInvade = p.skullKingKilled = p.skullKingDefeatedBlackThreaded = p.DefeatedBonetownBoss = false;
                },
                p => p.skullKingKilled),
            new(1, "残暴的兽蝇 · 野兽教堂", "Ant_19", 55, 36, "Bone Flyer Giant",
                p => p.defeatedBoneFlyerGiant = false,
                p => p.defeatedBoneFlyerGiant),
            new(1, "碎裂者长姊", "Shellwood_18", 37, 12, "Splinter Queen",
                p =>
                {
                    p.defeatedSplinterQueen = false;
                    p.encounteredSplinterQueen = true;
                },
                p => p.defeatedSplinterQueen),
            new(1, "黑寡妇", "Belltown_Shrine", 60, 12, "Spinner Boss",
                p =>
                {
                    p.spinnerDefeated = p.SpinnerDefeatedTimePassed = p.bellShrineBellhart = false;
                    p.encounteredSpinner = true;
                },
                p => p.spinnerDefeated),
            new(1, "巨型螺蝇", "Coral_11", 50, 17, "Driller",
                p =>
                {
                    p.defeatedCoralDrillers = p.defeatedCoralDrillerSolo = p.coralDrillerSoloReady = false;
                    p.encounteredCoralDrillers = true;
                },
                p => p.defeatedCoralDrillers),
            new(1, "末代裁决者", "Coral_Judge_Arena", 24, 30, "Last Judge",
                p =>
                {
                    p.defeatedLastJudge = false;
                    p.encounteredLastJudge = true;
                },
                p => p.defeatedLastJudge),
            new(1, "幽影", "Organ_01", 74, 109, "Phantom",
                p =>
                {
                    p.defeatedPhantom = p.hasParry = false;
                },
                p => p.defeatedPhantom),
            new(1, "苔藓之母 · 双生", "Weave_03", 15, 23, "Mossbone Mother",
                p =>
                {
                    p.wokeLiftWeaver = false;
                    p.defeatedMossMother = true;
                }),
            // 重战时左侧闸门已经关闭。落在门内的固定地面，避开活动地板与先出场的监工。
            new(2, "监工兄弟 · 西格尼斯与格隆", "Dock_09", 27.5f, 9, "Dock Guard",
                p =>
                {
                    p.defeatedDockForemen = false;
                    p.encounteredDockForemen = true;
                },
                p => p.defeatedDockForemen),
            new(2, "残暴的兽蝇 · 远野", "Bone_East_08", 74, 10, "Bone Flyer Giant",
                p =>
                {
                    p.defeatedSongGolem = p.destroyedSongGolemRock = p.defeatedBoneFlyerGiant = true;
                    p.defeatedBoneFlyerGiantGolemScene = false;
                },
                p => p.defeatedBoneFlyerGiantGolemScene),
            new(2, "狂暴的螺蝇", "Coral_27", 12, 37, "Coral Conch Driller Giant Solo",
                p =>
                {
                    p.defeatedCoralDrillers = p.coralDrillerSoloReady = p.encounteredCoralDrillerSolo = true;
                    p.defeatedCoralDrillerSolo = false;
                },
                p => p.defeatedCoralDrillerSolo),
            new(2, "伏特维姆", "Coral_29", 172.2f, 27, "Zap Core Enemy",
                p => p.defeatedZapCoreEnemy = false,
                p => p.defeatedZapCoreEnemy),
            new(2, "失格大厨卢戈利", "Dust_Chef", 38, 54, "Roachkeeper Chef (1)",
                p => p.defeatedRoachkeeperChef = p.gotPickledRoachEgg = p.roachkeeperChefCorpsePrepared = false,
                p => p.defeatedRoachkeeperChef),
            new(2, "机枢舞者", "Cog_Dancers", 30, 9, "Dancer",
                p =>
                {
                    p.defeatedCogworkDancers = p.UnlockedMelodyLift = false;
                    p.encounteredCogworkDancers = true;
                },
                p => p.defeatedCogworkDancers),
            new(2, "特罗比奥", "Library_13", 64, 19, "Trobbio",
                p =>
                {
                    p.defeatedTrobbio = p.trobbioCleanedUp = false;
                    p.encounteredTrobbio = true;
                },
                p => p.defeatedTrobbio),
            new(2, "加蒙德与扎扎", "Library_09", 68, 19, "Garmond Fighter",
                p =>
                {
                    p.garmondInLibrary = p.metGarmond = true;
                    p.garmondInEnclave = p.garmondWillAidInForumBattle = p.garmondLibraryDefeatedHornet = p.garmondLibraryOffered = p.garmondLibrarySeen = false;
                },
                p => p.garmondWillAidInForumBattle),
            new(2, "沙克拉", "Greymoor_08", 37, 8, "Mapper Spar NPC",
                p =>
                {
                    p.defeatedVampireGnatBoss = p.metMapper = true;
                    p.mapperAway = p.mapperSparIntro = false;
                    p.QuestCompletionData.SetData("Shakra Final Quest", QuestCompletionData.Completed);
                }),
            new(2, "失缚怨魂", "Ward_02", 43, 10, "Conductor Boss",
                p =>
                {
                    p.wardBossDefeated = false;
                    p.wardBossHatchOpened = p.collectedWardBossKey = p.wardBossEncountered = true;
                },
                p => p.wardBossDefeated),
            new(2, "育母", "Slab_16b", 53, 9, "Slab Fly Broodmother",
                p => p.defeatedBroodMother = p.broodMotherEyeCollected = p.tinyBroodMotherAppeared = false,
                p => p.defeatedBroodMother),
            new(2, "原初罪者", "Slab_10b", 34, 12, "First Weaver",
                p =>
                {
                    p.defeatedFirstWeaver = p.hasSilkBomb = false;
                    p.encounteredFirstWeaver = true;
                },
                p => p.defeatedFirstWeaver),
            new(2, "伟大的格洛", "Shadow_18", 54, 14, "Swamp Shaman",
                p =>
                {
                    p.DefeatedSwampShaman = false;
                    p.metSwampMuckmen = true;
                },
                p => p.DefeatedSwampShaman),
            new(2, "炽焰之父", "Belltown_08", 65, 14, "Wisp Pyre Effigy",
                p => p.defeatedWispPyreEffigy = false,
                p => p.defeatedWispPyreEffigy),
            new(2, "次席戍卫", "Hang_17b", 36, 8, "Song Knight",
                p =>
                {
                    p.wokeSongChevalier = p.songChevalierQuestReady = p.encounteredSongChevalierBoss = true;
                    p.songChevalierEncounters = 6;
                    p.defeatedSongChevalierBoss = p.songChevalierEncounterCooldown = false;
                },
                p => p.defeatedSongChevalierBoss),
            new(2, "蒙召救主", "Bone_Steel_Servant", 31, 9, "Abyss Mass",
                p =>
                {
                    p.EncounteredSummonedSaviour = true;
                    p.QuestCompletionData.SetData("Steel Sentinel", QuestCompletionData.Completed);
                }),
            new(2, "蕾丝 · 摇篮", "Song_Tower_01", 65, 103, "Lace Boss2 New",
                p =>
                {
                    // 已可返程的升降机会直接开放交互，跳过重战开场，蕾丝会一直等待开战。
                    p.MelodyLiftCanReturn = false;
                    p.defeatedLaceTower = p.laceTowerDoorOpened = p.laceCorpseAddedEffects = false;
                    p.laceCorpsePosX = 0;
                    p.encounteredLaceTower = true;
                },
                p => p.defeatedLaceTower),
            new(2, "崇高圣母灵丝", "Cradle_03", 33, 137, "Silk Boss",
                p =>
                {
                    p.encounteredSilk = true;
                    p.soulSnareReady = false;
                }),
            new(3, "噬钟者", "Bellway_Centipede_Arena", 127, 13, "Centipede",
                p =>
                {
                    p.bellCentipedeAppeared = true;
                    p.UnlockedFastTravelTeleport = false;
                },
                p => p.UnlockedFastTravelTeleport),
            new(3, "鸦虫教父", "Room_CrowCourt_02", 34, 27, "Crawfather",
                p =>
                {
                    p.defeatedCrowCourt = false;
                    p.PickedUpCrowMemento = true;
                    p.encounteredCrowCourt = true;
                },
                p => p.defeatedCrowCourt),
            new(3, "被放逐的格尔", "Bone_East_18b", 175, 11, "Bone Hunter Trapper",
                p =>
                {
                    p.defeatedAntTrapper = false;
                    p.encounteredAntTrapper = true;
                },
                p => p.defeatedAntTrapper),
            new(3, "失心加蒙德", "Coral_33", 38, 66, "Garmond Black Threaded Fighter",
                p =>
                {
                    p.garmondBlackThreadDefeated = false;
                    p.garmondFinalQuestReady = true;
                },
                p => p.garmondBlackThreadDefeated),
            new(3, "针姬", "Peak_07", 32, 92, "Pinstress Boss",
                p =>
                {
                    p.PinstressPeakBattleAccepted = p.PinstressPeakQuestOffered = p.PinstressPeakBattleOffered = p.visitedIceCore = true;
                }),
            new(3, "生质异化的赞戈", "Crawl_10", 30, 12, "Blue Assistant",
                p =>
                {
                    p.BlueAssistantCorpseFound = p.BlueAssistantEnemyEncountered = true;
                    p.BlueAssistantBloodCount = 4;
                }),
            new(3, "圣所守卫者赛斯", "Shellwood_22", 112, 11, "Seth",
                p =>
                {
                    p.defeatedSeth = p.sethLeftShellwood = p.sethRevived = false;
                    p.sethConvo = 0;
                    p.encounteredSeth = true;
                },
                p => p.defeatedSeth),
            new(3, "痛苦的特罗比奥", "Library_13", 65, 19, "Tormented Trobbio",
                p =>
                {
                    p.defeatedTrobbio = p.trobbioCleanedUp = p.tormentedTrobbioLurking = p.encounteredTormentedTrobbio = true;
                    p.defeatedTormentedTrobbio = false;
                },
                p => p.defeatedTormentedTrobbio),
            new(3, "边陲守望者", "Coral_39", 151, 11, "Coral Warrior Grey",
                p =>
                {
                    p.wokeGreyWarrior = true;
                    p.defeatedGreyWarrior = false;
                },
                p => p.defeatedGreyWarrior),
            new(3, "苍白苜鹿", "Clover_19", 21, 15, "Cloverstag White Boss",
                p =>
                {
                    p.defeatedWhiteCloverstag = false;
                    p.encounteredWhiteCloverstag = p.encounteredWhiteCloverstagMid = true;
                },
                p => p.defeatedWhiteCloverstag),
            new(3, "三叶草舞者", "Clover_10", 92, 41, "Dancer",
                p =>
                {
                    p.defeatedCloverDancers = p.cloverDancerRegrowth = false;
                    p.encounteredCloverDancers = p.summonedLakeOrbs = true;
                },
                p => p.defeatedCloverDancers),
            new(3, "斯卡尔歌后卡梅莉塔", "Memory_Ant_Queen", 140, 23, "Hunter Queen Boss",
                p => p.defeatedAntQueen = p.defeatedAntQueenAfterRedMemory = false,
                p => p.defeatedAntQueen),
            new(3, "壳王卡汗", "Memory_Coral_Tower", 50.02f, 554, "Coral King",
                p =>
                {
                    p.defeatedCoralKing = p.CollectedHeartCoral = false;
                    p.encounteredCoralKing = true;
                },
                p => p.defeatedCoralKing),
            new(3, "尼莱斯", "Shellwood_11b_Memory", 16, 114, "Flower Queen Boss",
                p =>
                {
                    p.defeatedFlowerQueen = p.flowerQueenHeartAppeared = false;
                    p.encounteredFlowerQueen = true;
                },
                p => p.defeatedFlowerQueen),
            new(3, "失心蕾丝", "Abyss_Cocoon", 29, 10, "Lost Lace Boss",
                p => p.EncounteredLostLace = p.CompletedRedMemory = true),
            new(4, "蓝血船长 · 袭镇", "Bay_01", 136, 14, "Bay Pirate Boss",
                p =>
                {
                    p.UnlockedBaySubmersible = p.completedMemory_seafarer = p.BayTownAssaultIsActive = true;
                    p.defeatedBayTownAssault = p.bayPirateBossFinalEncountered = false;
                    p.bayPirateBossDefeated_posX = 0;
                },
                p => p.defeatedBayTownAssault),
            new(4, "恐怖之爪 · 海渊", "Bay_Cave_11", 153, 55, "Bay Pirate Hulk Kelp Variant",
                p =>
                {
                    p.defeatedKelpPirateCrew = false;
                    p.encounteredKelpPirateCrew = true;
                },
                p => p.defeatedKelpPirateCrew),
            new(4, "贪食者阿伯沙姆", "Bay_Island_Pillars", 100.21f, 177, "Bay Gull Huge",
                p =>
                {
                    p.bayHugeGullChasedFromTavern = true;
                    p.defeatedBayGull = false;
                },
                p => p.defeatedBayGull),
            new(4, "生质迪娅", "Bay_Cave_10", 27.71f, 13, "Blue Angel",
                p =>
                {
                    p.defeatedBlueAngel = false;
                    p.encounteredBlueAngel = true;
                    p.LinecasterToolState = 2;
                },
                p => p.defeatedBlueAngel),
            new(4, "生质拉克斯", "Bay_Island_Basement", 293.87f, 13, "Head",
                p =>
                {
                    p.BaySubmersibleDidFirstTravel = false;
                    p.blueWhale_encountered = true;
                }),
            new(4, "蓝血船长 · 决战", "Bay_Treasure_Island", 281, 61, "Bay Pirate Boss",
                p =>
                {
                    p.defeatedBayTownAssault = p.completedMemory_seafarer = p.bayPirateBossFinalEncountered = true;
                    p.upgradedSeafarerCrest = false;
                    p.bayPirateBossDefeated_posX = 0;
                },
                p => p.bayPirateBossDefeated_posX > 0),
            new(4, "恐怖之爪 · 堡垒", "Bay_Fort_08", 52, 9, "Bay Pirate Hulk",
                p => p.bayFort08_battleCompleted = false,
                p => p.bayFort08_battleCompleted)
        };
    }
}
