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
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using MySql.Data.MySqlClient;
using Npgsql;

using static WaadShared.Common;
using static WaadShared.StorageMessages;

namespace WaadShared;

// Delegate pour les setters compilés - beaucoup plus rapide que SetValue
internal delegate void CompiledPropertySetter(object target, object value);
// Delegate pour les méthodes Parse compilées - appel direct sans réflexion
internal delegate void CompiledParseMethod(object target);

// Structure combinant attribut et setter pour accès O(1) par index
internal struct DbFieldInfo
{
    public PropertyInfo Property { get; set; }
    public DbFieldAttribute Attribute { get; set; }
    public CompiledPropertySetter Setter { get; set; }
}

// Caching pour les informations de réflexion - optimisation du chargement DBC
internal sealed class ReflectionCacheEntry
{
    public PropertyInfo[] Properties { get; set; }
    // Array plutôt que Dictionary pour O(1) accès sans overhead
    public DbFieldInfo[] DbFieldInfos { get; set; }
    // Delegates compilés pour les Parse methods - beaucoup plus rapide que MethodInfo.Invoke()
    public CompiledParseMethod CompiledParseStats { get; set; }
    public CompiledParseMethod CompiledParseDamage { get; set; }
    public CompiledParseMethod CompiledParseSpells { get; set; }
    public CompiledParseMethod CompiledParseSockets { get; set; }
}

internal static class ReflectionCache
{
    private static readonly Dictionary<Type, ReflectionCacheEntry> _cache = new();

    public static ReflectionCacheEntry GetOrCreate(Type type)
    {
        if (_cache.TryGetValue(type, out var cached))
            return cached;

        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var dbFieldInfoList = new List<DbFieldInfo>();

        // Filtrer les propriétés avec DbFieldAttribute en une seule pass
        foreach (var prop in props)
        {
            var dbFieldAttr = prop.GetCustomAttribute<DbFieldAttribute>();
            if (dbFieldAttr != null)
            {
                var setter = prop.CanWrite ? CompilePropertySetter(prop) : null;
                dbFieldInfoList.Add(new DbFieldInfo
                {
                    Property = prop,
                    Attribute = dbFieldAttr,
                    Setter = setter
                });
            }
        }

        var entry = new ReflectionCacheEntry
        {
            Properties = props,
            DbFieldInfos = [..dbFieldInfoList],
            // Compiler les Parse methods - ~100× plus rapide que MethodInfo.Invoke()
            CompiledParseStats = CompileParseMethod(type, "ParseStats"),
            CompiledParseDamage = CompileParseMethod(type, "ParseDamage"),
            CompiledParseSpells = CompileParseMethod(type, "ParseSpells"),
            CompiledParseSockets = CompileParseMethod(type, "ParseSockets")
        };

        _cache[type] = entry;
        return entry;
    }

    private static CompiledPropertySetter CompilePropertySetter(PropertyInfo property)
    {
        var targetParam = Expression.Parameter(typeof(object), "target");
        var valueParam = Expression.Parameter(typeof(object), "value");

        var targetCast = Expression.Convert(targetParam, property.DeclaringType);
        var valueCast = Expression.Convert(valueParam, property.PropertyType);

        var setterCall = Expression.Call(targetCast, property.GetSetMethod(), valueCast);
        var lambda = Expression.Lambda<CompiledPropertySetter>(setterCall, targetParam, valueParam);

        return lambda.Compile();
    }

    private static CompiledParseMethod CompileParseMethod(Type type, string methodName)
    {
        var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (method == null)
            return null; // Méthode n'existe pas

        var targetParam = Expression.Parameter(typeof(object), "target");
        var targetCast = Expression.Convert(targetParam, type);
        var methodCall = Expression.Call(targetCast, method);
        var lambda = Expression.Lambda<CompiledParseMethod>(methodCall, targetParam);

        return lambda.Compile();
    }

    public static void Clear()
    {
        _cache.Clear();
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class DbFieldAttribute(string format) : Attribute
{
    public string Format { get; } = format;
    public int Length { get; set; }
}

public class StorageAllocationPool<T> where T : new()
{
    private T[][] _pool;
    private int _count;
    internal int _max;

    public void Init(int count)
    {
        _pool = new T[count + 100][];
        for (int i = 0; i < count + 100; i++)
        {
            _pool[i] = new T[1];
            try
            {
                _pool[i][0] = new T();
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_POOL_INIT, i, ex.Message));
                _pool[i][0] = default;
            }
        }
        _count = 0;
        _max = count + 100;
    }

