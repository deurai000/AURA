using System.Diagnostics;
using Aura.Desktop.Applications.Services;

var stopwatch = Stopwatch.StartNew();

var applications = RunningApplicationService.Discover();

stopwatch.Stop();

Console.WriteLine("AURA Running Application Detection");
Console.WriteLine("==================================");

foreach (var app in applications)
{
    Console.WriteLine($"Application: {app.Name}");
    Console.WriteLine($"PID: {app.ProcessId}");
    Console.WriteLine($"Executable: {app.ExecutablePath}");
    Console.WriteLine($"Window: {app.WindowTitle}");
    Console.WriteLine();
}

Console.WriteLine($"Detected: {applications.Count}");
Console.WriteLine($"Scan time: {stopwatch.ElapsedMilliseconds} ms");
