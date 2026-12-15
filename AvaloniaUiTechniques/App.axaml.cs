using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaUiTechniques.ViewModels;
using AvaloniaUiTechniques.Views;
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
		// Dependency Injection stuff
		var services = new ServiceCollection();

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