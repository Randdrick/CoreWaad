/*
 * Wow Arbonne Ascent Development MMORPG Server
 * Copyright (C) 2007-2027 WAAD Team <https://arbonne.games-rpg.net/>
 *
 * From original Ascent MMORPG Server, 2005-2008, which doesn't exist anymore.
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 *
 */

using System.Collections.Generic;
using WaadShared;
using static DBCStores;

namespace WaadWorldServer;

// World-specific storage classes
public sealed class CreatureHeight
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("x")]
    public uint Skip { get; set; }
    
    [DbField("f")]
    public float Height { get; set; }
}

public sealed class CreatureInfo
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("s")]
    public string Name { get; set; } = string.Empty;
    
    [DbField("s")]
    public string SubName { get; set; } = string.Empty;
    
    [DbField("s")]
    public string NameAlt { get; set; } = string.Empty;
    
    [DbField("u")]
    public uint Flags { get; set; }
    
    [DbField("u")]
    public uint Type { get; set; }
    
    [DbField("u")]
    public uint Family { get; set; }
    
    [DbField("u")]
    public uint Rank { get; set; }
    
    [DbField("u")]
    public uint DisplayId { get; set; }
    
    [DbField("u")]
    public uint Civilian { get; set; }
    
    [DbField("u")]
    public uint Male { get; set; }
    
    [DbField("u")]
    public uint Female { get; set; }
    
    [DbField("u")]
    public uint Unk1 { get; set; }
    
    [DbField("u")]
    public uint Unk2 { get; set; }
    
    [DbField("f")]
    public float Scale { get; set; }
    
    [DbField("f")]
    public float Unk3 { get; set; }
    
    [DbField("c")]
    public byte GossipId { get; set; }
    
    [DbField("c")]
    public byte MinLevel { get; set; }
    
    // Computed properties used by LoadExtraCreatureProtoStuff
    public string LowercaseName { get; set; } = string.Empty;
    public object GossipScript { get; set; } = null;
}

public sealed class GameObjectInfo
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint Type { get; set; }
    
    [DbField("u")]
    public uint DisplayId { get; set; }
    
    [DbField("s")]
    public string Name { get; set; } = string.Empty;
    
    [DbField("u")]
    public uint IconName { get; set; }
    
    [DbField("u")]
    public uint CastBarCaption { get; set; }
    
    [DbField("u")]
    public uint Unk1 { get; set; }
    
    [DbField("u")]
    public uint Unk2 { get; set; }
    
    [DbField("u")]
    public uint Unk3 { get; set; }
    
    [DbField("u")]
    public uint Unk4 { get; set; }
    
    [DbField("u")]
    public uint Unk5 { get; set; }
    
    [DbField("u")]
    public uint Unk6 { get; set; }
    
    [DbField("u")]
    public uint Unk7 { get; set; }
    
    [DbField("u")]
    public uint Unk8 { get; set; }
    
    [DbField("u")]
    public uint Unk9 { get; set; }
    
    [DbField("u")]
    public uint Unk10 { get; set; }
    
    [DbField("u")]
    public uint Unk11 { get; set; }
    
    [DbField("u")]
    public uint Unk12 { get; set; }
    
    [DbField("u")]
    public uint Unk13 { get; set; }
    
    [DbField("u")]
    public uint Unk14 { get; set; }
    
    [DbField("u")]
    public uint Unk15 { get; set; }
    
    [DbField("u")]
    public uint Unk16 { get; set; }
    
    [DbField("u")]
    public uint Unk17 { get; set; }
    
    [DbField("u")]
    public uint Unk18 { get; set; }
    
    [DbField("f")]
    public float Scale { get; set; }
}

