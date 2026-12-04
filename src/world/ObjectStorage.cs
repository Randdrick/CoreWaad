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

using System;
using System.Collections.Generic;
using WaadShared;
using WaadShared.Config;
using WaadShared.Database;

using static DBCStores;
using static WaadShared.LogonCommHandler;


namespace WaadWorldServer;

/// <summary>
/// Table formats converted to strings
/// b = bool
/// c = uint8
/// h = uint16
/// u = uint32
/// i = int32
/// f = float
/// s = string
/// x = skip
/// </summary>
public static class WorldTableFormats
{
    public const string ItemPrototypeFormat = "uuuussssuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuffffffuuuuuuuuufuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuusuuuuuuuuuuuuuuuuuuuuuuuuiuuuu";
    public const string CreatureHeightFormat = "uxf";
    public const string CreatureNameFormat = "usssuuuuuuuuuuffcc";
    public const string GameObjectNameFormat = "uuusuuuuuuuuuuuuuuuuuuuuuuuuf";
    public const string CreatureProtoFormat = "uuuuuuufuuuffuffuuuuuuuuuuuuffsuuuufffuu";
    public const string AreaTriggerFormat = "ucuusffffuu";
    public const string ItemPageFormat = "usu";
    public const string NpcTextFormat = "ufssuuuuuuufssuuuuuuufssuuuuuuufssuuuuuuufssuuuuuuufssuuuuuuufssuuuuuuufssuuuuuuu";
    public const string QuestFormat = "uuuuuuuuuuuuuuuuuuuusssssssssssuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu";
    public const string SpellExtraFormat = "uuuu";
    public const string GraveyardFormat = "uffffuuuux";
    public const string TeleportCoordFormat = "uxufffx";
    public const string PvPAreaFormat = "ush";
    public const string FishingFormat = "uuu";
    public const string WorldMapInfoFormat = "uuuuufffusuuuuuuuufuuu";
    public const string ZoneGuardsFormat = "uuu";
    public const string AchievementRewardFormat = "uuuu";
    public const string ProfessionDiscoveryFormat = "uuuu";
    public const string RandomItemCreationFormat = "uuuu";
    public const string RandomCardCreationFormat = "uuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuuu";
}

// World-specific storage classes are defined in Structures.cs

public enum AI_Agent : ushort
{
    AGENT_NONE = 0,
    AGENT_MELEE = 1,
    AGENT_RANGED = 2,
    AGENT_SPELL = 3,
    AGENT_FLEE = 4,
    AGENT_CALLFORHELP = 5,
    AGENT_FOLLOW = 6
}

public enum AUTOCAST_EVENT : uint
{
    AUTOCAST_EVENT_NONE = 0,
    AUTOCAST_EVENT_ATTACK = 1,
    AUTOCAST_EVENT_HIT = 2,
    AUTOCAST_EVENT_CRITICAL_HIT = 3,
    AUTOCAST_EVENT_MISS = 4
}

// Spell Schools
public enum SpellSchool
{
    SCHOOL_NORMAL = 0,
    SCHOOL_HOLY = 1,
    SCHOOL_FIRE = 2,
    SCHOOL_NATURE = 3,
    SCHOOL_FROST = 4,
    SCHOOL_SHADOW = 5,
    SCHOOL_ARCANE = 6
}

// Spell Effects - A corrected list of spell effects must be created in SpellEffects.cs
public enum SpellEffects
{
    SPELL_EFFECT_LEARN_SPELL = 0
    // Add more as needed
}

// Script Manager for handling gossip scripts
public static class ScriptMgr
{
    private static object _defaultGossipScript;

    public static object GetDefaultGossipScript()
    {
        // Create a default gossip script instance
        _defaultGossipScript ??= new object(); // Placeholder - actual implementation would be more specific
        return _defaultGossipScript;
    }

    public static void SetDefaultGossipScript(object script)
    {
        _defaultGossipScript = script;
    }
}

