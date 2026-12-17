using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaUiTechniques.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;

namespace AvaloniaUiTechniques.Views;

public partial class MainWindow : Window
{
	public MainWindow()
	{
		InitializeComponent();
	}

	public MainWindow(IServiceProvider serviceProvider)
	{
		InitializeComponent();

		// Dependency Injection stuff
		TempConvertControl.Content = serviceProvider.GetRequiredService<TemperatureConverterView>();
		ToDoListControl.Content = serviceProvider.GetRequiredService<ToDoListView>();

		DataContext = serviceProvider.GetRequiredService<MainViewModel>();
	}
}