using System;
using System.IO;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Spotlight.Models;

namespace Aura.Desktop.Spotlight.Services;

public static class FileSearchService
{
    private const string ConnectionString =
        "Provider=Search.CollatorDSO;" +
        "Extended Properties='Application=Windows';";

    private static readonly SemaphoreSlim SearchGate =
        new(1, 1);

    public static async Task<IReadOnlyList<FileSearchResult>>
        SearchAsync(
            string query,
            int limit = 10,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) ||
            query.Trim().Length < 2)
        {
            return Array.Empty<FileSearchResult>();
        }

        await SearchGate.WaitAsync(cancellationToken);

        try
        {
            return await Task.Run(
                () => Search(query, limit, cancellationToken),
                cancellationToken);
        }
        finally
        {
            SearchGate.Release();
        }
    }

    private static IReadOnlyList<FileSearchResult> Search(
        string query,
        int limit,
        CancellationToken cancellationToken)
    {
        var results = new List<FileSearchResult>();

        limit = Math.Clamp(limit, 1, 30);

        query = query.Trim();

        if (query.Length > 120)
            query = query[..120];

        string safeQuery = query
            .Replace("'", "''")
            .Replace("%", "[%]")
            .Replace("_", "[_]");

        string sql =
            $"SELECT TOP {limit} " +
            "System.ItemNameDisplay, " +
            "System.ItemPathDisplay " +
            "FROM SYSTEMINDEX " +
            "WHERE System.ItemNameDisplay " +
            $"LIKE '%{safeQuery}%' " +
            "ORDER BY System.ItemNameDisplay ASC";

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var connection =
                new OleDbConnection(ConnectionString);

            connection.Open();

            using var command =
                new OleDbCommand(sql, connection);

            command.CommandTimeout = 3;

            using var reader = command.ExecuteReader();

            if (reader is null)
                return results;

            while (reader.Read())
            {
                cancellationToken.ThrowIfCancellationRequested();

                string name =
                    Convert.ToString(reader.GetValue(0))
                    ?? string.Empty;

                string path =
                    Convert.ToString(reader.GetValue(1))
                    ?? string.Empty;

                if (string.IsNullOrWhiteSpace(path))
                    continue;

                bool isFolder = Directory.Exists(path);

                if (!isFolder && !File.Exists(path))
                    continue;

                results.Add(new FileSearchResult
                {
                    Name = name,
                    Path = path,
                    IsFolder = isFolder
                });
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                "AURA file search: " + ex.Message);
        }

        return results;
    }
}