// Global Storage declarations
public static class WorldStorage
{
    // Main storage instances
    public static readonly SQLStorage<ItemPrototype, ArrayStorageContainer<ItemPrototype>> ItemPrototypeStorage = new();
    public static readonly SQLStorage<CreatureHeight, HashMapStorageContainer<CreatureHeight>> CreatureHeightStorage = new();
    public static readonly SQLStorage<CreatureInfo, HashMapStorageContainer<CreatureInfo>> CreatureNameStorage = new();
    public static readonly SQLStorage<GameObjectInfo, HashMapStorageContainer<GameObjectInfo>> GameObjectNameStorage = new();
    public static readonly SQLStorage<CreatureProto, HashMapStorageContainer<CreatureProto>> CreatureProtoStorage = new();
    public static readonly SQLStorage<AreaTrigger, HashMapStorageContainer<AreaTrigger>> AreaTriggerStorage = new();
    public static readonly SQLStorage<ItemPage, HashMapStorageContainer<ItemPage>> ItemPageStorage = new();
    public static readonly SQLStorage<Quest, HashMapStorageContainer<Quest>> QuestStorage = new();
    public static readonly SQLStorage<GossipText, HashMapStorageContainer<GossipText>> NpcTextStorage = new();
    public static readonly SQLStorage<GraveyardTeleport, HashMapStorageContainer<GraveyardTeleport>> GraveyardStorage = new();
    public static readonly SQLStorage<TeleportCoords, HashMapStorageContainer<TeleportCoords>> TeleportCoordStorage = new();
    public static readonly SQLStorage<FishingZoneEntry, HashMapStorageContainer<FishingZoneEntry>> FishingZoneStorage = new();
    public static readonly SQLStorage<WorldMapInfo, ArrayStorageContainer<WorldMapInfo>> WorldMapInfoStorage = new();
    public static readonly SQLStorage<ZoneGuardEntry, HashMapStorageContainer<ZoneGuardEntry>> ZoneGuardStorage = new();
    public static readonly SQLStorage<AchievementReward, HashMapStorageContainer<AchievementReward>> AchievementRewardStorage = new();
    public static readonly SQLStorage<ProfessionDiscovery, HashMapStorageContainer<ProfessionDiscovery>> ProfessionDiscoveryStorage = new();
    public static readonly SQLStorage<RandomItemCreation, HashMapStorageContainer<RandomItemCreation>> RandomItemCreationStorage = new();
    public static readonly SQLStorage<RandomCardCreation, HashMapStorageContainer<RandomCardCreation>> RandomCardCreationStorage = new();

    // Extra map tables
    public static readonly HashSet<string> ExtraMapCreatureTables = [];
    public static readonly HashSet<string> ExtraMapGameObjectTables = [];
    public static readonly List<KeyValuePair<string, string>> AdditionalTables = [];

    // Item sets mapping
    public static readonly Dictionary<uint, List<ItemPrototype>> ItemSets = [];
}

// ObjectMgr extension methods for storage loading
public static partial class ObjectMgrExtensions
{
    public static void LoadExtraCreatureProtoStuff(this ObjectMgr objMgr)
    {
        // Process CreatureProtoStorage
        var protoItr = WorldStorage.CreatureProtoStorage.MakeIterator();
        while (!protoItr.AtEnd())
        {
            CreatureProto cn = protoItr.Get();
            
            // Parse aura_string and populate start_auras
            if (!string.IsNullOrEmpty(cn.AuraString))
            {
                string[] aurs = cn.AuraString.Split(' ');
                foreach (string aur in aurs)
                {
                    if (uint.TryParse(aur, out uint id) && id != 0)
                        cn.StartAuras.Add(id);
                }
            }

            // Set defaults
            if (cn.MinHealth == 0) cn.MinHealth = 1;
            if (cn.MaxHealth == 0) cn.MaxHealth = 1;
            if (cn.AttackType > (uint)SpellSchool.SCHOOL_ARCANE)
                cn.AttackType = (uint)SpellSchool.SCHOOL_NORMAL;

            cn.CanFlee = false;
            cn.CanRangedAttack = false;
            cn.CanCallForHelp = false;
            cn.FleeHealth = 0.0f;
            cn.FleeDuration = 0;

            if (!protoItr.Inc())
                break;
        }
        // Iterator cleanup is handled by the GC.

        // Process CreatureNameStorage
        var nameItr = WorldStorage.CreatureNameStorage.MakeIterator();
        while (!nameItr.AtEnd())
        {
            CreatureInfo ci = nameItr.Get();
            
            // Create lowercase name
            ci.LowercaseName = ci.Name?.ToLowerInvariant() ?? string.Empty;
            
            // Set default gossip script
            ci.GossipScript = ScriptMgr.GetDefaultGossipScript();

            if (!nameItr.Inc())
                break;
        }
        // Iterator cleanup is handled by the GC.

        // Process QuestStorage
        var questItr = WorldStorage.QuestStorage.MakeIterator();
        while (!questItr.AtEnd())
        {
            Quest qst = questItr.Get();
            qst.PQuestScript = null;

            if (!questItr.Inc())
                break;
        }

        // Load AI Agents
        LoadAIAgents();
    }

