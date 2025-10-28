namespace SystemMonitor.Infrastructure.Plugins
{
	public class SystemResourceAverage
	{
		public double AverageCpuUsagePercentage { get; set; }
		public double AverageMemoryUsageMB { get; set; }
		public double AverageDiskUsageGB { get; set; }
	}
}