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

	public ObservableCollection<ToDoItemViewModel> ToDoItems { get; } = new ObservableCollection<ToDoItemViewModel>();

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddItemCommand))]
	public partial string? NewItemContent { get; set; }

	private bool CanAddItem() => !string.IsNullOrWhiteSpace(NewItemContent);

	[RelayCommand(CanExecute = nameof(CanAddItem))]
	private void AddItem()
	{
		ToDoItems.Add(new ToDoItemViewModel() { Content = NewItemContent });
		NewItemContent = null;
	}

	[RelayCommand]
	private void RemoveItem(ToDoItemViewModel item)
	{
		ToDoItems.Remove(item);
	}

	public MainViewModel()
	{
		TempControlSample = new();
		ToDoListSample = new();
	}
}
