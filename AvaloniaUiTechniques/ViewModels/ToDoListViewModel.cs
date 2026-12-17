using AvaloniaUiTechniques.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace AvaloniaUiTechniques.ViewModels;

public partial class ToDoListViewModel : ViewModelBase
{
	[ObservableProperty]
	public partial string Greeting { get; set; } = "This is ToDoList";

	public ObservableCollection<ToDoItemViewModel> ToDoItems { get; } = new ObservableCollection<ToDoItemViewModel>();

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddItemCommand))]
	public partial string? NewItemContent { get; set; }

	private readonly IDbContextFactory<ToDoListContext> _contextFactory;
	private bool CanAddItem() => !string.IsNullOrWhiteSpace(NewItemContent);

	[RelayCommand(CanExecute = nameof(CanAddItem))]
	private void AddItem()
	{
		// Create a new item in the database.
		// TODO: Make this async because that's what database access usually is.
		using var context = _contextFactory.CreateDbContext();
		var item = new ToDoItem()
		{
			IsChecked = false,
			Content = NewItemContent,
		};
		context.ToDoItems.Add(item);
		context.SaveChanges();
		System.Diagnostics.Trace.WriteLine($"  item ID after SaveChanges: {item.ToDoItemId}");

		// Add it to our collection.
		ToDoItems.Add(new ToDoItemViewModel(item));

		// Clear the input for the next one.
		NewItemContent = null;
	}

	[RelayCommand]
	private void RemoveItem(ToDoItemViewModel item)
	{
		// Remove from our collection.
		ToDoItems.Remove(item);

		// Delete from the database.
		ToDoItem entity = item.GetToDoItem();
		System.Diagnostics.Trace.WriteLine($"RemoveItem: id: {entity.ToDoItemId}, content: {entity.Content}, ischecked: {entity.IsChecked}");
		using var context = _contextFactory.CreateDbContext();
		context.ToDoItems.Remove(entity);
		context.SaveChanges();
		System.Diagnostics.Trace.WriteLine($"  The database contains {ToDoItems.Count} todo items.");
	}

	public ToDoListViewModel(IServiceProvider serviceProvider)
	{
		System.Diagnostics.Trace.WriteLine("ToDoListViewModel xtor: ENTER");

		// Create the database if it doesn't already exist.
		_contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ToDoListContext>>();
		using var context = _contextFactory.CreateDbContext();
		context.Database.Migrate();

		// Fetch the todo items from the database.
		ToDoItems = new ObservableCollection<ToDoItemViewModel>(context.ToDoItems
			.Select(tdi => new ToDoItemViewModel(tdi)));
		System.Diagnostics.Trace.WriteLine($"  The database contains {ToDoItems.Count} todo items.");

		System.Diagnostics.Trace.WriteLine("ToDoListViewModel xtor: EXIT");
	}
}