    public static void LoadExtraItemStuff(this ObjectMgr objMgr)
    {
        // Load item pet food
        Dictionary<uint, uint> foodItems = [];
        QueryResult result = WorldDatabaseManager.GetWorldDatabase()?.Query("SELECT * FROM itempetfood ORDER BY entry");
        if (result != null)
        {
            while (result.NextRow())
            {
                uint entry = Convert.ToUInt32(result.GetValue(0));
                uint foodType = Convert.ToUInt32(result.GetValue(1));
                foodItems[entry] = foodType;
            }
        }

        // Process ItemPrototypeStorage
        var itr = WorldStorage.ItemPrototypeStorage.MakeIterator();
        while (!itr.AtEnd())
        {
            ItemPrototype pItemPrototype = itr.Get();
            
            // Group items by ItemSet
            if (pItemPrototype.ItemSet > 0)
            {
                if (!WorldStorage.ItemSets.TryGetValue(pItemPrototype.ItemSet, out List<ItemPrototype> list))
                {
                    list = [];
                    WorldStorage.ItemSets[pItemPrototype.ItemSet] = list;
                }
                list.Add(pItemPrototype);
            }

            // Create lowercase name
            pItemPrototype.LowercaseName = pItemPrototype.Name?.ToLowerInvariant() ?? string.Empty;

            // Load item_pet_food_type from extra table
            if (foodItems.TryGetValue(pItemPrototype.ItemId, out uint ft))
                pItemPrototype.FoodType = ft;

            pItemPrototype.GossipScript = null;

            // Set forced pet entries
            pItemPrototype.ForcedPetId = GetForcedPetId(pItemPrototype.ItemId);

            pItemPrototype.ExtendedCost = default;

            if (!itr.Inc())
                break;
        }
        foodItems.Clear();

        // Load extended cost data
        result = WorldDatabaseManager.GetWorldDatabase()?.Query("SELECT * FROM items_extendedcost");
        if (result != null)
        {
            while (result.NextRow())
            {
                uint itemId = Convert.ToUInt32(result.GetValue(0));
                uint ecId = Convert.ToUInt32(result.GetValue(1));
                
                ItemExtendedCostEntry ec = DbcItemExtendedCost.LookupEntryForced(ecId);
                if (ec.Equals(default(ItemExtendedCostEntry)))
                {
                    CLog.Warning("[ObjectStorage]",$"Extended cost for item {itemId} references nonexistant EC {ecId}");
                    continue;
                }

                ItemPrototype pItemPrototype = WorldStorage.ItemPrototypeStorage.LookupEntry(itemId);
                if (pItemPrototype == null)
                {
                    CLog.Warning("[ObjectStorage]",$"Extended cost for item {itemId} references nonexistant item");
                    continue;
                }

                pItemPrototype.ExtendedCost = ec;
            }
        }
    }

