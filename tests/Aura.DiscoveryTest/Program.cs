using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Aura.Desktop.Applications.Services;
using Aura.Desktop.Applications.Icons;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var catalog = new ApplicationCatalog();

        var stopwatch = Stopwatch.StartNew();

        catalog.RefreshAsync().GetAwaiter().GetResult();

        stopwatch.Stop();

        Console.WriteLine("AURA Application Discovery");
        Console.WriteLine("==========================");

        Console.WriteLine(
            $"Applications: {catalog.Applications.Count}");

        Console.WriteLine(
            $"Discovery time: {stopwatch.ElapsedMilliseconds} ms");

        int extracted = 0;
        int missing = 0;

        stopwatch.Restart();

        foreach (var app in catalog.Applications)
        {
            var icon = NativeApplicationIconService.GetIcon(app);

            if (icon is not null)
                extracted++;
            else
                missing++;

            string executable = string.IsNullOrWhiteSpace(
                app.ExecutablePath)
                ? "Unknown"
                : Path.GetFileName(app.ExecutablePath);

            Console.WriteLine(
                $"{app.Name} | {executable} | " +
                $"Icon: {(icon is null ? "Missing" : "OK")}");
        }

        stopwatch.Stop();

        Console.WriteLine();
        Console.WriteLine("Icon Extraction Summary");
        Console.WriteLine("=======================");

        Console.WriteLine($"Extracted: {extracted}");
        Console.WriteLine($"Missing: {missing}");

        Console.WriteLine(
            $"Cached: {NativeApplicationIconService.CachedIconCount}");

        Console.WriteLine(
            $"Extraction time: {stopwatch.ElapsedMilliseconds} ms");
    }
}
