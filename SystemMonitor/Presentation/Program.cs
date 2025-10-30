using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemMonitor.Application.Interfaces;
using SystemMonitor.Application.Services;
using SystemMonitor.Domain.Interfaces;
using SystemMonitor.Infrastructure.Repositories.Factories;
using SystemMonitor.Infrastructure.Services;
using SystemMonitor.Infrastructure.Plugins;
using SystemMonitor.Infrastructure.Plugins.Configuration;

namespace SystemMonitor.Presentation;

/// <summary>
/// Main program class for the System Monitor application.
/// Monitors CPU, memory, and disk usage in real-time with 5-second intervals.
/// </summary>
internal class Program
{
	/// <summary>
	/// Entry point of the application.
	/// </summary>
	/// <param name="args">Command line arguments.</param>
	/// <returns>Exit code (0 for success, non-zero for error).</returns>
	static async Task<int> Main(string[] args)
	{
		try
		{
			var platformInfo = SystemResourceRepositoryFactory.GetPlatformSupportInfo();

			Console.WriteLine("System Monitor Starting...");
			Console.WriteLine($"Platform: {platformInfo.PlatformName}");
			Console.WriteLine($"Support Status: {(platformInfo.IsFullySupported ? "Full Support" : "Not Supported")}");
			Console.WriteLine("Press Ctrl+C to stop monitoring");
			Console.WriteLine();

			// Create and configure the host with dependency injection
			using var host = CreateHostBuilder(args).Build();

			// Register plugins
			RegisterPlugins(host.Services);

			// Get the monitoring service
			var monitorService = host.Services.GetRequiredService<ISystemMonitorAppService>();

			// Set up cancellation token for graceful shutdown
			using var cancellationTokenSource = new CancellationTokenSource();
			Console.CancelKeyPress += (_, e) =>
			{
				e.Cancel = true;
				cancellationTokenSource.Cancel();
			};

			// Read monitoring interval from configuration
			var configuration = host.Services.GetRequiredService<IConfiguration>();
			var monitoringIntervalSeconds = GetMonitoringInterval(configuration);

			// Start monitoring with the configured interval
			var monitoringInterval = TimeSpan.FromSeconds(monitoringIntervalSeconds);
			await monitorService.StartMonitoringAsync(monitoringInterval, cancellationTokenSource.Token);

			return 0;
		}
		catch (OperationCanceledException)
		{
			Console.WriteLine("\nSystem Monitor stopped by user.");
			return 0;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"\nCritical error: {ex.Message}");
			Console.WriteLine("Press any key to exit...");
			Console.ReadKey();
			return 1;
		}
	}

    /// <summary>
    /// Creates and configures the host builder with dependency injection and logging.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    /// <returns>Configured host builder.</returns>
    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                // Add JSON configuration
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true);
                config.AddEnvironmentVariables();
                config.AddCommandLine(args);
            })
            .ConfigureServices((context, services) =>
            {
                // Register platform-specific system resource repository using factory
                services.AddScoped<ISystemResourceRepository>(serviceProvider =>
                    SystemResourceRepositoryFactory.CreateRepository(serviceProvider));
                
                // Register application services
                services.AddScoped<ISystemMonitorAppService, SystemMonitorAppService>();
                services.AddScoped<ISystemResourceDisplayService, ConsoleSystemResourceDisplayService>();
                services.AddSingleton<IPluginManager, PluginManager>();

                // Register HTTP client for REST API plugin
                services.AddHttpClient<RestApiPlugin>();

                // Configure plugin settings
                services.Configure<RestApiPluginSettings>(
                    context.Configuration.GetSection("RestApiPlugin"));
                services.Configure<SamplingPluginSettings>(
                    context.Configuration.GetSection("SamplingPlugin"));
			})
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                // Only add console logging but suppress all levels to avoid noise
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Critical); // Only critical errors will be shown
                
                // Suppress specific loggers completely
                logging.AddFilter("Microsoft", LogLevel.None);
                logging.AddFilter("System", LogLevel.None);
                logging.AddFilter("SystemMonitor", LogLevel.None);
            });

	/// <summary>
	/// Registers plugins with the plugin manager.
	/// </summary>
	/// <param name="services">The service provider.</param>
	private static void RegisterPlugins(IServiceProvider services)
	{
		var pluginManager = services.GetRequiredService<IPluginManager>();
		var loggerFactory = services.GetRequiredService<ILoggerFactory>();
		var configuration = services.GetRequiredService<IConfiguration>();

		// Register the file logging plugin
		var fileLoggingPlugin = new FileLoggingPlugin(
			loggerFactory.CreateLogger<FileLoggingPlugin>());

		pluginManager.RegisterPlugin(fileLoggingPlugin);

		// Register the REST API plugin
		var restApiSettings = new RestApiPluginSettings();
		configuration.GetSection("RestApiPlugin").Bind(restApiSettings);

		// Only register the REST API plugin if an endpoint URL is configured
		if (!string.IsNullOrWhiteSpace(restApiSettings.ApiEndpointUrl))
		{
			var httpClientFactory = services.GetRequiredService<IHttpClientFactory>();
			var httpClient = httpClientFactory.CreateClient(nameof(RestApiPlugin));

			var restApiPlugin = new RestApiPlugin(
				loggerFactory.CreateLogger<RestApiPlugin>(),
				httpClient,
				restApiSettings);

			//pluginManager.RegisterPlugin(restApiPlugin);
		}

		// Register the Sampling plugin

		var samplingPluginSettings = new SamplingPluginSettings();
		configuration.GetSection("SamplingPlugin").Bind(samplingPluginSettings);

		// Ensure configuration values are read correctly
		//var monitoringIntervalSeconds = configuration.GetValue<int?>("Console:Interval") ?? 10;
		var fileLoggingInterval = GetMonitoringInterval(configuration);

		var samplingPlugin = new SamplingPlugin(loggerFactory.CreateLogger<SamplingPlugin>(), fileLoggingPlugin, fileLoggingInterval, samplingPluginSettings);
		pluginManager.RegisterPlugin(samplingPlugin);
	}

	/// <summary>  
	/// Reads the monitoring interval from the nested Logging section in appsettings.json.  
	/// </summary>  
	/// <param name="configuration">The application configuration.</param>  
	/// <returns>The monitoring interval in seconds.</returns>  
	private static int GetMonitoringInterval(IConfiguration configuration)
	{
		// Use the GetSection method to navigate to the nested Logging:Console:Interval section  
		var loggingSection = configuration.GetSection("Logging:Console");
		return loggingSection.GetValue<int>("Interval", 10); // Default to 10 seconds if not found  
	}
}