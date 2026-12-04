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

using WaadShared;
using static DBCStores;

namespace WaadWorldServer;

// L'ordre de déclaration des propriétés [DbField] doit suivre exactement les 129 colonnes de la table items
// (cf. WorldTableFormats.ItemPrototypeFormat) : le chargement de SQLStorage est positionnel.
public sealed class ItemPrototype
{
    [DbField("u")] public uint ItemId { get; set; }
    [DbField("u")] public uint Class { get; set; }
    [DbField("u")] public uint SubClass { get; set; }
    [DbField("u")] public uint Field4 { get; set; }
    [DbField("s")] public string Name { get; set; } = string.Empty;
    [DbField("s")] public string Name2 { get; set; } = string.Empty;
    [DbField("s")] public string Name3 { get; set; } = string.Empty;
    [DbField("s")] public string Name4 { get; set; } = string.Empty;
    [DbField("u")] public uint DisplayInfoId { get; set; }
    [DbField("u")] public uint Quality { get; set; }
    [DbField("u")] public uint Flags { get; set; }
    [DbField("u")] public uint Faction { get; set; }
    [DbField("u")] public uint BuyPrice { get; set; }
    [DbField("u")] public uint SellPrice { get; set; }
    [DbField("u")] public uint InventoryType { get; set; }
    [DbField("u")] public uint AllowableClass { get; set; }
    [DbField("u")] public uint AllowableRace { get; set; }
    [DbField("u")] public uint ItemLevel { get; set; }
    [DbField("u")] public uint RequiredLevel { get; set; }
    [DbField("u")] public uint RequiredSkill { get; set; }
    [DbField("u")] public uint RequiredSkillRank { get; set; }
    [DbField("u")] public uint RequiredSkillSubRank { get; set; }
    [DbField("u")] public uint RequiredPlayerRank1 { get; set; }
    [DbField("u")] public uint RequiredPlayerRank2 { get; set; }
    [DbField("u")] public uint RequiredFaction { get; set; }
    [DbField("u")] public uint RequiredFactionStanding { get; set; }
    [DbField("u")] public uint Unique { get; set; }
    [DbField("u")] public uint MaxCount { get; set; }
    [DbField("u")] public uint ContainerSlots { get; set; }
    [DbField("u")] public uint StatsCount { get; set; }
    [DbField("u", Length = 20)] public uint[] StatsData { get; set; } = new uint[20];
    [DbField("u")] public uint ScalingStatsEntry { get; set; }
    [DbField("u")] public uint ScalingStatsFlag { get; set; }
    // 2 × (dmg_min, dmg_max, dmg_type)
    [DbField("f", Length = 6)] public float[] DamageData { get; set; } = new float[6];
    [DbField("u")] public uint Armor { get; set; }
    [DbField("u")] public uint HolyRes { get; set; }
    [DbField("u")] public uint FireRes { get; set; }
    [DbField("u")] public uint NatureRes { get; set; }
    [DbField("u")] public uint FrostRes { get; set; }
    [DbField("u")] public uint ShadowRes { get; set; }
    [DbField("u")] public uint ArcaneRes { get; set; }
    [DbField("u")] public uint Delay { get; set; }
    [DbField("u")] public uint AmmoType { get; set; }
    [DbField("f")] public float Range { get; set; }
    [DbField("u", Length = 30)] public uint[] SpellsData { get; set; } = new uint[30];
    [DbField("u")] public uint Bonding { get; set; }
    [DbField("s")] public string Description { get; set; } = string.Empty;
    [DbField("u")] public uint PageId { get; set; }
    [DbField("u")] public uint PageLanguage { get; set; }
    [DbField("u")] public uint PageMaterial { get; set; }
    [DbField("u")] public uint QuestId { get; set; }
    [DbField("u")] public uint LockId { get; set; }
    [DbField("u")] public uint LockMaterial { get; set; }
    [DbField("u")] public uint SheathId { get; set; }
    [DbField("u")] public uint RandomPropId { get; set; }
    [DbField("u")] public uint Unk203_1 { get; set; }
    [DbField("u")] public uint Block { get; set; }
    [DbField("u")] public uint ItemSet { get; set; }
    [DbField("u")] public uint MaxDurability { get; set; }
    [DbField("u")] public uint ZoneNameId { get; set; }
    [DbField("u")] public uint MapId { get; set; }
    [DbField("u")] public uint BagFamily { get; set; }
    [DbField("u")] public uint TotemCategory { get; set; }
    // 3 × (socket_color, unk201)
    [DbField("u", Length = 6)] public uint[] SocketsData { get; set; } = new uint[6];
    [DbField("u")] public uint SocketBonus { get; set; }
    [DbField("u")] public uint GemProperties { get; set; }
    [DbField("i")] public int DisenchantRequiredSkill { get; set; }
    [DbField("u")] public uint ArmorDamageModifier { get; set; }
    [DbField("u")] public uint ExistingDuration { get; set; }
    [DbField("u")] public uint ItemLimitCategory { get; set; }
    [DbField("u")] public uint HolidayId { get; set; }

    public string Name1 => Name;

    // Propriétés calculées au chargement (hors colonnes de la table items)
    public string LowercaseName { get; set; } = string.Empty;
    public object GossipScript { get; set; }
    public uint FoodType { get; set; }
    public int ForcedPetId { get; set; } = -1;
    public ItemExtendedCostEntry ExtendedCost { get; set; }

    public bool IsContainer => InventoryType == 18 && ContainerSlots > 0;
    public bool IsEquipment => InventoryType is >= 1 and <= 24;
}
