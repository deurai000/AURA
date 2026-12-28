using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Providers;

namespace Aura.Desktop.Applications.Services;

public sealed class ApplicationCatalog
{
    private readonly List<IApplicationProvider> _providers = new()
    {
        new StartMenuProvider()
    };

    private IReadOnlyList<InstalledApplication> _applications =
        Array.Empty<InstalledApplication>();

    public IReadOnlyList<InstalledApplication> Applications =>
        _applications;

    public async Task RefreshAsync(
        CancellationToken cancellationToken = default)
    {
        var discovered = new List<InstalledApplication>();

        foreach (var provider in _providers)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var results = await provider.DiscoverAsync(
                cancellationToken);

            discovered.AddRange(results);
        }

        _applications = discovered
            .GroupBy(
                app => app.Id,
                StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .OrderBy(
                app => app.Name,
                StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public IReadOnlyList<InstalledApplication> Search(
        string query,
        int limit = 20)
    {
        limit = Math.Max(0, limit);

        if (string.IsNullOrWhiteSpace(query))
            return _applications.Take(limit).ToArray();

        query = query.Trim();

        return _applications
            .Where(app => app.Name.Contains(
                query,
                StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(app => app.Name.Equals(
                query,
                StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(app => app.Name.StartsWith(
                query,
                StringComparison.OrdinalIgnoreCase))
            .ThenBy(app => app.Name)
            .Take(limit)
            .ToArray();
    }
}
