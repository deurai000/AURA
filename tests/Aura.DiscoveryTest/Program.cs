using System;
using System.Diagnostics;
using Aura.Desktop.Applications.Services;
using Aura.Desktop.Applications.Icons;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var catalog = new ApplicationCatalog();

        catalog.RefreshAsync().GetAwaiter().GetResult();

        int themed = 0;
        int automatic = 0;
        int fallback = 0;

        var stopwatch = Stopwatch.StartNew();

        foreach (var app in catalog.Applications)
        {
            string? key = ApplicationIconMap.Resolve(app);

            var nativeIcon = key is null
                ? NativeApplicationIconService.GetIcon(app)
                : null;

            var icon = ApplicationIconEngine.GetIcon(app);

            string type;

            if (key is not null)
            {
                themed++;
                type = "Themed";
            }
            else if (nativeIcon is not null)
            {
                automatic++;
                type = "Native / Automatic";
            }
            else
            {
                fallback++;
                type = "Fallback";
            }

            Console.WriteLine(
                $"{app.Name} | {type} | Frozen: {icon.IsFrozen}");
        }

        stopwatch.Stop();

        Console.WriteLine();
        Console.WriteLine("AURA Icon Engine Summary");
        Console.WriteLine("========================");

        Console.WriteLine($"Applications: {catalog.Applications.Count}");
        Console.WriteLine($"Themed: {themed}");
        Console.WriteLine($"Native / Automatic: {automatic}");
        Console.WriteLine($"Fallback: {fallback}");

        Console.WriteLine(
            $"Styled icon cache: {AutomaticIconStyler.CachedIconCount}");

        Console.WriteLine(
            $"Processing time: {stopwatch.ElapsedMilliseconds} ms");
    }
}
