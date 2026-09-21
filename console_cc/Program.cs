using ConsoleCC;
using Microsoft.Extensions.Configuration;

Console.WriteLine("Welcome to .NET Samples!");

// Get the environment variable that should control what we are.
// .NET supported values:
// - Production
// - Development
// - Staging
// We can also define our own values.
// This is set in launchSettings.json, based on the profile used.
// - The first profile with '"commandName": "Project"' is used by default.
// - A profile can be selected: dotnet run -lp "prod"
// - Note this file is *not* used outside of `dotnet run`, Visual Studio, or IIS Express.
var envName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
envName ??= "Production"; // if not present then we are in production environment
Console.WriteLine($"$DOTNET_ENVIRONMENT: {envName}");

// Tell the Configuration about our settings files.
// Order here is important: subsequent files overwrite values from prior files.
// The ENV file is optional because only Development uses one.
var builder = new ConfigurationBuilder()
		.AddJsonFile("appsettings.json")
		.AddJsonFile($"appsettings.{envName}.json", optional: true)
	;
var config = builder.Build();
//var sectionMyAppSettings = config.GetSection("MyAppSettings");
var titleStr = config.GetSection("MyAppSettings")["Title"];
Console.WriteLine(titleStr is null ? "WARNING: No value given for Title." : $"config::Title: {titleStr}");


// 'args' is already populated for us.
foreach (var arg in args)
{
	Console.WriteLine($"Parameter: {arg}");
	SelectSample(arg);
}

bool quit = false;
while (!quit)
{
	Console.WriteLine();
	Console.WriteLine("Please select a sample to run.");
	Console.WriteLine("1. Nutrtion database app");
	Console.WriteLine("2. Tax Helper app");
	Console.WriteLine("3. Book Klub Korner app");
	Console.WriteLine("O. Other information");
	Console.WriteLine("Q. Quit");

	string? input = Console.ReadLine();
	quit = SelectSample(input);
}

Console.WriteLine("Thank you for trying .NET Samples!");
return;

void OtherInformation()
{
	Console.WriteLine("Here are some SpecialFolder locations");
	Console.WriteLine("=====================================");
	List<Environment.SpecialFolder> folderList =
	[
		Environment.SpecialFolder.LocalApplicationData,
		Environment.SpecialFolder.CommonApplicationData,
		Environment.SpecialFolder.CommonDesktopDirectory,
		Environment.SpecialFolder.ApplicationData,
		Environment.SpecialFolder.MyDocuments,
		Environment.SpecialFolder.UserProfile
	];
	foreach (var folder in folderList)
		Console.WriteLine($"{folder}: {Environment.GetFolderPath(folder)}");
	Console.WriteLine();
}

bool SelectSample(string? id)
{
	bool quit = false;
	IConsoleSample? sample = null;
	switch (id?.ToLower())
	{
		case "1":
			sample = new NutritionSample();
			break;
		case "2":
			sample = new TaxHelperSample();
			break;
		case "3":
			sample = new BookKlubKornerSample();
			break;
		case "o":
			OtherInformation();
			break;
		case "q":
			quit = true;
			break;
		default:
			Console.WriteLine("ERROR: Input not recognized.");
			break;
	}

	sample?.Run();
	return quit;
}