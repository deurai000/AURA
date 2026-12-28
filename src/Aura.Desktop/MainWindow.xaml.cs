
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Aura.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Rect workArea = SystemParameters.WorkArea;

        Left = workArea.Left +
               (workArea.Width - ActualWidth) / 2;

        Top = workArea.Bottom - ActualHeight - 12;
    }

    private void LaunchApp(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not string target)
            return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = target,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "AURA",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ExitApp(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}