public sealed class CreatureProto
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint MinHealth { get; set; }
    
    [DbField("u")]
    public uint MaxHealth { get; set; }
    
    [DbField("u")]
    public uint MinMana { get; set; }
    
    [DbField("u")]
    public uint MaxMana { get; set; }
    
    [DbField("f")]
    public float Scale { get; set; }
    
    [DbField("u")]
    public uint MinDamage { get; set; }
    
    [DbField("u")]
    public uint MaxDamage { get; set; }
    
    [DbField("f")]
    public float AttackSpeed { get; set; }
    
    [DbField("f")]
    public float AttackRange { get; set; }
    
    [DbField("u")]
    public uint AttacksPerSecond { get; set; }
    
    [DbField("u")]
    public uint UnitFlags { get; set; }
    
    [DbField("u")]
    public uint DynamicFlags { get; set; }
    
    [DbField("u")]
    public uint ExtraFlags { get; set; }
    
    [DbField("u")]
    public uint CreatureTypeFlags { get; set; }
    
    [DbField("u")]
    public uint Rank { get; set; }
    
    [DbField("u")]
    public uint Mindmg { get; set; }
    
    [DbField("u")]
    public uint Maxdmg { get; set; }
    
    [DbField("u")]
    public uint Minrangedmg { get; set; }
    
    [DbField("u")]
    public uint Maxrangedmg { get; set; }
    
    [DbField("f")]
    public float CanModSpeed { get; set; }
    
    [DbField("s")]
    public string AuraString { get; set; } = string.Empty;
    
    [DbField("u")]
    public uint ModHealth { get; set; }
    
    [DbField("u")]
    public uint ModMana { get; set; }
    
    [DbField("f")]
    public float ModArmor { get; set; }
    
    [DbField("u")]
    public uint ModDamageDone { get; set; }
    
    [DbField("u")]
    public uint AttackType { get; set; }
    
    // World-specific fields
    public HashSet<uint> StartAuras { get; } = [];
    public List<AI_Spell> Spells { get; } = [];
    public bool CanFlee { get; set; }
    public bool CanRangedAttack { get; set; }
    public bool CanCallForHelp { get; set; }
    public float FleeHealth { get; set; }
    public uint FleeDuration { get; set; }
    public float CallForHelpHealth { get; set; }
}

public sealed class AreaTrigger
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("c")]
    public byte Type { get; set; }
    
    [DbField("u")]
    public uint RequiredLevel { get; set; }
    
    [DbField("u")]
    public uint RequiredClass { get; set; }
    
    [DbField("s")]
    public string ScriptName { get; set; } = string.Empty;
    
    [DbField("f")]
    public float X { get; set; }
    
    [DbField("f")]
    public float Y { get; set; }
    
    [DbField("f")]
    public float Z { get; set; }
    
    [DbField("f")]
    public float Orientation { get; set; }
    
    [DbField("u")]
    public uint MapId { get; set; }
}

public sealed class ItemPage
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("s")]
    public string Text { get; set; } = string.Empty;
    
    [DbField("u")]
    public uint NextPage { get; set; }
}

public sealed class Quest
{
    // Identification
    [DbField("u")]
    public uint Entry { get; set; }

    [DbField("u")]
    public uint Method { get; set; } = 2;  // 0, 1 ou 2

    [DbField("i")]
    public int MaxLevel { get; set; }

    [DbField("u")]
    public uint MinLevel { get; set; }

    [DbField("i")]
    public int QuestSort { get; set; }  // Négatif si sort, positif si zone

    [DbField("u")]
    public uint ZoneId { get; set; }

    [DbField("u")]
    public uint Type { get; set; }

    [DbField("u")]
    public uint RequiredPlayers { get; set; }

    // Réputation requise
    [DbField("u")]
    public uint RequiredRepFaction { get; set; }

    [DbField("u")]
    public uint RequiredRepValue { get; set; }

    // Enchaînement
    [DbField("u")]
    public uint NextQuestId { get; set; }

    [DbField("u")]
    public uint PrevQuestId { get; set; }

    // Récompenses
    [DbField("u")]
    public uint RewardMoney { get; set; }

    [DbField("u")]
    public uint RequiredMoney { get; set; }

    [DbField("u")]
    public uint RewardXP { get; set; }

    [DbField("u")]
    public uint RewardSpell { get; set; }

    [DbField("u")]
    public uint EffectOnPlayer { get; set; }

    [DbField("u")]
    public uint BonusHonor { get; set; }

    [DbField("u")]
    public uint RewardTitle { get; set; }

    [DbField("u")]
    public uint RewardTalents { get; set; }

    [DbField("u")]
    public uint RewardArenaPoints { get; set; }

    // Items récompenses (4 obligatoires)
    [DbField("u")]
    public uint RewardItem1 { get; set; }

    [DbField("u")]
    public uint RewardItemCount1 { get; set; }

    [DbField("u")]
    public uint RewardItem2 { get; set; }

    [DbField("u")]
    public uint RewardItemCount2 { get; set; }

    [DbField("u")]
    public uint RewardItem3 { get; set; }

