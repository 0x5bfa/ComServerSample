using Windows.Win32;

namespace ComServerSample
{
    public enum ProcessIntegrityLevel
    {
        Low,
        Medium,
        High
    };

    public sealed class ServerInfo
    {
        public static uint ProcessId { get => PInvoke.GetCurrentProcessId(); }

        public static ProcessIntegrityLevel IntegrityLevel { get => IntegrityHelper.GetProcessIntegrityLevel(); }
    }
}
