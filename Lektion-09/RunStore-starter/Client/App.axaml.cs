using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Data;
using Client.Helpers;
using Client.ViewModels;
using Client.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Client;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddServices();

        // Hämtar anslutningsträngen och skikcar till runstoredbcontext.
        // behöver tillgång till user-secrets
        // behöver till gång till serviceappbuilder
        // Avlonia har bara sin egna

        //Steg 1: Skapa en dotnet applicationbuilder - skapa en instans
        // nuget Extensions.Hosting
        var builder = Host.CreateApplicationBuilder();
        // nu har vi tag i user secrets
        // tilgång till klassen config
        // som i sin tur har tillgång till AddUserSecrets
        // Lägg till stöd för userSecrets.
                                            // tillgång till det program som körs
                                            //upptäcker id i csporj och kan läsa upp det som finns på disken
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        // hömta anslutnigssträngen som finns i user-sercrets

        var connectionString= builder.Configuration.GetConnectionString("pgsql");

        // steg 4: lägg till vårt runstoredbcontext som en singelton.
        collection.AddDbContext<RunStoreDbContext>(o =>
        {
            o.UseNpgsql(connectionString);
            o.LogTo(Console.WriteLine,LogLevel.Information);
        }

        );

        var serviceProvider = collection.BuildServiceProvider();
        var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = vm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}