    [DbField("u")]
    public uint RewardItemCount3 { get; set; }

    [DbField("u")]
    public uint RewardItem4 { get; set; }

    [DbField("u")]
    public uint RewardItemCount4 { get; set; }

    // Items récompenses au choix (6)
    [DbField("u")]
    public uint RewardChoiceItem1 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount1 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItem2 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount2 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItem3 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount3 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItem4 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount4 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItem5 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount5 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItem6 { get; set; }

    [DbField("u")]
    public uint RewardChoiceItemCount6 { get; set; }

    // Réputation récompense (5 factions)
    [DbField("u")]
    public uint RewardRepFaction1 { get; set; }

    [DbField("i")]
    public int RewardRepValue1 { get; set; }

    [DbField("u")]
    public uint RewardRepFaction2 { get; set; }

    [DbField("i")]
    public int RewardRepValue2 { get; set; }

    [DbField("u")]
    public uint RewardRepFaction3 { get; set; }

    [DbField("i")]
    public int RewardRepValue3 { get; set; }

    [DbField("u")]
    public uint RewardRepFaction4 { get; set; }

    [DbField("i")]
    public int RewardRepValue4 { get; set; }

    [DbField("u")]
    public uint RewardRepFaction5 { get; set; }

    [DbField("i")]
    public int RewardRepValue5 { get; set; }

    // Point de quête
    [DbField("u")]
    public uint PointMapId { get; set; }

    [DbField("f")]
    public float PointX { get; set; }

    [DbField("f")]
    public float PointY { get; set; }

    [DbField("u")]
    public uint PointOpt { get; set; }

    // Textes
    [DbField("s")]
    public string Title { get; set; } = string.Empty;

    [DbField("s")]
    public string Objectives { get; set; } = string.Empty;

    [DbField("s")]
    public string Details { get; set; } = string.Empty;

    [DbField("s")]
    public string EndText { get; set; } = string.Empty;

    [DbField("s")]
    public string CompletionText { get; set; } = string.Empty;

    // Textes des objectifs (4)
    [DbField("s")]
    public string ObjectiveText1 { get; set; } = string.Empty;

    [DbField("s")]
    public string ObjectiveText2 { get; set; } = string.Empty;

    [DbField("s")]
    public string ObjectiveText3 { get; set; } = string.Empty;

    [DbField("s")]
    public string ObjectiveText4 { get; set; } = string.Empty;

    // Objectifs - Mob/GO à tuer (4)
    [DbField("i")]
    public int RequiredMob1 { get; set; }

    [DbField("u")]
    public uint RequiredMobCount1 { get; set; }

    [DbField("i")]
    public int RequiredMob2 { get; set; }

    [DbField("u")]
    public uint RequiredMobCount2 { get; set; }

    [DbField("i")]
    public int RequiredMob3 { get; set; }

    [DbField("u")]
    public uint RequiredMobCount3 { get; set; }

    [DbField("i")]
    public int RequiredMob4 { get; set; }

    [DbField("u")]
    public uint RequiredMobCount4 { get; set; }

    // Items à collecter (6)
    [DbField("u")]
    public uint RequiredItem1 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount1 { get; set; }

    [DbField("u")]
    public uint RequiredItem2 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount2 { get; set; }

    [DbField("u")]
    public uint RequiredItem3 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount3 { get; set; }

    [DbField("u")]
    public uint RequiredItem4 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount4 { get; set; }

    [DbField("u")]
    public uint RequiredItem5 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount5 { get; set; }

    [DbField("u")]
    public uint RequiredItem6 { get; set; }

    [DbField("u")]
    public uint RequiredItemCount6 { get; set; }

    // Autres objectifs
    [DbField("u")]
    public uint RequiredKillPlayer { get; set; }

    [DbField("u")]
    public uint QuestFlags { get; set; }

    [DbField("u")]
    public uint SrcItem { get; set; }

    // Temps et répétabilité
    [DbField("u")]
    public uint TimeLimit { get; set; }  // en secondes

    [DbField("u")]
    public uint IsRepeatable { get; set; }  // 0=non, 1=oui, 2=quêtes quotidiennes

    // Sorts requis (4)
    [DbField("u")]
    public uint RequiredSpell1 { get; set; }

    [DbField("u")]
    public uint RequiredSpell2 { get; set; }

