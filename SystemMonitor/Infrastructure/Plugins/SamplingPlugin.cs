using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SystemMonitor.Application.Interfaces;
using SystemMonitor.Application.Services;
using SystemMonitor.Domain.Entities;
using SystemMonitor.Infrastructure.Plugins.Configuration;

namespace SystemMonitor.Infrastructure.Plugins
{
	internal class SamplingPlugin : BaseMonitorPlugin
	{
		private readonly int _Interval;
		private readonly SamplingPluginSettings _Settings;
		private readonly int _FileLoggingInterval;
		private List<SystemResource> _samples = new List<SystemResource>();
		public SamplingPlugin(ILogger<SamplingPlugin> logger, FileLoggingPlugin fileLoggingPlugin, int fileLoggingInterval, SamplingPluginSettings pluginSettings) : base(logger) 
		{ 
			_fileLoggingPlugin = fileLoggingPlugin;
			_Settings = pluginSettings;
			_FileLoggingInterval = fileLoggingInterval;
			
		}
		public override string Name => "SamplingPliugin";

		public override string Description => "Sampling plugin";

		FileLoggingPlugin _fileLoggingPlugin;
		protected override async Task OnProcessUpdateAsync(SystemResource systemResource, CancellationToken cancellationToken = default)
		{
			int Interval = _Settings.Interval;
			int numOfSamples = Interval / (_FileLoggingInterval * 1000);
			_samples.Add(systemResource);
			if (_samples.Count == numOfSamples)
			{
				//await _fileLoggingPlugin.ProcessUpdateAsync(systemResource, cancellationToken);
				await _fileLoggingPlugin.ProcessAverageAsync(new SystemResourceAverage
				{
					AverageCpuUsagePercentage = CalculateAverageCpuUsage(),
					AverageMemoryUsageMB = CalculateAverageMemoryUsage(),
					AverageDiskUsageGB = CalculateAverageDiskUsage()
				}, cancellationToken);
				_samples.Clear();
			}
		}


		private double CalculateAverageCpuUsage()
		{
			return _samples.Average(s => s.CpuUsagePercentage);
		}

		private double CalculateAverageMemoryUsage()
		{
			return _samples.Average(s => s.TotalMemoryMB - s.AvailableMemoryMB);
		}
		private double CalculateAverageDiskUsage()
		{
			return _samples.Average(s => s.TotalDiskSpaceGB - s.AvailableDiskSpaceGB);
		}
	}
}
