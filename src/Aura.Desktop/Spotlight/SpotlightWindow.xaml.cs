using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Spotlight.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Aura.Desktop.Applications.Services;
using Aura.Desktop.Applications.Icons;
using Aura.Desktop.Spotlight.Models;
using Aura.Desktop.Services;

namespace Aura.Desktop.Spotlight;

public partial class SpotlightWindow : Window
{
    private static readonly ApplicationCatalog Catalog = new();

    
    private bool _ready;
    private bool _closed;
    private CancellationTokenSource? _searchCancellation;

    public SpotlightWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        SearchBox.Focus();

        try
        {
            await Catalog.RefreshIfNeededAsync();

            if (_closed)
                return;

            _ready = true;
            UpdateResults();
        }
        catch (Exception ex)
        {
            if (!_closed)
                StatusText.Text =
                    "Application discovery failed: " + ex.Message;
        }
    }

    private void SearchBox_TextChanged(
        object sender,
        System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_ready && !_closed)
            UpdateResults();
    }

    private async void UpdateResults()
    {
        _searchCancellation?.Cancel();

        var cancellation = new CancellationTokenSource();
        _searchCancellation = cancellation;

        var token = cancellation.Token;
        string query = SearchBox.Text.Trim();

        try
        {
            var results = Catalog.Search(query, 8)
                .Select(app => new SpotlightResult
                {
                    Name = app.Name,
                    Target = app.LaunchTarget,
                    Description = "Application",
                    Type = SpotlightResultType.Application,
                    Icon = ApplicationIconEngine.GetIcon(app)
                })
                .ToList();

            if (_closed || token.IsCancellationRequested)
                return;

            if (CalculatorService.TryCalculate(
                query, out string calculation))
            {
                results.Insert(0, new SpotlightResult
                {
                    Name = calculation,
                    Target = calculation,
                    Description = query + " - Enter to copy",
                    Type = SpotlightResultType.Calculation,
                    Icon = ThemedIconLibrary.GetIcon("calculator")
                });

                DisplayResults(results);
                return;
            }

            results.InsertRange(
                0, QuickCommandService.Search(query));

            DisplayResults(results);

            if (query.Length < 2)
                return;

            await Task.Delay(300, token);

            var files = await FileSearchService.SearchAsync(
                query, 10, token);

            if (_closed || token.IsCancellationRequested)
                return;

            foreach (var file in files)
            {
                results.Add(new SpotlightResult
                {
                    Name = file.Name,
                    Target = file.Path,

                    Description = file.IsFolder
                        ? "Folder"
                        : Path.GetDirectoryName(file.Path)
                            ?? "File",

                    Type = file.IsFolder
                        ? SpotlightResultType.Folder
                        : SpotlightResultType.File,

                    Icon = NativeApplicationIconService
                        .GetIcon(file.Path)
                });
            }

            DisplayResults(results);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            if (!_closed && !token.IsCancellationRequested)
                StatusText.Text = "Search error: " + ex.Message;
        }
        finally
        {
            if (ReferenceEquals(_searchCancellation, cancellation))
                _searchCancellation = null;

            cancellation.Dispose();
        }
    }

    private void DisplayResults(
        List<SpotlightResult> results)
    {
        string? selectedTarget =
            (ResultsList.SelectedItem as SpotlightResult)?.Target;

        ResultsList.ItemsSource = results.ToArray();

        StatusText.Text = results.Count == 0
            ? "No results found"
            : $"{results.Count} results";

        if (results.Count > 0)
        {
            int index = results.FindIndex(
                item => item.Target == selectedTarget);

            ResultsList.SelectedIndex = Math.Max(0, index);
        }
    }

    private void Window_KeyDown(
        object sender,
        KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                e.Handled = true;
                Close();
                break;

            case Key.Down:
                e.Handled = true;
                MoveSelection(1);
                break;

            case Key.Up:
                e.Handled = true;
                MoveSelection(-1);
                break;

            case Key.Enter:
                e.Handled = true;
                LaunchSelected();
                break;
        }
    }

    private void MoveSelection(int direction)
    {
        if (ResultsList.Items.Count == 0)
            return;

        int index = Math.Clamp(
            ResultsList.SelectedIndex + direction,
            0,
            ResultsList.Items.Count - 1);

        ResultsList.SelectedIndex = index;

        ResultsList.ScrollIntoView(
            ResultsList.SelectedItem);
    }

    private void LaunchSelected()
    {
        if (ResultsList.SelectedItem
            is not SpotlightResult result)
            return;

        try
        {
            switch (result.Type)
            {
                case SpotlightResultType.Calculation:

                    Clipboard.SetText(result.Target);
                    StatusText.Text = "Result copied to clipboard";
                    return;

                case SpotlightResultType.Command:

                    Close();
                    QuickCommandService.Execute(result.Target);
                    return;

                default:

                    LauncherService.Launch(result.Target);

                    if (result.Type == SpotlightResultType.Application)
                    {
                        ApplicationUsageService.RecordLaunch(
                            result.Target);
                    }
                    break;
            }

            if (!_closed)
                Close();
        }
        catch (Exception ex)
        {
            if (!_closed)
                StatusText.Text = ex.Message;
            else
                MessageBox.Show(ex.Message, "AURA Spotlight");
        }
    }

    private void ResultsList_DoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        LaunchSelected();
    }

    private void Window_Deactivated(
        object? sender,
        EventArgs e)
    {
        if (!_closed)
            Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        _closed = true;
        _searchCancellation?.Cancel();
        base.OnClosed(e);
    }
}