    [DbField("u")]
    public uint RequiredSpell3 { get; set; }

    [DbField("u")]
    public uint RequiredSpell4 { get; set; }

    // Types de mob requis (4)
    [DbField("u")]
    public uint RequiredMobType1 { get; set; }

    [DbField("u")]
    public uint RequiredMobType2 { get; set; }

    [DbField("u")]
    public uint RequiredMobType3 { get; set; }

    [DbField("u")]
    public uint RequiredMobType4 { get; set; }

    // Déclencheurs requis (4)
    [DbField("u")]
    public uint RequiredTrigger1 { get; set; }

    [DbField("u")]
    public uint RequiredTrigger2 { get; set; }

    [DbField("u")]
    public uint RequiredTrigger3 { get; set; }

    [DbField("u")]
    public uint RequiredTrigger4 { get; set; }

    // Compteurs
    [DbField("u")]
    public uint CountRequiredMob { get; set; }

    [DbField("u")]
    public uint CountRequiredTriggers { get; set; }

    // Items reçus pendant la quête (4)
    [DbField("u")]
    public uint RecItemDuringQuestId1 { get; set; }

    [DbField("u")]
    public uint RecItemDuringQuestId2 { get; set; }

    [DbField("u")]
    public uint RecItemDuringQuestId3 { get; set; }

    [DbField("u")]
    public uint RecItemDuringQuestId4 { get; set; }

    // Script associé
    public object PQuestScript { get; set; } = null;

    // Helper properties pour accéder aux tableaux
    public uint[] RewardItems => [RewardItem1, RewardItem2, RewardItem3, RewardItem4];
    public uint[] RewardItemCounts => [RewardItemCount1, RewardItemCount2, RewardItemCount3, RewardItemCount4];
    public uint[] RewardChoiceItems => [RewardChoiceItem1, RewardChoiceItem2, RewardChoiceItem3, RewardChoiceItem4, RewardChoiceItem5, RewardChoiceItem6];
    public uint[] RewardChoiceItemCounts => [RewardChoiceItemCount1, RewardChoiceItemCount2, RewardChoiceItemCount3, RewardChoiceItemCount4, RewardChoiceItemCount5, RewardChoiceItemCount6];
    public uint[] RewardRepFactions => [RewardRepFaction1, RewardRepFaction2, RewardRepFaction3, RewardRepFaction4, RewardRepFaction5];
    public int[] RewardRepValues => [RewardRepValue1, RewardRepValue2, RewardRepValue3, RewardRepValue4, RewardRepValue5];
    public string[] ObjectiveTexts => [ObjectiveText1, ObjectiveText2, ObjectiveText3, ObjectiveText4];
    public int[] RequiredMobs => [RequiredMob1, RequiredMob2, RequiredMob3, RequiredMob4];
    public uint[] RequiredMobCounts => [RequiredMobCount1, RequiredMobCount2, RequiredMobCount3, RequiredMobCount4];
    public uint[] RequiredItems => [RequiredItem1, RequiredItem2, RequiredItem3, RequiredItem4, RequiredItem5, RequiredItem6];
    public uint[] RequiredItemCounts => [RequiredItemCount1, RequiredItemCount2, RequiredItemCount3, RequiredItemCount4, RequiredItemCount5, RequiredItemCount6];
}

public sealed class GossipTextText
{
    public float Prob { get; set; }
    public string[] Text { get; set; } = new string[2];
    public uint Lang { get; set; }
    public uint[] Emote { get; set; } = new uint[6];
}

public sealed class GossipText
{
    [DbField("u")]
    public uint Entry { get; set; }

    public GossipTextText[] Texts { get; set; } = new GossipTextText[8];
}

public sealed class GraveyardTeleport
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("f")]
    public float X { get; set; }
    
    [DbField("f")]
    public float Y { get; set; }
    
    [DbField("f")]
    public float Z { get; set; }
    
    [DbField("f")]
    public float Orientation { get; set; }
    
    [DbField("u")]
    public uint MapId { get; set; }
    
    [DbField("u")]
    public uint ZoneId { get; set; }
    
    [DbField("x")]
    public uint Skip { get; set; }
}

public sealed class TeleportCoords
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("x")]
    public uint Skip { get; set; }
    
    [DbField("u")]
    public uint MapId { get; set; }
    
    [DbField("f")]
    public float X { get; set; }
    
    [DbField("f")]
    public float Y { get; set; }
    
    [DbField("f")]
    public float Z { get; set; }
    
    [DbField("x")]
    public uint Skip2 { get; set; }
}

