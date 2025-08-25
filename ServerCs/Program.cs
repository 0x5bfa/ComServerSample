using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.System.Com;
using Windows.Win32.System.WinRT;
using Windows.Win32.UI.WindowsAndMessaging;

namespace ComServerSample
{
	public unsafe class Program
	{
		static List<nint> factoryMap = new();
		static Dictionary<nint, string> typeMap = new();

        private static int Main(string[] args)
		{
			//winrt::init_apartment();
			PInvoke.RoInitialize(RO_INIT_TYPE.RO_INIT_MULTITHREADED);

			//RegisterClassFactory<ServerInfo, factory_implementation::ServerInfo>();
			RegisterClassFactory<ServerInfo>();

			//std::wstringstream() >> @event;
			nint.TryParse(args[0], out nint eventPtr);

			if (eventPtr is not 0) PInvoke.SetEvent((HANDLE)eventPtr);

			MSG msg;
			BOOL ret;
			while ((ret = PInvoke.GetMessage(&msg, HWND.Null, 0, 0)) != 0)
			{
				if (ret == -1)
					break;

				PInvoke.TranslateMessage(&msg);
				PInvoke.DispatchMessage(&msg);
			}

			return 0;
		}

		[UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
        private static int GetRuntimeClassNameHook(IInspectable* @this, void** className)
		{
			if (className is null)
				return HRESULT.E_POINTER;

            HRESULT result = HRESULT.S_OK;
			IActivationFactory* factory = default;
			if (FAILED(result = @this->QueryInterface(out factory)))
				return result;

			*className = (void*)WinRT.MarshalString.FromManaged(typeMap[(nint)factory]);
            factory->Release();
			return result;
        }

        private static void RegisterClassFactory<T>()
		{
			Guid clsid = AcidHash.clsid_hash_of<T>();
			var factory = (IUnknown*)WinRT.Module.GetActivationFactory(typeof(T).FullName);
            typeMap.TryAdd((nint)factory, typeof(T).FullName!);

            var vtbl = *(void***)factory;
			var GetRuntimeClassName = vtbl[4];

            if (!factoryMap.Contains((nint)GetRuntimeClassName))
			{
				factoryMap.Add((nint)GetRuntimeClassName);

                Microsoft.Detours.PInvoke.DetourTransactionBegin();
                Microsoft.Detours.PInvoke.DetourUpdateThread(PInvoke.GetCurrentThread());
                Microsoft.Detours.PInvoke.DetourAttach(&GetRuntimeClassName, (delegate* unmanaged[Stdcall]<IInspectable*, void**, int>)&GetRuntimeClassNameHook);
				Microsoft.Detours.PInvoke.DetourTransactionCommit();
            }

            uint cookie = 0;
			PInvoke.CoRegisterClassObject(
				&clsid,
				factory,
				CLSCTX.CLSCTX_LOCAL_SERVER,
				REGCLS.REGCLS_MULTIPLEUSE,
				&cookie);

            factory->Release();
        }
	}
}
