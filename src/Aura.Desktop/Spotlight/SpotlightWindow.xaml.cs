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

    private static bool _catalogLoaded;
    private bool _ready;
    private bool _closed;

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
            if (!_catalogLoaded)
            {
                await Catalog.RefreshAsync();
                _catalogLoaded = true;
            }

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

    private void UpdateResults()
    {
        string query = SearchBox.Text.Trim();

        var results = Catalog.Search(query, 8)
            .Select(app => new SpotlightResult
            {
                Name = app.Name,
                Target = app.LaunchTarget,
                Icon = ApplicationIconEngine.GetIcon(app)
            })
            .ToArray();

        ResultsList.ItemsSource = results;

        StatusText.Text = results.Length == 0
            ? "No applications found"
            : "Applications";

        if (results.Length > 0)
            ResultsList.SelectedIndex = 0;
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
            LauncherService.Launch(result.Target);

            if (!_closed)
                Close();
        }
        catch (Exception ex)
        {
            if (!_closed)
                StatusText.Text = ex.Message;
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
        base.OnClosed(e);
    }
}
