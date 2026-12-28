using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Providers;
using Aura.Desktop.Spotlight.Services;

namespace Aura.Desktop.Applications.Services;

public sealed class ApplicationCatalog
{
    private readonly List<IApplicationProvider> _providers =
        new()
        {
            new StartMenuProvider()
        };

    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    private IReadOnlyList<InstalledApplication> _applications =
        Array.Empty<InstalledApplication>();

    private DateTime _lastRefresh = DateTime.MinValue;

    public IReadOnlyList<InstalledApplication> Applications =>
        _applications;

    public async Task RefreshAsync(
        CancellationToken cancellationToken = default)
    {
        await _refreshGate.WaitAsync(cancellationToken);

        try
        {
            var applications = new List<InstalledApplication>();

            foreach (var provider in _providers)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var discovered = await provider.DiscoverAsync(
                    cancellationToken);

                applications.AddRange(discovered);
            }

            _applications = applications
                .GroupBy(
                    GetIdentity,
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderBy(
                    app => app.Name,
                    StringComparer.OrdinalIgnoreCase)
                .ToArray();

            _lastRefresh = DateTime.UtcNow;
        }
        finally
        {
            _refreshGate.Release();
        }
    }

    public async Task RefreshIfNeededAsync()
    {
        if (DateTime.UtcNow - _lastRefresh <
            TimeSpan.FromMinutes(10))
            return;

        await RefreshAsync();
    }

    public IReadOnlyList<InstalledApplication> Search(
        string query,
        int limit = 20)
    {
        return SearchRankingService.Rank(
            _applications,
            query,
            limit);
    }

    private static string GetIdentity(
        InstalledApplication app)
    {
        if (!string.IsNullOrWhiteSpace(app.AppUserModelId))
            return app.AppUserModelId;

        if (!string.IsNullOrWhiteSpace(app.ExecutablePath))
            return app.ExecutablePath + "|" + app.Name;

        return app.LaunchTarget;
    }
}