    private static int GetForcedPetId(uint itemId)
    {
        switch (itemId)
        {
            // Felguard
            case 28071: // Grimoire of Anguish (Rank 1)
            case 28072: // Grimoire of Anguish (Rank 2)
            case 28073: // Grimoire of Anguish (Rank 3)
            case 25469: // Grimoire of Avoidance
            case 23734: // Grimoire of Cleave (Rank 1)
            case 23745: // Grimoire of Cleave (Rank 2)
            case 23755: // Grimoire of Cleave (Rank 3)
            case 25900: // Grimoire of Demonic Frenzy
            case 23711: // Grimoire of Intercept (Rank 1)
            case 23730: // Grimoire of Intercept (Rank 2)
            case 23731: // Grimoire of Intercept (Rank 3)
                return 17252;

            // Imp
            case 16321: // Grimoire of Blood Pact (Rank 1)
            case 16322: // Grimoire of Blood Pact (Rank 2)
            case 16323: // Grimoire of Blood Pact (Rank 3)
            case 16324: // Grimoire of Blood Pact (Rank 4)
            case 16325: // Grimoire of Blood Pact (Rank 5)
            case 22180: // Grimoire of Blood Pact (Rank 6)
            case 16326: // Grimoire of Fire Shield (Rank 1)
            case 16327: // Grimoire of Fire Shield (Rank 2)
            case 16328: // Grimoire of Fire Shield (Rank 3)
            case 16329: // Grimoire of Fire Shield (Rank 4)
            case 16330: // Grimoire of Fire Shield (Rank 5)
            case 22181: // Grimoire of Fire Shield (Rank 6)
            case 16302: // Grimoire of Firebolt (Rank 2)
            case 16316: // Grimoire of Firebolt (Rank 3)
            case 16317: // Grimoire of Firebolt (Rank 4)
            case 16318: // Grimoire of Firebolt (Rank 5)
            case 16319: // Grimoire of Firebolt (Rank 6)
            case 16320: // Grimoire of Firebolt (Rank 7)
            case 22179: // Grimoire of Firebolt (Rank 8)
            case 16331: // Grimoire of Phase Shift
                return 416; // _DIABLOTIN_

            // Voidwalker
            case 16357: // Grimoire of Consume Shadows (Rank 1)
            case 16358: // Grimoire of Consume Shadows (Rank 2)
            case 16359: // Grimoire of Consume Shadows (Rank 3)
            case 16360: // Grimoire of Consume Shadows (Rank 4)
            case 16361: // Grimoire of Consume Shadows (Rank 5)
            case 16362: // Grimoire of Consume Shadows (Rank 6)
            case 22184: // Grimoire of Consume Shadows (Rank 7)
            case 16351: // Grimoire of Sacrifice (Rank 1)
            case 16352: // Grimoire of Sacrifice (Rank 2)
            case 16353: // Grimoire of Sacrifice (Rank 3)
            case 16354: // Grimoire of Sacrifice (Rank 4)
            case 16355: // Grimoire of Sacrifice (Rank 5)
            case 16356: // Grimoire of Sacrifice (Rank 6)
            case 22185: // Grimoire of Sacrifice (Rank 7)
            case 16363: // Grimoire of Suffering (Rank 1)
            case 16364: // Grimoire of Suffering (Rank 2)
            case 16365: // Grimoire of Suffering (Rank 3)
            case 16366: // Grimoire of Suffering (Rank 4)
            case 22183: // Grimoire of Suffering (Rank 5)
            case 28068: // Grimoire of Suffering (Rank 6)
            case 16346: // Grimoire of Torment (Rank 2)
            case 16347: // Grimoire of Torment (Rank 3)
            case 16348: // Grimoire of Torment (Rank 4)
            case 16349: // Grimoire of Torment (Rank 5)
            case 16350: // Grimoire of Torment (Rank 6)
            case 22182: // Grimoire of Torment (Rank 7)
                return 1860; // _VOIDWALKER_

            // Succubus
            case 16368: // Grimoire of Lash of Pain (Rank 2)
            case 16371: // Grimoire of Lash of Pain (Rank 3)
            case 16372: // Grimoire of Lash of Pain (Rank 4)
            case 16373: // Grimoire of Lash of Pain (Rank 5)
            case 16374: // Grimoire of Lash of Pain (Rank 6)
            case 22186: // Grimoire of Lash of Pain (Rank 7)
            case 16380: // Grimoire of Lesser Invisibility
            case 16379: // Grimoire of Seduction
            case 16375: // Grimoire of Soothing Kiss (Rank 1)
            case 16376: // Grimoire of Soothing Kiss (Rank 2)
            case 16377: // Grimoire of Soothing Kiss (Rank 3)
            case 16378: // Grimoire of Soothing Kiss (Rank 4)
            case 22187: // Grimoire of Soothing Kiss (Rank 5)
                return 1863; // _SUCCUBUS_

            // Felhunter
            case 16381: // Grimoire of Devour Magic (Rank 2)
            case 16382: // Grimoire of Devour Magic (Rank 3)
            case 16383: // Grimoire of Devour Magic (Rank 4)
            case 22188: // Grimoire of Devour Magic (Rank 5)
            case 22189: // Grimoire of Devour Magic (Rank 6)
            case 16390: // Grimoire of Paranoia
            case 16388: // Grimoire of Spell Lock (Rank 1)
            case 16389: // Grimoire of Spell Lock (Rank 2)
            case 16384: // Grimoire of Tainted Blood (Rank 1)
            case 16385: // Grimoire of Tainted Blood (Rank 2)
            case 16386: // Grimoire of Tainted Blood (Rank 3)
            case 16387: // Grimoire of Tainted Blood (Rank 4)
            case 22190: // Grimoire of Tainted Blood (Rank 5)
                return 417; // _FELHUNTER_

            // Player
            case 21283:
            case 3144:
            case 21282:
            case 9214:
            case 21281:
            case 22891:
                return 0;

            default:
                return -1;
        }
    }

