using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using YahnApp.Application.Interfaces;
using YahnApp.Application.Services;
using YahnApp.Infrastructure.Repositories;
using YahnApp.UI.ViewModels;
using YahnApp.UI.Views;
using Microsoft.EntityFrameworkCore;
using YahnApp.Infrastructure.Data;

namespace YahnApp.UI;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var carpetaDatos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YahnApp");
        Directory.CreateDirectory(carpetaDatos);
            
        var rutaArchivo = Path.Combine(carpetaDatos, "yse.db");
            
        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={rutaArchivo}"), ServiceLifetime.Transient);

        services.AddTransient<IClienteRepository, ClienteRepository>();
        services.AddTransient<ClienteService>();

        services.AddTransient<ClientesViewModel>();
        services.AddTransient<MainViewModel>();
            
        var provider = services.BuildServiceProvider();
        var cliente = provider.GetRequiredService<ClienteService>();

        using (var db = provider.GetRequiredService<AppDbContext>())
        {
            db.Database.Migrate();
        }
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}