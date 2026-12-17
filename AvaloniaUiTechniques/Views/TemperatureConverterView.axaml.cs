using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaUiTechniques.ViewModels;
using System.Diagnostics;

namespace AvaloniaUiTechniques.Views;

public partial class TemperatureConverterView : UserControl
{
	public TemperatureConverterView()
	{
		InitializeComponent();
	}

	public TemperatureConverterView(TemperatureConverterViewModel vm)
	{
		InitializeComponent();

		DataContext = vm;
	}

	private void Button_OnClick(object? sender, RoutedEventArgs e)
	{
		Debug.WriteLine($"Click! Celsius={Celsius.Text}");
		if (double.TryParse(Celsius.Text, out double C))
		{
			var F = C * 9d / 5d + 32;
			Fahrenheit.Text = F.ToString("0.0");
		}
		else
		{
			Celsius.Text = "0";
			Fahrenheit.Text = "0";
		}
		Debug.WriteLine($"Click! Fahrenheit={Fahrenheit.Text}");
	}
}