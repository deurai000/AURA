using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Spotlight.Services;

public static class SearchRankingService
{
    public static IReadOnlyList<InstalledApplication> Rank(
        IEnumerable<InstalledApplication> applications,
        string query,
        int limit = 8)
    {
        query = query.Trim();

        return applications
            .Select(app => new
            {
                Application = app,
                Score = CalculateScore(app, query)
            })
            .Where(item => item.Score >= 0)
            .OrderByDescending(item => item.Score)
            .ThenBy(
                item => item.Application.Name,
                StringComparer.OrdinalIgnoreCase)
            .Take(Math.Clamp(limit, 1, 30))
            .Select(item => item.Application)
            .ToArray();
    }

    private static int CalculateScore(
        InstalledApplication app,
        string query)
    {
        int usage = ApplicationUsageService
            .GetScore(app.LaunchTarget);

        if (query.Length == 0)
            return usage;

        const StringComparison comparison =
            StringComparison.OrdinalIgnoreCase;

        string name = app.Name;

        string executable = Path.GetFileNameWithoutExtension(
            app.ExecutablePath ?? string.Empty);

        int score;

        if (name.Equals(query, comparison))
            score = 1000;

        else if (name.StartsWith(query, comparison))
            score = 800;

        else if (name.Split(
            ' ', '-', '_', '.')
            .Any(word => word.StartsWith(query, comparison)))
            score = 600;

        else if (name.Contains(query, comparison))
            score = 400;

        else if (executable.Contains(query, comparison))
            score = 300;

        else
            return -1;

        return score + usage;
    }
}
