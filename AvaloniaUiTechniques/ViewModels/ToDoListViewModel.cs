using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AvaloniaUiTechniques.ViewModels;

public partial class ToDoListViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial string Greeting { get; set; } = "This is ToDoList";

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
}
