using System.Diagnostics;
using Aura.Desktop.Applications.Services;

var catalog = new ApplicationCatalog();

var stopwatch = Stopwatch.StartNew();

await catalog.RefreshAsync();

stopwatch.Stop();

Console.WriteLine("AURA Application Discovery");
Console.WriteLine("==========================");
Console.WriteLine($"Applications: {catalog.Applications.Count}");
Console.WriteLine($"Discovery time: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine();

foreach (var app in catalog.Applications)
{
    Console.WriteLine($"{app.Name} [{app.Source}]");
}

Console.WriteLine();
Console.WriteLine("Search test: Visual Studio");

foreach (var app in catalog.Search("Visual Studio"))
{
    Console.WriteLine(app.Name);
}
