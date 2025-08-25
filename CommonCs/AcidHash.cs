using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Windows.Win32.Foundation;

namespace ComServerSample
{
	public unsafe static class AcidHash
	{
		public static Guid clsid_hash_of<T>()
		{
			//constexpr const wchar_t* const name = winrt::name_of<T>().data();
			var name = nameof(T);

			//constexpr auto hash = _AcidHash::MD5(name);
			var inputBytes = Encoding.UTF8.GetBytes(name);
			byte[] hashBytes = MD5.HashData(inputBytes);

			//constexpr auto clsid = std::bit_cast<GUID>(hash);
			return MemoryMarshal.Read<Guid>(hashBytes);
		}

		public static Guid clsid_hash_of(PCWSTR name)
		{
			//auto hash = _AcidHash::MD5(name);
			var inputBytes = Encoding.UTF8.GetBytes(new string((char*)name));
			byte[] hashBytes = MD5.HashData(inputBytes);

			//return std::bit_cast<GUID>(hash);
			return MemoryMarshal.Read<Guid>(hashBytes);
		}
	}
}