public sealed class FishingZoneEntry
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint SkillRequired { get; set; }
    
    [DbField("u")]
    public uint MaxSkill { get; set; }
}

public sealed class ZoneGuardEntry
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint MapId { get; set; }
    
    [DbField("u")]
    public uint ZoneId { get; set; }
}

public sealed class AchievementReward
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint ItemId { get; set; }
    
    [DbField("u")]
    public uint Count { get; set; }
    
    [DbField("u")]
    public uint TitleId { get; set; }
}

public sealed class ProfessionDiscovery
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint SpellId { get; set; }
    
    [DbField("u")]
    public uint SkillValue { get; set; }
    
    [DbField("u")]
    public uint MinSkill { get; set; }
}

public sealed class RandomItemCreation
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint ItemId { get; set; }
    
    [DbField("u")]
    public uint Chance { get; set; }
    
    [DbField("u")]
    public uint MinCount { get; set; }
}

public sealed class RandomCardCreation
{
    [DbField("u")]
    public uint Entry { get; set; }
    
    [DbField("u")]
    public uint CardId1 { get; set; }
    
    [DbField("u")]
    public uint CardId2 { get; set; }
    
    [DbField("u")]
    public uint CardId3 { get; set; }
    
    [DbField("u")]
    public uint CardId4 { get; set; }
    
    [DbField("u")]
    public uint CardId5 { get; set; }
    
    [DbField("u")]
    public uint CardId6 { get; set; }
    
    [DbField("u")]
    public uint CardId7 { get; set; }
    
    [DbField("u")]
    public uint CardId8 { get; set; }
    
    [DbField("u")]
    public uint CardId9 { get; set; }
}

// MapInfo for World (different from Realm's MapInfo)
public sealed class WorldMapInfo
{
    [DbField("u")]
    public uint MapId { get; set; }
    
    [DbField("u")]
    public uint Directory { get; set; }
    
    [DbField("u")]
    public uint Pvp { get; set; }
    
    [DbField("u")]
    public uint InstanceType { get; set; }
    
    [DbField("f")]
    public float MinX { get; set; }
    
    [DbField("f")]
    public float MaxX { get; set; }
    
    [DbField("f")]
    public float MinY { get; set; }
    
    [DbField("s")]
    public string MapName { get; set; } = string.Empty;
    
    [DbField("u")]
    public uint AreaId { get; set; }
    
    [DbField("u")]
    public uint LinkedZoneId { get; set; }
    
    [DbField("u")]
    public uint TimeOfDay { get; set; }
    
    [DbField("f")]
    public float MaxY { get; set; }
    
    [DbField("u")]
    public uint GridX { get; set; }
    
    [DbField("u")]
    public uint GridY { get; set; }
    
    [DbField("u")]
    public uint CorpseMapId { get; set; }
    
    [DbField("u")]
    public uint CorpseX { get; set; }
    
    [DbField("u")]
    public uint CorpseY { get; set; }
}

// AI Spell structure
public sealed class AI_Spell
{
    public uint EntryId { get; set; }
    public AI_Agent Agent { get; set; }
    public ushort Event { get; set; }
    public uint ProcChance { get; set; }
    public uint ProcCount { get; set; }
    public SpellEntry Spell { get; set; }
    public uint SpellType { get; set; }
    public uint SpellTargetType { get; set; }
    public uint Cooldown { get; set; }
    public uint SpellHeroicMode { get; set; }
    public float FloatMisc1 { get; set; }
    public float Misc2 { get; set; }
    public uint MiscEvent1 { get; set; }
    public uint MiscEvent1_Val { get; set; }
    public uint MiscEvent1_MaxCount { get; set; }
    public uint MiscEvent2 { get; set; }
    public uint MiscEvent2_Val { get; set; }
    public uint MiscEvent2_MaxCount { get; set; }
    public uint MiscEvent3 { get; set; }
    public uint MiscEvent3_Val { get; set; }
    public uint MiscEvent3_MaxCount { get; set; }
    public uint AutocastType { get; set; }
    public bool CustomPointer { get; set; }
    public uint CooldownTime { get; set; }
    public uint ProcCounter { get; set; }
    public float MinRange { get; set; }
    public float MaxRange { get; set; }
}