    private static void LoadAIAgents()
    {
        if (!WorldConfig.LoadAIAgents)
            return;

        QueryResult result = WorldDatabaseManager.GetWorldDatabase()?.Query("SELECT * FROM ai_agents");
        if (result == null)
            return;

        while (result.NextRow())
        {
            uint entry = Convert.ToUInt32(result.GetValue(0));
            CreatureProto cn = WorldStorage.CreatureProtoStorage.LookupEntry(entry);

            if (cn == null)
            {
                CLog.Warning("[ObjectStorage]",$"AIAgent for {entry} has nonexistant CreatureProto");
                continue;
            }

            uint spellId = Convert.ToUInt32(result.GetValue(5));
            SpellEntry spe = DbcSpell.LookupEntryForced(spellId);
            if (spe.Equals(default(SpellEntry)))
            {
                CLog.Warning("[ObjectStorage]",$"AIAgent for {entry} has nonexistant spell {spellId}");
                continue;
            }

            AI_Spell sp = new()
            {
                EntryId = entry,
                Agent = (AI_Agent)Convert.ToUInt16(result.GetValue(1)),
                Event = Convert.ToUInt16(result.GetValue(2)),
                ProcChance = Convert.ToUInt32(result.GetValue(3)),
                ProcCount = Convert.ToUInt32(result.GetValue(4)),
                Spell = spe,
                SpellType = Convert.ToUInt32(result.GetValue(6)),
                SpellTargetType = Convert.ToUInt32(result.GetValue(7)),
                Cooldown = Convert.ToUInt32(result.GetValue(8)),
                SpellHeroicMode = Convert.ToUInt32(result.GetValue(9)),
                FloatMisc1 = Convert.ToSingle(result.GetValue(10)),
                Misc2 = Convert.ToSingle(result.GetValue(11)),
                MiscEvent1 = Convert.ToUInt32(result.GetValue(12)),
                MiscEvent1_Val = Convert.ToUInt32(result.GetValue(13)),
                MiscEvent1_MaxCount = Convert.ToUInt32(result.GetValue(14)),
                MiscEvent2 = Convert.ToUInt32(result.GetValue(15)),
                MiscEvent2_Val = Convert.ToUInt32(result.GetValue(16)),
                MiscEvent2_MaxCount = Convert.ToUInt32(result.GetValue(17)),
                MiscEvent3 = Convert.ToUInt32(result.GetValue(18)),
                MiscEvent3_Val = Convert.ToUInt32(result.GetValue(19)),
                MiscEvent3_MaxCount = Convert.ToUInt32(result.GetValue(20)),
                AutocastType = (uint)AUTOCAST_EVENT.AUTOCAST_EVENT_NONE,
                CustomPointer = false,
                CooldownTime = GetMSTime(),
                ProcCounter = 0
            };

            // Process spell-based AI agents
            if (sp.Agent == AI_Agent.AGENT_MELEE || sp.Agent == AI_Agent.AGENT_RANGED || sp.Agent == AI_Agent.AGENT_SPELL)
            {
                if (sp.Spell.Equals(default(SpellEntry)))
                {
                    continue;
                }

                // Skip teaching spells
                if (sp.Spell.Effect != null && 
                    (sp.Spell.Effect[0] == (uint)SpellEffects.SPELL_EFFECT_LEARN_SPELL ||
                     sp.Spell.Effect[1] == (uint)SpellEffects.SPELL_EFFECT_LEARN_SPELL ||
                     sp.Spell.Effect[2] == (uint)SpellEffects.SPELL_EFFECT_LEARN_SPELL))
                {
                    continue;
                }

                // TODO: Implement spell range and cooldown calculations
                // sp.MinRange = GetMinRange(DBCStores.DbcSpellRange.LookupEntry(sp.Spell.RangeIndex));
                // sp.MaxRange = GetMaxRange(DBCStores.DbcSpellRange.LookupEntry(sp.Spell.RangeIndex));
                sp.MinRange = 0;
                sp.MaxRange = 30; // Default values

                // Handle cooldown = 0xFFFFFFFF
                if (sp.Cooldown == 0xFFFFFFFF)
                {
                    // TODO: Implement proper cooldown calculation
                    // int cooldown = 0;
                    // SpellDuration sd = DBCStores.DbcSpellDuration.LookupEntry(sp.Spell.DurationIndex);
                    // int Dur = 0;
                    // int Casttime = 0;
                    // int recoveryTime = sp.Spell.RecoveryTime;
                    // if (sp.Spell.DurationIndex != 0)
                    //     Dur = GetDuration(sd, INVOC_DURATION);
                    // Casttime = GetCastTime(DBCStores.DbcSpellCastTime.LookupEntry(sp.Spell.CastingTimeIndex));
                    // cooldown = Dur + Casttime + recoveryTime;
                    // if (cooldown < 0)
                    //     sp.Cooldown = 0;
                    // else
                    sp.Cooldown = 5000; // Default cooldown of 5 seconds
                }

                if (sp.SpellHeroicMode > 4)
                {
                    CLog.Error("[ObjectStorage]",$"Incorrect spellheroicmode value for spell {spellId}");
                    continue;
                }
            }

            // Handle different agent types
            if (sp.Agent == AI_Agent.AGENT_RANGED)
            {
                cn.CanRangedAttack = true;
            }
            else if (sp.Agent == AI_Agent.AGENT_FLEE)
            {
                cn.CanFlee = true;
                if (sp.FloatMisc1 != 0)
                    cn.CanFlee = sp.FloatMisc1 > 0.0f;
                else
                    cn.FleeHealth = 0.2f;

                if (sp.Misc2 != 0)
                    cn.FleeDuration = (uint)sp.Misc2;
                else
                    cn.FleeDuration = 10000;
            }
            else if (sp.Agent == AI_Agent.AGENT_CALLFORHELP)
            {
                cn.CanCallForHelp = true;
                if (sp.FloatMisc1 != 0)
                    cn.CallForHelpHealth = 0.2f;
            }
            else
            {
                cn.Spells.Add(sp);
            }
        }
    }

