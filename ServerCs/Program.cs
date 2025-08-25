using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.System.Com;
using Windows.Win32.UI.WindowsAndMessaging;

namespace ComServerSample
{
	public unsafe class Program
	{
		private static int Main(string[] args)
		{
			//winrt::init_apartment();
			PInvoke.CoInitializeEx(COINIT.COINIT_MULTITHREADED);

			//RegisterClassFactory<ServerInfo, factory_implementation::ServerInfo>();
			IServerInfo.Default = IServerInfo.Create();
			RegisterClassFactory();

			void* @event = null;

			//std::wstringstream() >> @event;
			nint.TryParse(args[0], out nint eventPtr);
			@event = (void*)eventPtr;

			if (@event is not null) PInvoke.SetEvent((HANDLE)@event);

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

		private static void RegisterClassFactory()
		{
			Guid clsid = AcidHash.clsid_hash_of<IServerInfo>();

			uint cookie = 0;
			PInvoke.CoRegisterClassObject(
				&clsid,
				(IUnknown*)IServerInfo.Default,
				CLSCTX.CLSCTX_LOCAL_SERVER,
				REGCLS.REGCLS_MULTIPLEUSE | REGCLS.REGCLS_AGILE,
				&cookie);
		}
	}
}