    public T[] Get()
    {
        if (_count >= _max)
        {
            CLog.Error("[Storage]", L_E_STORAGE_POOL_GET_FAILED);
            return null;
        }

        return _pool[_count++];
    }

    public void Free()
    {
        _pool = null;
    }
}

public abstract class StorageContainerIterator<T>
{
    protected T Pointer;

    public T Get() => Pointer;

    public void Set(T p) => Pointer = p;

    public bool AtEnd() => Pointer == null;

    public abstract bool Inc();
}

public class ArrayStorageContainer<T> : IStorageContainer<T> where T : class, new()
{
    private T[][] _array;
    internal int _max;
    public T[][] Array => _array;
    private StorageAllocationPool<T> _pool;

    public void InitPool(int cnt)
    {
        _pool = new StorageAllocationPool<T>();
        _pool.Init(cnt);
    }

    public StorageContainerIterator<T> MakeIterator()
    {
        return new ArrayStorageIterator<T>(this);
    }

    public void Setup(int max)
    {
        _array = new T[max][];
        _max = max;
    }

    public void Resetup(int max)
    {
        if (max < _max)
            return;
        var newArray = new T[max][];
        System.Array.Copy(_array, newArray, _max);
        _array = newArray;
        _max = max;
    }

    public T AllocateEntry(int entry)
    {
        if (entry >= _max)
        {
            CLog.Error("[Storage]", string.Format(L_E_STORAGE_INDEX_OUT_OF_BOUNDS, entry));
            return null;
        }

        if (_array[entry] != null)
        {
            CLog.Warning("[Storage]", string.Format(L_W_STORAGE_ENTRY_ALREADY_ALLOCATED, entry));
            return _array[entry][0];
        }

        T[] newEntry = new T[1];
        try
        {
            newEntry[0] = new T();
        }
        catch (Exception ex)
        {
            CLog.Error("[Storage]", string.Format(L_E_STORAGE_ENTRY_INSTANTIATION, entry, ex.Message));
            return null;
        }

        _array[entry] = newEntry;
        return newEntry[0];
    }

    public bool DeallocateEntry(int entry)
    {
        if (entry >= _max || _array[entry] == null)
            return false;
        _array[entry] = null;
        return true;
    }

    public T LookupEntry(int entry)
    {
        if (entry >= _max || _array[entry] == null)
            return null;
        return _array[entry][0];
    }

    public bool SetEntry(int entry, T pointer)
    {
        if (entry > _max)
            return false;
        _array[entry] = [pointer];
        return true;
    }

    public T LookupEntryAllocate(int entry)
    {
        T ret = LookupEntry(entry);
        if (ret == null)
        {
            ret = AllocateEntry(entry);
        }
        return ret;
    }

    public void Clear()
    {
        if (_array == null)
            return;
        for (int i = 0; i < _max; ++i)
        {
            _array[i] = null;
        }
    }

    public bool NeedsMax()
    {
        return true;
    }

    public T LookupEntry(uint entry)
    {
        return LookupEntry((int)entry);
    }
}


public class HashMapStorageContainer<T> : IStorageContainer<T> where T : new()
{
    internal Dictionary<int, T> _map = [];
    internal Dictionary<uint, T> map = [];
    private StorageAllocationPool<T> _pool;

    public void InitPool(int cnt)
    {
        _pool = new StorageAllocationPool<T>();
        _pool.Init(cnt);
    }

    public StorageContainerIterator<T> MakeIterator()
    {
        return new HashMapStorageIterator<T>(this);
    }

    public T AllocateEntry(int entry)
    {
        if (_map.ContainsKey(entry))
            return default;

        T n;
        if (_pool != null)
        {
            T[] nArray = _pool.Get();
            n = nArray != null ? nArray[0] : new T();
        }
        else
        {
            n = new T();
        }

        _map[entry] = n;
        return n;
    }

    public T AllocateEntry(uint entry)
    {
        if (map.ContainsKey(entry))
            return default;
        T[] nArray = _pool.Get();
        T n = nArray != null ? nArray[0] : new T();
        map[entry] = n;
        return n;
    }

    public bool DeallocateEntry(int entry)
    {
        if (!_map.ContainsKey(entry))
            return false;
        _map.Remove(entry);
        return true;
    }