    // Helper methods - these would need to be implemented or imported
    private static uint GetMSTime() => (uint)Environment.TickCount64;
    
    // TODO: Implement these methods when DBC access is available
    // private static float GetMinRange(SpellRangeEntry range) => range != null ? range.MinRange : 0;
    // private static float GetMaxRange(SpellRangeEntry range) => range != null ? range.MaxRange : 0;
    // private static int GetDuration(SpellDuration duration, int type) => 0;
    // private static int GetCastTime(SpellCastTime castTime) => 0;
}

// Storage Manager for World
public static class WorldStorageManager
{
    private static int DbType => WorldDatabaseManager.DbType;

    public static void FillTaskList(TaskList tl, ConfigMgr configMgr)
    {
        string connectionString = WorldDatabaseManager.GetConnectionString(DbType, configMgr);
        CLog.Debug("[ObjectStorage]", connectionString == null ? R_D_STORAGE_CONNSTRING : R_D_STORAGE_CONNSTRING_LOADED);

        // Add storage loading tasks
        AddStorageTask(tl, WorldStorage.ItemPrototypeStorage, "items", WorldTableFormats.ItemPrototypeFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.CreatureHeightStorage, "creature_height", WorldTableFormats.CreatureHeightFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.CreatureNameStorage, "creature_names", WorldTableFormats.CreatureNameFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.GameObjectNameStorage, "gameobject_names", WorldTableFormats.GameObjectNameFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.CreatureProtoStorage, "creature_proto", WorldTableFormats.CreatureProtoFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.AreaTriggerStorage, "areatriggers", WorldTableFormats.AreaTriggerFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.ItemPageStorage, "itempages", WorldTableFormats.ItemPageFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.QuestStorage, "quests", WorldTableFormats.QuestFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.NpcTextStorage, "npc_text", WorldTableFormats.NpcTextFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.GraveyardStorage, "graveyards", WorldTableFormats.GraveyardFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.TeleportCoordStorage, "teleport_coords", WorldTableFormats.TeleportCoordFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.FishingZoneStorage, "fishing", WorldTableFormats.FishingFormat, connectionString, DbType);
        
        // WorldMapInfo with Cluster support
        string worldmapInfoTable = Config.Instance.WorldConfig.GetString("Cluster", "MapInfoTable", "worldmap_info");
        AddStorageTask(tl, WorldStorage.WorldMapInfoStorage, worldmapInfoTable, WorldTableFormats.WorldMapInfoFormat, connectionString, DbType);
        
        AddStorageTask(tl, WorldStorage.ZoneGuardStorage, "zoneguards", WorldTableFormats.ZoneGuardsFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.AchievementRewardStorage, "achievement_rewards", WorldTableFormats.AchievementRewardFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.ProfessionDiscoveryStorage, "professiondiscoveries", WorldTableFormats.ProfessionDiscoveryFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.RandomItemCreationStorage, "randomitemcreation", WorldTableFormats.RandomItemCreationFormat, connectionString, DbType);
        AddStorageTask(tl, WorldStorage.RandomCardCreationStorage, "randomcardcreation", WorldTableFormats.RandomCardCreationFormat, connectionString, DbType);
    }

