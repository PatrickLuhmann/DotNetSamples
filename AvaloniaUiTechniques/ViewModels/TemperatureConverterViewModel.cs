using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaUiTechniques.ViewModels;

public partial class TemperatureConverterViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial string Greeting { get; set; } = "This is TemperatureConverter";
}
