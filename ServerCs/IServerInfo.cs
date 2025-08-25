using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;

namespace ComServerSample
{
	public unsafe struct IServerInfo
	{
		private static readonly void** _lpVtblStatic = PopulateVTable();

		public static IServerInfo* Default { get; internal set; }

		void** _lpVtbl;
		private volatile int _refCount;

		public static IServerInfo* Create()
		{
			IServerInfo* operationsSink = (IServerInfo*)NativeMemory.Alloc((nuint)sizeof(IServerInfo));
			operationsSink->_lpVtbl = _lpVtblStatic;
			operationsSink->_refCount = 1;

			return operationsSink;
		}

		private static void** PopulateVTable()
		{
			void** vtbl = (void**)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(IServerInfo), sizeof(void*) * 19);
			vtbl[0] = (delegate* unmanaged<IServerInfo*, Guid*, void**, HRESULT>)&Vtbl.QueryInterface;
			vtbl[1] = (delegate* unmanaged<IServerInfo*, int>)&Vtbl.AddRef;
			vtbl[2] = (delegate* unmanaged<IServerInfo*, int>)&Vtbl.Release;
			vtbl[3] = (delegate* unmanaged<IServerInfo*, uint>)&Vtbl.ProcessId;
			vtbl[4] = (delegate* unmanaged<IServerInfo*, ProcessIntegrityLevel>)&Vtbl.IntegrityLevel;

			return vtbl;
		}

		private static class Vtbl
		{
			[UnmanagedCallersOnly]
			public static HRESULT QueryInterface(IServerInfo* @this, Guid* riid, void** ppv)
			{
				if (ppv is null) return HRESULT.E_POINTER;

				Guid.TryParse("{00000000-0000-0000-C000-000000000046}", out Guid IID_IUnknown);
				Guid.TryParse("{41EA283A-C597-47CD-8C3A-93EFC3C4E525}", out Guid IID_IServerInfo);

				if (riid->Equals(IID_IUnknown) || riid->Equals(IID_IServerInfo))
				{
					Interlocked.Increment(ref @this->_refCount);
					*ppv = @this;
					return HRESULT.S_OK;
				}

				return HRESULT.E_NOINTERFACE;
			}

			[UnmanagedCallersOnly]
			public static int AddRef(IServerInfo* @this)
			{
				return Interlocked.Increment(ref @this->_refCount);
			}

			[UnmanagedCallersOnly]
			public static int Release(IServerInfo* @this)
			{
				int newRefCount = Interlocked.Decrement(ref @this->_refCount);
				if (newRefCount is 0) NativeMemory.Free(@this);
				return newRefCount;
			}

			[UnmanagedCallersOnly]
			public static uint ProcessId(IServerInfo* @this)
			{
				return @this->ProcessId();
			}

			[UnmanagedCallersOnly]
			public static ProcessIntegrityLevel IntegrityLevel(IServerInfo* @this)
			{
				return @this->IntegrityLevel();
			}
		}

		public uint ProcessId()
		{
			return PInvoke.GetCurrentProcessId();
		}

		public ProcessIntegrityLevel IntegrityLevel()
		{
			return IntegrityHelper.GetProcessIntegrityLevel();
		}
	}
}
