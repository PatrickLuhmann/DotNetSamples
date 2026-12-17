using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaUiTechniques.ViewModels;
using AvaloniaUiTechniques.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaUiTechniques;

public partial class App : Application
{
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		System.Diagnostics.Trace.WriteLine("App.OnFrameworkInializationCompleted: ENTER");

		// Get the build environment from the environment variable.
		var buildEnv = Environment.GetEnvironmentVariable("BUILD_ENVIRONMENT");

		// Create the path to the directory that will hold the ToDoList sample database file.
		string dbPath = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"NerdyNeutrino",
			"DotNetSamples");
		if (buildEnv == "Development")
			dbPath = Path.Combine(dbPath, ".development");

		// If this directory does not exist, create it.
		if (!Directory.Exists(dbPath))
		{
			System.Diagnostics.Trace.WriteLine($"Directory {dbPath} does not exist. Creating it.");
			Directory.CreateDirectory(dbPath);
		}
		else
		{
			System.Diagnostics.Trace.WriteLine($"Directory {dbPath} already exists.");
		}

		// Add name of database file to create full path.
		dbPath = Path.Combine(dbPath, "todolist.db");
		System.Diagnostics.Trace.WriteLine($"  Database: {dbPath}");

		// Dependency Injection stuff
		var services = new ServiceCollection();

		// Add DbContextFactory
		services.AddDbContextFactory<ToDoListContext>(options => options.UseSqlite($"Data Source={dbPath}"));

		// ViewModels
		services.AddSingleton<MainViewModel>();
		services.AddSingleton<TemperatureConverterViewModel>();
		services.AddSingleton<ToDoListViewModel>();

		// Views
		services.AddTransient<MainWindow>();
		services.AddTransient<TemperatureConverterView>();
		services.AddTransient<ToDoListView>();

		var provider = services.BuildServiceProvider();

		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			desktop.MainWindow = provider.GetRequiredService<MainWindow>();
		}

		base.OnFrameworkInitializationCompleted();
	}
}