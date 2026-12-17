using CommunityToolkit.Mvvm.ComponentModel;
using AvaloniaUiTechniques.Models;

namespace AvaloniaUiTechniques.ViewModels;

public partial class ToDoItemViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial bool IsChecked { get; set; }

	[ObservableProperty]
	public partial string? Content { get; set; }

	private int _id = 0;

	public ToDoItemViewModel()
	{

	}

	public ToDoItemViewModel(ToDoItem item)
	{
		IsChecked = item.IsChecked;
		Content = item.Content;
		_id = item.ToDoItemId;
	}

	public ToDoItem GetToDoItem()
	{
		return new ToDoItem()
		{
			ToDoItemId = this._id,
			IsChecked = this.IsChecked,
			Content = this.Content,
		};
	}
}
