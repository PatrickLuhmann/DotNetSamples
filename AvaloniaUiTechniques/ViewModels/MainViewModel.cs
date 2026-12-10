using AvaloniaUiTechniques.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Dynamic;

namespace AvaloniaUiTechniques.ViewModels;

public partial class MainViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial string Greeting { get; set; } = "Welcome to Avalonia!";

	// Temperature Control sample
	public TemperatureConverterViewModel TempControlSample { get; set; }

	// To Do List sample
	public ToDoListViewModel ToDoListSample { get; set; }

	public MainViewModel()
	{
		TempControlSample = new();
		ToDoListSample = new();
	}
}
