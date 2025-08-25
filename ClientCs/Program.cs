using System;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Security;
using Windows.Win32.System.Com;
using Windows.Win32.System.JobObjects;
using Windows.Win32.System.Threading;
using Windows.Win32.System.WinRT;
using WinRT;

namespace ComServerSample
{
	public unsafe class Program
	{
		private static nint g_RoGetActivationFactory = default;

		public static int Main(string[] args)
		{
			if (!InitializeHooks())
				return 1;

            //winrt::init_apartment();
            PInvoke.RoInitialize(RO_INIT_TYPE.RO_INIT_MULTITHREADED);

            HANDLE hJob = CreateClientJob();
			if (hJob.IsNull) return 1;
			if (!InitializeServer(hJob)) return 1;

			Console.WriteLine($"Client PID: {PInvoke.GetCurrentProcessId()}");
			Console.WriteLine($"Server PID: {ServerInfo.ProcessId}");
			Console.WriteLine($"Client Integrity Level: {EnumHelper.to_string(IntegrityHelper.GetProcessIntegrityLevel())}");
			Console.WriteLine($"Server Integrity Level: {EnumHelper.to_string(ServerInfo.IntegrityLevel)}");

			PInvoke.CloseHandle(hJob);

			return 0;
		}

		private static BOOL InitializeHooks()
		{
			HMODULE mod = default;

			fixed (char* pwszComBaseDll = "combase.dll")
				mod = PInvoke.LoadLibrary(pwszComBaseDll);

			if (mod.IsNull) return BOOL.FALSE;

			fixed (byte* pszRoGetActivationFactory = Encoding.Default.GetBytes("RoGetActivationFactory"))
                g_RoGetActivationFactory = PInvoke.GetProcAddress(mod, (PCSTR)pszRoGetActivationFactory);

			if (g_RoGetActivationFactory is 0) return BOOL.FALSE;

			delegate* unmanaged[Stdcall]<HSTRING, Guid*, void**, HRESULT> hookProc = &RoGetActivationFactoryHook;

			Microsoft.Detours.PInvoke.DetourTransactionBegin();
			Microsoft.Detours.PInvoke.DetourUpdateThread(PInvoke.GetCurrentThread());
			Microsoft.Detours.PInvoke.DetourAttach((void**)Unsafe.AsPointer(ref g_RoGetActivationFactory), hookProc);

			return Microsoft.Detours.PInvoke.DetourTransactionCommit() == (int)WIN32_ERROR.NO_ERROR;
		}

		[UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
		private static HRESULT RoGetActivationFactoryHook(HSTRING activatableClassId, Guid* iid, void** factory)
		{
			if (g_RoGetActivationFactory is not 0)
			{
				HRESULT result;
				if (FAILED(result = ((delegate* unmanaged[Stdcall]<HSTRING, Guid*, void**, HRESULT>)g_RoGetActivationFactory)(activatableClassId, iid, factory)))
				{
					var clsid = AcidHash.clsid_hash_of(MarshalString.FromAbiUnsafe(activatableClassId));
					return PInvoke.CoGetClassObject(&clsid, CLSCTX.CLSCTX_LOCAL_SERVER, null, iid, factory);
				}

				return result;
			}

			return HRESULT.E_FAIL;
		}

		private static HANDLE CreateClientJob()
		{
			HANDLE hJob = PInvoke.CreateJobObject(null, default(PCWSTR));

			JOBOBJECT_EXTENDED_LIMIT_INFORMATION info = default;
			info.BasicLimitInformation.LimitFlags = JOB_OBJECT_LIMIT.JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE;

			PInvoke.SetInformationJobObject(hJob, JOBOBJECTINFOCLASS.JobObjectExtendedLimitInformation, &info, (uint)sizeof(JOBOBJECT_EXTENDED_LIMIT_INFORMATION));
			return hJob;
		}

		private static BOOL InitializeServer(HANDLE hJob)
		{
			if (hJob.IsNull) return false;

			SECURITY_ATTRIBUTES security = default;
			security.nLength = (uint)sizeof(SECURITY_ATTRIBUTES);
			security.bInheritHandle = true;

			HANDLE @event = PInvoke.CreateEvent(&security, true, false, null);
			if (@event.IsNull) return false;

			char* clientPath = stackalloc char[(int)PInvoke.MAX_PATH];
			PInvoke.GetModuleFileName(HMODULE.Null, clientPath, PInvoke.MAX_PATH);

			//auto serverPath = std::filesystem::path(clientPath).parent_path() / L"..\\Server\\";
			//string serverPath = Path.Combine(Directory.GetParent(new(clientPath))!.FullName, @"..\Server\");

			string path = Directory.GetParent(new(clientPath))!.FullName;

			//std::wstringstream cmd;
			//cmd << serverPath.c_str() << L"Server.exe " << reinterpret_cast<std::size_t>(event);
			string cmd = Path.Combine(path, "ServerCs.exe") + " " + ((nuint)@event.Value).ToString();

			STARTUPINFOW si = default;
			si.cb = (uint)sizeof(STARTUPINFOW);
			PROCESS_INFORMATION pi;

			BOOL result = default;

			fixed (char* pwszPath = path, pwszCmd = cmd)
			{
				result = PInvoke.CreateProcess(null, pwszCmd, null, null, BOOL.TRUE, PROCESS_CREATION_FLAGS.CREATE_SUSPENDED, null, pwszPath, &si, &pi);
				if (result)
				{
					result = PInvoke.AssignProcessToJobObject(hJob, pi.hProcess);
					if (result)
					{
						result = unchecked(PInvoke.ResumeThread(pi.hThread)) is not unchecked((uint)-1);
						if (!result)
						{
							PInvoke.TerminateProcess(pi.hProcess, 0);
							PInvoke.CloseHandle(pi.hProcess);
							PInvoke.CloseHandle(pi.hThread);
						}
					}

					PInvoke.WaitForSingleObject(@event, PInvoke.INFINITE);
				}
			}

			PInvoke.CloseHandle(@event);

			return result;
		}
	}
}
