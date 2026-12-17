using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaUiTechniques.ViewModels;
using System.Diagnostics;

namespace AvaloniaUiTechniques.Views;

public partial class ToDoListView : UserControl
{
	public ToDoListView()
	{
		InitializeComponent();
	}

		public ToDoListView(ToDoListViewModel vm)
	{
		InitializeComponent();

		DataContext = vm;
	}
}