    private static void AddStorageTask<T, TStorage>(TaskList tl, SQLStorage<T, TStorage> storage, string tableName, string format, string connectionString, int dbType)
        where T : new()
        where TStorage : IStorageContainer<T>
    {
        tl.AddTask(new TaskW(() => storage.Load(tableName, format, connectionString, dbType)));
    }

    public static void Cleanup()
    {
        // Cleanup CreatureProto spells and auras
        var protoItr = WorldStorage.CreatureProtoStorage.MakeIterator();
        while (!protoItr.AtEnd())
        {
            CreatureProto p = protoItr.Get();
            foreach (AI_Spell spell in p.Spells)
            {
                // In C# we don't need to explicitly delete, GC will handle it
            }
            p.Spells.Clear();
            p.StartAuras.Clear();
            
            if (!protoItr.Inc())
                break;
        }

        // Cleanup all storage
        WorldStorage.ItemPrototypeStorage.Cleanup();
        WorldStorage.CreatureNameStorage.Cleanup();
        WorldStorage.GameObjectNameStorage.Cleanup();
        WorldStorage.CreatureProtoStorage.Cleanup();
        WorldStorage.AreaTriggerStorage.Cleanup();
        WorldStorage.ItemPageStorage.Cleanup();
        WorldStorage.QuestStorage.Cleanup();
        WorldStorage.NpcTextStorage.Cleanup();
        WorldStorage.GraveyardStorage.Cleanup();
        WorldStorage.TeleportCoordStorage.Cleanup();
        WorldStorage.FishingZoneStorage.Cleanup();
        WorldStorage.WorldMapInfoStorage.Cleanup();
        WorldStorage.ZoneGuardStorage.Cleanup();
        WorldStorage.AchievementRewardStorage.Cleanup();
        WorldStorage.ProfessionDiscoveryStorage.Cleanup();
        WorldStorage.RandomItemCreationStorage.Cleanup();
        WorldStorage.RandomCardCreationStorage.Cleanup();
        WorldStorage.CreatureHeightStorage.Cleanup();
    }

    public static void LoadAdditionalTables()
    {
        // Initialize extra map tables
        WorldStorage.ExtraMapCreatureTables.Add("creature_spawns");
        WorldStorage.ExtraMapGameObjectTables.Add("gameobject_spawns");

        string strData = WorldConfig.LoadAdditionalTables;
        if (string.IsNullOrEmpty(strData))
            return;

        string[] strs = strData.Split(',');
        if (strs.Length == 0)
            return;

        foreach (string str in strs)
        {
            string[] parts = str.Trim().Split(' ');
            if (parts.Length < 2)
                continue;

            if (LoadAdditionalTable(parts[1], parts[0]))
            {
                WorldStorage.AdditionalTables.Add(new KeyValuePair<string, string>(parts[0], parts[1]));
            }
        }
    }

