using System;

namespace AvaloniaUiTechniques.Models;

public class ToDoItem
{
	public int ToDoItemId { get; set; }
	public bool IsChecked { get; set; }
	public string? Content { get; set; }
}
