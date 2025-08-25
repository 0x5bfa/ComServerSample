using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace ComServerSample
{
	internal unsafe static class AcidHash
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid clsid_hash_of<T>() => clsid_hash_of(typeof(T).FullName);

        public static Guid clsid_hash_of(ReadOnlySpan<char> name)
		{
			Guid guid = Guid.Empty;
            MD5.HashData(MemoryMarshal.AsBytes(name), MemoryMarshal.CreateSpan(ref Unsafe.As<Guid, byte>(ref guid), sizeof(Guid)));

			return guid;
		}
	}
}