    public T LookupEntry(int entry)
    {
        if (!_map.TryGetValue(entry, out T value))
            return default;
        return value;
    }

    public bool SetEntry(int entry, T pointer)
    {
        _map[entry] = pointer;
        return true;
    }

    public T LookupEntryAllocate(int entry)
    {
        T ret = LookupEntry(entry) ?? AllocateEntry(entry);
        return ret;
    }

    public void Clear()
    {
        _map.Clear();
    }

    public bool NeedsMax()
    {
        // Un HashMap n'a pas besoin d'une taille maximale fixe
        return false;
    }

    public void Setup(int max)
    {
        // Pour un HashMap, utiliser une capacité raisonnable plutôt que la capacité maximale complète
        // Limite : max 8192 pour éviter OutOfMemoryException, laissez le Dictionary croître naturellement
        int capacity = Math.Min(max, 8192);
        _map = new Dictionary<int, T>(capacity);
    }

    public void Resetup(int max)
    {
        // Pour un HashMap, Resetup peut réinitialiser la capacité si nécessaire
        var newMap = new Dictionary<int, T>(max);
        foreach (var kvp in _map)
            newMap.Add(kvp.Key, kvp.Value);
        _map = newMap;
    }

    public T LookupEntry(uint entry)
    {
        return LookupEntry((int)entry);
    }
}

public class ArrayStorageIterator<T> : StorageContainerIterator<T> where T : class, new()
{
    private readonly ArrayStorageContainer<T> _source;
    private int _myIndex;

    public ArrayStorageIterator(ArrayStorageContainer<T> source)
    {
        _source = source;
        _myIndex = 0;
        GetNextElement();
    }

    public override bool Inc()
    {
        GetNextElement();
        return Pointer != null;
    }

    private void GetNextElement()
    {
        var array = _source.Array;
        while (array != null && _myIndex < _source._max)
        {
            var inner = array[_myIndex];
            if (inner != null)
            {
                for (int i = 0; i < inner.Length; i++)
                {
                    if (inner[i] != null)
                    {
                        Set(inner[i]);
                        ++_myIndex;
                        return;
                    }
                }
            }
            ++_myIndex;
        }
        Set(default);
    }
}

public class HashMapStorageIterator<T> : StorageContainerIterator<T> where T : new()
{
    private readonly HashMapStorageContainer<T> _source;
    private readonly IEnumerator<KeyValuePair<int, T>> _itr;

    public HashMapStorageIterator(HashMapStorageContainer<T> source)
    {
        _source = source;
        _itr = _source._map.GetEnumerator();
        if (_itr.MoveNext())
            Set(_itr.Current.Value);
        else
            Set(default);
    }

    public override bool Inc()
    {
        if (_itr.MoveNext())
        {
            Set(_itr.Current.Value);
            return true;
        }
        Set(default);
        _itr.Dispose();
        return false;
    }
}

// Définir l'interface avec la méthode MakeIterator
public interface IStorageContainer<T>
{
    StorageContainerIterator<T> MakeIterator();
    T LookupEntry(int entry);
    T LookupEntry(uint entry);
    void Clear();
    bool NeedsMax();
    void Setup(int max);
    T AllocateEntry(int entry);
    T LookupEntryAllocate(int entry);
    void Resetup(int Max);
}
public abstract class Storage<T, StorageType> where StorageType : IStorageContainer<T>
{
    protected StorageType _storage;
    protected string _indexName;
    protected string _formatString;

    public string GetIndexName() => _indexName;
    public string GetFormatString() => _formatString;

    public Storage()
    {
        _indexName = null;
        _formatString = null;
    }

    public StorageContainerIterator<T> MakeIterator()
    {
        return _storage.MakeIterator();
    }

    public T LookupEntry(int entry)
    {
        return _storage.LookupEntry(entry);
    }

    public T LookupEntry(uint entry)
    {
        return _storage.LookupEntry(entry);
    }

    public abstract void Reload();

    public virtual void Load(string indexName, string formatString, string connectionString, int dbType)
    {
        _indexName = indexName;
        _formatString = formatString;
    }

    public virtual void Cleanup()
    {
        CLog.Notice("[Storage]", string.Format(L_N_STORAGE_CACHE_CLEANUP, _indexName));
        if (_storage == null)
            return;
        var itr = _storage.MakeIterator();
        while (!itr.AtEnd())
        {
            FreeBlock(itr.Get());
            if (!itr.Inc())
                break;
        }
        _storage.Clear();
    }

