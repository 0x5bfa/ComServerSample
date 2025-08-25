namespace ComServerSample
{
    internal static class EnumHelper
	{
		public static string to_string(ProcessIntegrityLevel e)
		{
			return e switch
			{
				ProcessIntegrityLevel.Low => "Low IL",
				ProcessIntegrityLevel.Medium => "Medium IL",
				ProcessIntegrityLevel.High => "High IL",
				_ => "Unknown IL",
			};
		}
	}
}
