global using static global::Windows.Win32.ManualMacros;
using System.Runtime.CompilerServices;
using Windows.Win32.Foundation;

namespace Windows.Win32
{
    internal static class ManualMacros
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool SUCCEEDED(HRESULT hr)
		{
			return hr >= 0;
		}

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool FAILED(HRESULT hr)
		{
			return hr < 0;
		}
	}
}
