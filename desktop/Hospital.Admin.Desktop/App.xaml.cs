using System.Windows;
using Hospital.Admin.Desktop.Services;
using Hospital.Admin.Desktop.ViewModels;
using Hospital.Admin.Desktop.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Hospital.Admin.Desktop;

public partial class App : Application
{
    private readonly IHost _host = Host.CreateDefaultBuilder()
        .ConfigureAppConfiguration((context, config) => config.SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", false).AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", true))
        .ConfigureLogging(logging => logging.AddDebug())
        .ConfigureServices((context, services) =>
        {
            services.Configure<DesktopOptions>(context.Configuration.GetSection("Desktop"));
            services.AddSingleton<TokenStore>(); services.AddSingleton<SessionEvents>();
            services.AddTransient<AuthHeaderHandler>();
            services.AddHttpClient("HospitalApi", (sp, client) =>
            {
                var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<DesktopOptions>>().Value;
                client.BaseAddress = new Uri(options.BackendBaseUrl); client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
                client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            }).AddHttpMessageHandler<AuthHeaderHandler>();
            services.AddSingleton<IAuthenticationService, AuthenticationService>(); services.AddSingleton<IHospitalApi, HospitalApi>();
            services.AddSingleton<NavigationService>(); services.AddSingleton<LoginViewModel>(); services.AddSingleton<ShellViewModel>();
            services.AddTransient<LoginWindow>(); services.AddTransient<MainWindow>();
        }).Build();

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e); await _host.StartAsync(); _host.Services.GetRequiredService<ILogger<App>>().LogInformation("Hospital Admin Desktop started");
        DispatcherUnhandledException += (_, args) => { MessageBox.Show("An unexpected error occurred. Please try again.", "Hospital Admin", MessageBoxButton.OK, MessageBoxImage.Error); args.Handled = true; };
        _host.Services.GetRequiredService<NavigationService>().ShowLogin();
    }
    protected override async void OnExit(ExitEventArgs e) { await _host.StopAsync(); _host.Dispose(); base.OnExit(e); }
}