    public void FreeBlock(T allocated)
    {
        if (_formatString == null || allocated == null)
            return;

        var properties = typeof(T).GetProperties();
        int fieldIndex = 0;

        foreach (var property in properties)
        {
            var dbFieldAttribute = property.GetCustomAttribute<DbFieldAttribute>();
            if (dbFieldAttribute == null)
                continue;

            try
            {
                switch (dbFieldAttribute.Format)
                {
                    case "s": // string
                        property.SetValue(allocated, string.Empty);
                        break;
                    case "u":
                        if (property.PropertyType == typeof(uint))
                        {
                            property.SetValue(allocated, 0u);
                        }
                        else if (property.PropertyType == typeof(uint[]))
                        {
                            uint[] array = new uint[dbFieldAttribute.Length];
                            property.SetValue(allocated, array);
                        }
                        break;
                    case "i":
                        property.SetValue(allocated, 0);
                        break;
                    case "f":
                        if (property.PropertyType == typeof(float))
                        {
                            property.SetValue(allocated, 0f);
                        }
                        break;
                    case "c":
                        property.SetValue(allocated, (byte)0);
                        break;
                }
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PROPERTY_FREE, property.Name, ex.Message));
            }

            fieldIndex++;
        }
    }
}

public class SQLStorage<T, StorageType> : Storage<T, StorageType> where T : new() where StorageType : IStorageContainer<T>
{
    public SQLStorage() : base()
    {
        _storage = Activator.CreateInstance<StorageType>();
    }
    private const int STORAGE_ARRAY_MAX = 200000;

    public void LoadBlock(Field[] fields, T allocated)
    {
        if (fields == null)
        {
            CLog.Error("[Storage]", L_E_STORAGE_FIELDS_NULL);
            return;
        }

        if (allocated == null)
        {
            CLog.Error("[Storage]", L_E_STORAGE_ALLOCATED_NULL);
            return;
        }

        // Utiliser le cache de réflexion au lieu de GetProperties() à chaque fois
        var cacheEntry = ReflectionCache.GetOrCreate(typeof(T));
        var dbFieldProperties = cacheEntry.Properties;
        int fieldIndex = 0;

        foreach (var property in dbFieldProperties)
        {
            var dbFieldAttribute = property.GetCustomAttribute<DbFieldAttribute>();
            if (dbFieldAttribute == null)
                continue;

            try
            {
                if (fieldIndex >= fields.Length)
                {
                    CLog.Error("[Storage]", string.Format(L_E_STORAGE_FIELD_INDEX_OUT_OF_BOUNDS, fieldIndex));
                    break;
                }

                Field field = fields[fieldIndex];
                if (field.Equals(null))
                {
                    CLog.Debug("[Storage]", string.Format(L_D_STORAGE_NULL_PROPERTY_VALUE, property.Name));
                }

                switch (dbFieldAttribute.Format)
                {
                    case "u":
                        if (property.PropertyType == typeof(uint))
                        {
                            try
                            {
                                property.SetValue(allocated, field.Equals(null) ? 0u : field.GetUInt32());
                            }
                            catch (Exception ex)
                            {
                                CLog.Error("[Storage]", string.Format(L_E_STORAGE_UINT_CONVERSION, property.Name, ex.Message));
                                property.SetValue(allocated, 0u);
                            }
                        }
                        else if (property.PropertyType == typeof(uint[]))
                        {
                            uint[] array = new uint[dbFieldAttribute.Length];
                            for (int i = 0; i < dbFieldAttribute.Length; i++)
                            {
                                if (fieldIndex + i >= fields.Length)
                                {
                                    CLog.Error("[Storage]", string.Format(L_E_STORAGE_ARRAY_INDEX_OUT_OF_BOUNDS, fieldIndex + i));
                                    break;
                                }
                                try
                                {
                                    array[i] = fields[fieldIndex + i].Equals(null) ? 0u : fields[fieldIndex + i].GetUInt32();
                                }
                                catch (Exception ex)
                                {
                                    CLog.Error("[Storage]", string.Format(L_E_STORAGE_UINT_ARRAY_CONVERSION, property.Name, i, ex.Message));
                                    array[i] = 0u;
                                }
                            }
                            property.SetValue(allocated, array);
                            fieldIndex += dbFieldAttribute.Length - 1;
                        }
                        break;

                    case "i":
                        try
                        {
                            property.SetValue(allocated, field.Equals(null) ? 0 : field.GetInt32());
                        }
                        catch (Exception ex)
                        {
                            CLog.Error("[Storage]", string.Format(L_E_STORAGE_INT_CONVERSION, property.Name, ex.Message));
                            property.SetValue(allocated, 0);
                        }
                        break;

                    case "s":
                        try
                        {
                            property.SetValue(allocated, field.Equals(null) ? string.Empty : field.GetString());
                        }
                        catch (Exception ex)
                        {
                            CLog.Error("[Storage]", string.Format(L_E_STORAGE_STRING_CONVERSION, property.Name, ex.Message));
                            property.SetValue(allocated, string.Empty);
                        }
                        break;

                    case "f":
                        if (property.PropertyType == typeof(float))
                        {
                            try
                            {
                                property.SetValue(allocated, field.Equals(null) ? 0f : field.GetFloat());
                            }
                            catch (Exception ex)
                            {
                                CLog.Error("[Storage]", string.Format(L_E_STORAGE_FLOAT_CONVERSION, property.Name, ex.Message));
                                property.SetValue(allocated, 0f);
                            }
                        }
                        break;

                    case "c":
                        try
                        {
                            if (field.Equals(null))
                            {
                                property.SetValue(allocated, (byte)0);
                            }
                            else
                            {
                                property.SetValue(allocated, field.GetUInt8());
                            }
                        }
                        catch (Exception ex)
                        {
                            CLog.Error("[Storage]", string.Format(L_E_STORAGE_BYTE_CONVERSION, property.Name, ex.Message));
                            property.SetValue(allocated, (byte)0);
                        }
                        break;

                    case "x": // colonne ignorée
                        break;

                    default:
                        CLog.Warning("[Storage]", string.Format(L_W_STORAGE_UNKNOWN_FIELD_FORMAT, dbFieldAttribute.Format));
                        break;
                }
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PROPERTY_ASSIGNMENT, property.Name, fieldIndex, ex.Message));
            }

