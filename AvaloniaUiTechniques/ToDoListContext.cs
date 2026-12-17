using AvaloniaUiTechniques.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AvaloniaUiTechniques;

public class ToDoListContext : DbContext
{
	public DbSet<ToDoItem> ToDoItems { get; set; }

	// This constructor matches the DbContextFactory service.
	public ToDoListContext(DbContextOptions<ToDoListContext> options) : base(options)
	{

	}
}

// This is so `dotnet ef migrations` commands will work.
public class ToDoListContextFactory : IDesignTimeDbContextFactory<ToDoListContext>
{
	public ToDoListContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<ToDoListContext>();
		optionsBuilder.UseSqlite("Data Source=todolist-dt.db");

		return new ToDoListContext(optionsBuilder.Options);
	}
}