    public static bool LoadAdditionalTable(string tableName, string secondName)
    {
        string connectionString = WorldDatabaseManager.GetConnectionString(WorldDatabaseManager.DbType, WorldConfig.MainConfig);
        int dbType = WorldDatabaseManager.DbType;
        switch (tableName.ToLower())
        {
            case "creature_spawns":
                WorldStorage.ExtraMapCreatureTables.Add(secondName);
                return false;
            case "gameobject_spawns":
                WorldStorage.ExtraMapGameObjectTables.Add(secondName);
                return false;
            case "items":
                WorldStorage.ItemPrototypeStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.ItemPrototypeFormat, dbType);
                break;
            case "creature_proto":
                WorldStorage.CreatureProtoStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.CreatureProtoFormat, dbType);
                break;
            case "creature_names":
                WorldStorage.CreatureNameStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.CreatureNameFormat, dbType);
                break;
            case "gameobject_names":
                WorldStorage.GameObjectNameStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.GameObjectNameFormat, dbType);
                break;
            case "areatriggers":
                WorldStorage.AreaTriggerStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.AreaTriggerFormat, dbType);
                break;
            case "itempages":
                WorldStorage.ItemPageStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.ItemPageFormat, dbType);
                break;
            case "quests":
                WorldStorage.QuestStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.QuestFormat, dbType);
                break;
            case "npc_text":
                WorldStorage.NpcTextStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.NpcTextFormat, dbType);
                break;
            case "fishing":
                WorldStorage.FishingZoneStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.FishingFormat, dbType);
                break;
            case "teleport_coords":
                WorldStorage.TeleportCoordStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.TeleportCoordFormat, dbType);
                break;
            case "graveyards":
                WorldStorage.GraveyardStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.GraveyardFormat, dbType);
                break;
            default:
                string worldmapInfoTable = Config.Instance.WorldConfig.GetString("Cluster", "MapInfoTable", "worldmap_info");
                if (tableName.Equals(worldmapInfoTable, StringComparison.OrdinalIgnoreCase))
                    WorldStorage.WorldMapInfoStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.WorldMapInfoFormat, dbType);
                else if (tableName == "zoneguards")
                    WorldStorage.ZoneGuardStorage.LoadAdditionalData(connectionString, secondName, WorldTableFormats.ZoneGuardsFormat, dbType);
                else
                    return false;
                break;
        }
        return true;
    }

    public static bool ReloadTable(string tableName)
    {
        switch (tableName.ToLower())
        {
            case "items":
                WorldStorage.ItemPrototypeStorage.Reload();
                break;
            case "creature_proto":
                WorldStorage.CreatureProtoStorage.Reload();
                break;
            case "creature_names":
                WorldStorage.CreatureNameStorage.Reload();
                break;
            case "gameobject_names":
                WorldStorage.GameObjectNameStorage.Reload();
                break;
            case "areatriggers":
                WorldStorage.AreaTriggerStorage.Reload();
                break;
            case "itempages":
                WorldStorage.ItemPageStorage.Reload();
                break;
            case "quests":
                WorldStorage.QuestStorage.Reload();
                break;
            case "npc_text":
                WorldStorage.NpcTextStorage.Reload();
                break;
            case "fishing":
                WorldStorage.FishingZoneStorage.Reload();
                break;
            case "teleport_coords":
                WorldStorage.TeleportCoordStorage.Reload();
                break;
            case "graveyards":
                WorldStorage.GraveyardStorage.Reload();
                break;
            case "zoneguards":
                WorldStorage.ZoneGuardStorage.Reload();
                break;
            case "command_overrides":
                // CommandTableStorage handling would go here
                break;
            default:
                string worldmapInfoTable = Config.Instance.WorldConfig.GetString("Cluster", "MapInfoTable", "worldmap_info");
                if (tableName.Equals(worldmapInfoTable, StringComparison.OrdinalIgnoreCase))
                    WorldStorage.WorldMapInfoStorage.Reload();
                else
                    return false;
                break;
        }

        // Check additional tables
        foreach (var pair in WorldStorage.AdditionalTables)
        {
            if (tableName.StartsWith(pair.Value, StringComparison.CurrentCultureIgnoreCase))
                LoadAdditionalTable(pair.Key, pair.Value);
        }

        return true;
    }
}