            fieldIndex++;
        }
    }

    /// <summary>
    /// Optimized version that reads directly from SqlDataReader without creating Field[] arrays
    /// </summary>
    public void LoadBlockFromReader(dynamic reader, T allocated)
    {
        if (reader == null || allocated == null)
            return;

        var cacheEntry = ReflectionCache.GetOrCreate(typeof(T));
        var dbFieldInfos = cacheEntry.DbFieldInfos;
        int fieldCount = reader.FieldCount;
        int fieldIndex = 0;

        foreach (var fieldInfo in dbFieldInfos)
        {
            var property = fieldInfo.Property;
            var format = fieldInfo.Attribute.Format;
            var setter = fieldInfo.Setter;
            Type propertyType = property.PropertyType;
            // Les tableaux consomment Length colonnes consécutives.
            int width = propertyType.IsArray ? Math.Max(fieldInfo.Attribute.Length, 1) : 1;

            if (fieldIndex >= fieldCount)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_FIELD_INDEX_OUT_OF_BOUNDS, fieldIndex));
                break;
            }

            try
            {
                switch (format)
                {
                    case "u" when propertyType == typeof(uint[]):
                    {
                        var array = new uint[width];
                        for (int i = 0; i < width && fieldIndex + i < fieldCount; i++)
                            array[i] = ConvertToUInt32(ReadValue(reader, fieldIndex + i));
                        setter?.Invoke(allocated, array);
                        break;
                    }
                    case "u":
                        setter?.Invoke(allocated, ConvertToUInt32(ReadValue(reader, fieldIndex)));
                        break;
                    case "i" when propertyType == typeof(int[]):
                    {
                        var array = new int[width];
                        for (int i = 0; i < width && fieldIndex + i < fieldCount; i++)
                            array[i] = ConvertToInt32(ReadValue(reader, fieldIndex + i));
                        setter?.Invoke(allocated, array);
                        break;
                    }
                    case "i":
                        setter?.Invoke(allocated, ConvertToInt32(ReadValue(reader, fieldIndex)));
                        break;
                    case "f" when propertyType == typeof(float[]):
                    {
                        var array = new float[width];
                        for (int i = 0; i < width && fieldIndex + i < fieldCount; i++)
                            array[i] = ConvertToSingle(ReadValue(reader, fieldIndex + i));
                        setter?.Invoke(allocated, array);
                        break;
                    }
                    case "f":
                        setter?.Invoke(allocated, ConvertToSingle(ReadValue(reader, fieldIndex)));
                        break;
                    case "s":
                        setter?.Invoke(allocated, Convert.ToString(ReadValue(reader, fieldIndex), CultureInfo.InvariantCulture) ?? string.Empty);
                        break;
                    case "c":
                        setter?.Invoke(allocated, (byte)ConvertToUInt32(ReadValue(reader, fieldIndex)));
                        break;
                    case "x": // colonne ignorée
                        break;
                    default:
                        CLog.Warning("[Storage]", string.Format(L_W_STORAGE_UNKNOWN_FIELD_FORMAT, format));
                        break;
                }
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PROPERTY_ASSIGNMENT, property.Name, fieldIndex, ex.Message));
            }

            fieldIndex += width;
        }
    }

    private static object ReadValue(dynamic reader, int index)
    {
        object value = reader.IsDBNull(index) ? null : reader.GetValue(index);
        return value is DBNull ? null : value;
    }

    private static uint ConvertToUInt32(object value)
    {
        if (!TryConvertToDecimal(value, out decimal number))
            return 0;
        // Les colonnes signées (ex. -1 pour allowableclass) sont réinterprétées sur 32 bits.
        if (number < 0)
            return unchecked((uint)(int)Math.Max(decimal.Truncate(number), int.MinValue));
        return number > uint.MaxValue ? uint.MaxValue : (uint)number;
    }

    private static int ConvertToInt32(object value)
    {
        if (!TryConvertToDecimal(value, out decimal number))
            return 0;
        if (number > int.MaxValue)
            return number <= uint.MaxValue ? unchecked((int)(uint)number) : int.MaxValue;
        return number < int.MinValue ? int.MinValue : (int)number;
    }

    private static float ConvertToSingle(object value)
    {
        if (value == null)
            return 0f;
        try
        {
            return value is string str
                ? float.TryParse(str.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) ? parsed : 0f
                : Convert.ToSingle(value, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            return 0f;
        }
    }

    private static bool TryConvertToDecimal(object value, out decimal number)
    {
        number = 0;
        try
        {
            switch (value)
            {
                case null:
                    return false;
                case bool b:
                    number = b ? 1 : 0;
                    return true;
                case string str:
                    return decimal.TryParse(str.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out number);
                case float or double:
                    double d = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    if (double.IsNaN(d) || double.IsInfinity(d))
                        return false;
                    number = (decimal)Math.Clamp(d, (double)decimal.MinValue, (double)decimal.MaxValue);
                    return true;
                default:
                    number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                    return true;
            }
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            return false;
        }
    }

    public static class SLogonSQL
    {
        private static string connectionString;
        private static int databaseType;

        public static int DatabaseType
        {
            get => databaseType;
            set => databaseType = value;
        }

        public static void SetConnectionString(string connString, int dbType)
        {
            connectionString = connString;
            databaseType = dbType;
        }

        public static dynamic CreateConnection()
        {
            return databaseType switch
            {
                1 => new MySqlConnection(connectionString), // MySQL
                2 => new NpgsqlConnection(connectionString), // PostgreSQL
                3 => new SQLiteConnection(connectionString), // SQLite
                _ => throw new InvalidOperationException("Unsupported database type.")
            };
        }

        public static dynamic CreateCommand(string query, dynamic connection)
        {
            return databaseType switch
            {
                1 => new MySqlCommand(query, connection), // MySQL
                2 => new NpgsqlCommand(query, connection), // PostgreSQL
                3 => new SQLiteCommand(query, connection), // SQLite
                _ => throw new InvalidOperationException("Unsupported database type.")
            };
        }
    }

    public override void Load(string indexName, string formatString, string connectionString, int dbType)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        
        base.Load(indexName, formatString, connectionString, dbType);

        SLogonSQL.SetConnectionString(connectionString, dbType);

        if (SLogonSQL.DatabaseType == 0)
        {
            CLog.Error("[Storage]", L_E_STORAGE_DB_TYPE_NOT_SET);
            return;
        }

        using var connection = SLogonSQL.CreateConnection();
        try
        {
            connection.Open();
        }
        catch (Exception ex)
        {
            CLog.Error("[Storage]", string.Format(L_E_STORAGE_CONNECTION_OPEN, indexName, ex.Message));
            return;
        }

        int max = STORAGE_ARRAY_MAX;
        
        // Only fetch MAX for ArrayStorageContainer, not for HashMapStorageContainer
        if (_storage.NeedsMax())
        {
            try
            {
                var swMax = System.Diagnostics.Stopwatch.StartNew();
                using var command = SLogonSQL.CreateCommand($"SELECT MAX(entry) FROM {indexName}", connection);
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    max = reader.GetInt32(0) + 1;
                    if (max > STORAGE_ARRAY_MAX)
                    {
                        CLog.Warning("[Storage]", string.Format(L_W_STORAGE_MAX_EXCEEDS_LIMIT, indexName, max, STORAGE_ARRAY_MAX, STORAGE_ARRAY_MAX));
                        max = STORAGE_ARRAY_MAX;
                    }
                }
                _storage.Setup(max);
                swMax.Stop();
                CLog.Debug("[Storage]", string.Format(L_D_STORAGE_SELECT_MAX, indexName, swMax.ElapsedMilliseconds));
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_MAX_ENTRY_RETRIEVAL, indexName, ex.Message));
                return;
            }
        }
        else
        {
            // Pour HashMap, Setup est appelé directement sans SELECT MAX
            _storage.Setup(max);
        }

        int cols = formatString.Length;
        int count = 0;
        using (var command = SLogonSQL.CreateCommand($"SELECT * FROM {indexName}", connection))
        {
            using var reader = command.ExecuteReader();
            if (reader.FieldCount != cols)
            {
                if (reader.FieldCount > cols)
                {
                    CLog.Warning("[Storage]", string.Format(L_W_STORAGE_INVALID_FORMAT_CONTINUE, indexName, cols, reader.FieldCount));
                }
                else
                {
                    CLog.Error("[Storage]", string.Format(L_E_STORAGE_INVALID_FORMAT, indexName, cols, reader.FieldCount));
                    return;
                }
            }

            var swLoad = System.Diagnostics.Stopwatch.StartNew();
            int logInterval = 1000; // Log tous les 1000 items
            
            while (reader.Read())
            {
                try
                {
                    int entry = reader.GetInt32(0);
                    T allocated = _storage.AllocateEntry(entry);
                    if (allocated != null)
                    {
                        LoadBlockFromReader(reader, allocated);
                        CallParseMethods(allocated);
                        count++;
                        
                        // Periodic progress logging
                        if (count % logInterval == 0 && swLoad.ElapsedMilliseconds > 0)
                        {
                            double itemsPerSec = (count * 1000.0) / swLoad.ElapsedMilliseconds;
                            CLog.Debug("[Storage]", string.Format(L_D_STORAGE_LOAD_PROGRESS, indexName, count, itemsPerSec));
                        }
                    }
                    else
                    {
                        CLog.Warning("[Storage]", string.Format(L_W_STORAGE_ENTRY_ALLOCATION_FAILED, entry, indexName));
                    }
                }
                catch (Exception ex)
                {
                    CLog.Error("[Storage]", string.Format(L_E_STORAGE_ENTRY_LOAD, indexName, ex.Message));
                    CLog.Error("[Storage]", ex.StackTrace);
                }
            }
            swLoad.Stop();
        }
        
        sw.Stop();
        double totalItemsPerSec = count > 0 ? (count * 1000.0) / sw.ElapsedMilliseconds : 0;
        CLog.Notice("[Storage]", string.Format(L_N_STORAGE_ENTRIES_LOADED, count, indexName, sw.ElapsedMilliseconds, totalItemsPerSec));
    }

    private static void CallParseMethods(object obj)
    {
        if (obj == null)
            return;

        Type type = obj.GetType();

        // Utiliser les delegates compilés - ~100× plus rapide que MethodInfo.Invoke()
        var cacheEntry = ReflectionCache.GetOrCreate(type);

        // Appeler ParseStats si la méthode existe
        if (cacheEntry.CompiledParseStats != null)
        {
            try
            {
                cacheEntry.CompiledParseStats(obj);
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PARSE_STATS, ex.Message));
            }
        }

        // Appeler ParseDamage si la méthode existe
        if (cacheEntry.CompiledParseDamage != null)
        {
            try
            {
                cacheEntry.CompiledParseDamage(obj);
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PARSE_DAMAGE, ex.Message));
            }
        }

        // Appeler ParseSpells si la méthode existe
        if (cacheEntry.CompiledParseSpells != null)
        {
            try
            {
                cacheEntry.CompiledParseSpells(obj);
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PARSE_SPELLS, ex.Message));
            }
        }

        // Appeler ParseSockets si la méthode existe
        if (cacheEntry.CompiledParseSockets != null)
        {
            try
            {
                cacheEntry.CompiledParseSockets(obj);
            }
            catch (Exception ex)
            {
                CLog.Error("[Storage]", string.Format(L_E_STORAGE_PARSE_SOCKETS, ex.Message));
            }
        }
    }


    public void LoadAdditionalData(string indexName, string formatString, string connectionString, int dbType)
    {
        base.Load(indexName, formatString, connectionString, dbType);
        SLogonSQL.SetConnectionString(connectionString, dbType);

        // Vérifiez que le type de base de données est défini
        if (SLogonSQL.DatabaseType == 0)
        {
            CLog.Error("[Storage]", "Database type is not set. Cannot load data.");
            return;
        }

        // Ouvrir une connexion en fonction du type de base de données
        using var connection = SLogonSQL.CreateConnection();
        connection.Open();

        int max = STORAGE_ARRAY_MAX;
        if (_storage.NeedsMax())
        {
            using (var command = SLogonSQL.CreateCommand($"SELECT MAX(entry) FROM {indexName}", connection))
            {
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    max = reader.GetInt32(0) + 1;
                    if (max > STORAGE_ARRAY_MAX)
                    {
                        CLog.Error("[Storage]", $"The table, '{indexName}', has a maximum entry of {max}, which is less {STORAGE_ARRAY_MAX}. Any items higher than {STORAGE_ARRAY_MAX} will not be loaded.");
                        max = STORAGE_ARRAY_MAX;
                    }
                }
            }
            _storage.Resetup(max);
        }

        int cols = formatString.Length;
        using (var command = SLogonSQL.CreateCommand($"SELECT * FROM {indexName}", connection))
        {
            using var reader = command.ExecuteReader();
            if (reader.FieldCount != cols)
            {
                if (reader.FieldCount > cols)
                {
                    CLog.Warning("[Storage]", $"Invalid format in {indexName} ({cols}/{reader.FieldCount}), loading anyway because we have enough data");
                }
                else
                {
                    CLog.Error("[Storage]", $"Invalid format in {indexName} ({cols}/{reader.FieldCount}), not enough data to proceed.");
                    return;
                }
            }

            while (reader.Read())
            {
                int entry = reader.GetInt32(0);
                T allocated = _storage.LookupEntryAllocate(entry);
                if (allocated != null)
                {
                    // Utiliser la version optimisée sans allocations de Field[]
                    LoadBlockFromReader(reader, allocated);
                }
            }
            CLog.Notice("[Storage]", $"{reader.RecordsAffected} entries loaded from table {indexName}.");
        }
    }

    public override void Reload()
    {
        CLog.Notice("[Storage]", $"Reloading database cache from `{_indexName}`...");

        // Vérifiez que le type de base de données est défini
        if (SLogonSQL.DatabaseType == 0)
        {
            CLog.Error("[Storage]", "Database type is not set. Cannot load data.");
            return;
        }

        // Ouvrir une connexion en fonction du type de base de données
        using var connection = SLogonSQL.CreateConnection();
        connection.Open();

        using (var command = SLogonSQL.CreateCommand($"SELECT MAX(entry) FROM {_indexName}", connection))
        {
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return;

            int max = reader.GetInt32(0);
            if (max == 0)
                return;

            if (_storage.NeedsMax())
            {
                if (max > STORAGE_ARRAY_MAX)
                    max = STORAGE_ARRAY_MAX;

                _storage.Resetup(max + 1);
            }
        }

        int cols = _formatString.Length;
        using (var command = SLogonSQL.CreateCommand($"SELECT * FROM {_indexName}", connection))
        {
            using var reader = command.ExecuteReader();
            if (reader.FieldCount != cols)
            {
                CLog.Error("[Storage]", $"Invalid format in {_indexName} ({cols}/{reader.FieldCount}).");
                return;
            }

            while (reader.Read())
            {
                int entry = reader.GetInt32(0);
                T allocated = _storage.LookupEntryAllocate(entry);
                if (allocated != null)
                {
                    // Utiliser la version optimisée sans allocations de Field[]
                    LoadBlockFromReader(reader, allocated);
                }
            }
        }
    }
}
