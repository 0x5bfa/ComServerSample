using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security;

namespace ComServerSample
{
    internal unsafe static class IntegrityHelper
	{
		public static ProcessIntegrityLevel GetProcessIntegrityLevel()
		{
			var ret = ProcessIntegrityLevel.Medium;

			HANDLE token = default;
			if (PInvoke.OpenProcessToken(PInvoke.GetCurrentProcess(), TOKEN_ACCESS_MASK.TOKEN_QUERY, &token))
			{
				uint dwSize = 0;
				TOKEN_MANDATORY_LABEL* integrityLevel = (TOKEN_MANDATORY_LABEL*)NativeMemory.AllocZeroed(84 /*TOKEN_INTEGRITY_LEVEL_MAX_SIZE*/);
				if (PInvoke.GetTokenInformation(token, TOKEN_INFORMATION_CLASS.TokenIntegrityLevel, integrityLevel, 84 /*TOKEN_INTEGRITY_LEVEL_MAX_SIZE*/, &dwSize))
				{
					var sid = integrityLevel->Label.Sid;
					var level = *PInvoke.GetSidSubAuthority(sid, (uint)*PInvoke.GetSidSubAuthorityCount(sid) - 1);

					if (level <= PInvoke.SECURITY_MANDATORY_LOW_RID)
						ret = ProcessIntegrityLevel.Low;
					else if (level >= PInvoke.SECURITY_MANDATORY_HIGH_RID)
						ret = ProcessIntegrityLevel.High;
				}
			}

			PInvoke.CloseHandle(token);

			return ret;
		}
	}
}
