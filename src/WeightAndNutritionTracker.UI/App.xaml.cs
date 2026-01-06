using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WeightAndNutritionTracker.Core.Interfaces;
using WeightAndNutritionTracker.Data.Context;
using WeightAndNutritionTracker.Data.Repositories;
using WeightAndNutritionTracker.Data.Services;
using WeightAndNutritionTracker.UI.ViewModels;

namespace WeightAndNutritionTracker.UI;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;
    public static IServiceProvider? ServiceProvider { get; private set; }


    public App()
    {
        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
    }

    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        var errorMessage = $"Unhandled exception: {e.Exception.Message}\n\nStack trace:\n{e.Exception.StackTrace}";
        
        // Use our custom message box with selectable text
        var messageBox = new Views.MessageBoxView(errorMessage, "Error");
        messageBox.ShowDialog();
        
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var ex = e.ExceptionObject as Exception;
        var errorMessage = $"Fatal unhandled exception: {ex?.Message}\n\nStack trace:\n{ex?.StackTrace}";
        
        var messageBox = new Views.MessageBoxView(errorMessage, "Fatal Error");
        messageBox.ShowDialog();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
        ServiceProvider = _serviceProvider; // Add this line

        // Initialize database
        InitializeDatabase();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        mainWindow.DataContext = mainViewModel;

        // Initialize MessageBoxHelper with the status bar
        Helpers.MessageBoxHelper.Initialize(mainViewModel.StatusBar);


        mainWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Get database path
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "data", "tracker.db");
        var fullDbPath = Path.GetFullPath(dbPath);
        
        // Ensure data directory exists
        var dataDir = Path.GetDirectoryName(fullDbPath);
        if (!Directory.Exists(dataDir))
        {
            Directory.CreateDirectory(dataDir!);
        }

        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={fullDbPath}"));

        // Register repositories
        services.AddScoped<IWeightObservationRepository, WeightObservationRepository>();
        services.AddScoped<IFoodBlotterRepository, FoodBlotterRepository>();
        services.AddScoped<IMacronutrientRepository, MacronutrientRepository>();
        services.AddScoped<UserRepository>();

        // Register services
        services.AddScoped<IDataExportService, CsvExportService>();

        // Register ViewModels
        services.AddTransient<MainViewModel>();

        // Register Views
        services.AddTransient<MainWindow>();
    }

    private void InitializeDatabase()
    {
        using var scope = _serviceProvider!.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        // Create database if it doesn't exist
        context.Database.EnsureCreated();
        
        // Optionally seed with a default user if none exists
        if (!context.Users.Any())
        {
            context.Users.Add(new Core.Models.User
            {
                Username = "DefaultUser",
                CreatedDate = DateTime.Now
            });
            context.SaveChanges();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}