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
}
