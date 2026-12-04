/*
 * Wow Arbonne Ascent Development MMORPG Server
 * Copyright (C) 2007-2025 WAAD Team <https://arbonne.games-rpg.net/>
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
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;

namespace WaadShared.Auth;

public class Sha3Hash : IDisposable
{
    private readonly IncrementalHash nativeSha3;
    private readonly Sha3Digest managedSha3;
    private readonly byte[] mDigest = new byte[32];
    private bool _disposed = false;

    public Sha3Hash()
    {
        if (SHA3_256.IsSupported)
            nativeSha3 = IncrementalHash.CreateHash(HashAlgorithmName.SHA3_256);
        else
            managedSha3 = new Sha3Digest(256);
    }

    ~Sha3Hash()
    {
        Dispose(false);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                nativeSha3?.Dispose();
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void UpdateData(string str)
    {
        ArgumentNullException.ThrowIfNull(str);

        byte[] data = Encoding.UTF8.GetBytes(str);
        UpdateData(data, data.Length);
    }

    public void UpdateData(byte[] data, int len)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (len < 0 || len > data.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(len));
        }

        if (nativeSha3 != null)
            nativeSha3.AppendData(data, 0, len);
        else
            managedSha3.BlockUpdate(data, 0, len);
    }

    public void FinalizeHash()
    {
        if (nativeSha3 != null)
        {
            byte[] digest = nativeSha3.GetHashAndReset();
            Buffer.BlockCopy(digest, 0, mDigest, 0, mDigest.Length);
        }
        else
        {
            managedSha3.DoFinal(mDigest, 0);
        }
    }

    public byte[] GetDigest()
    {
        return (byte[])mDigest.Clone();
    }
}
