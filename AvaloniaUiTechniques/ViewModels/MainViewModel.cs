using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaUiTechniques.ViewModels;

public partial class MainViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial string Greeting { get; set; } = "Welcome to Avalonia!";

	public TemperatureConverterViewModel TempControlSample { get; set; }

	public MainViewModel()
	{
		TempControlSample = new();
	}
}
