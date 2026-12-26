using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.DependencyInjection;
using XboxDownload.ViewModels;

namespace XboxDownload.Views;

public partial class HostView : UserControl
{
    public HostView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Focuses the DataGrid and scrolls the selected entry into view so the user
    /// can edit it inline. This makes the “Edit Host” action obvious without
    /// requiring users to discover inline editing on their own.
    /// </summary>
    private void OnEditHostClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (DataContext is not HostViewModel { SelectedEntry: not null } vm) return;

            // Find the DataGrid inside this view
            if (this.FindControl<DataGrid>("HostDataGrid") is { } grid)
            {
                grid.Focus();
                grid.ScrollIntoView(vm.SelectedEntry, null);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in edit host: {ex}");
        }
    }

    private async void ShowResolveDomainDialogAsync(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (TopLevel.GetTopLevel(this) is not Window window) return;

            // Ensure DataContext is HostViewModel
            if (DataContext is HostViewModel hostViewModel)
            {
                // Assuming ServiceViewModel is accessible from HostViewModel
                var serviceViewModel = Ioc.Default.GetRequiredService<ServiceViewModel>(); // Or retrieve from another place if needed

                var dialog = new Dialog.ResolveDomainDialog(serviceViewModel, hostViewModel);
                await dialog.ShowDialog(window);  // Only call this once
            }
            else
            {
                Console.WriteLine("Current DataContext is not HostViewModel");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in show dialog: {ex}");
        }
    }

    private async void ShowImportHostDialogAsync(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (TopLevel.GetTopLevel(this) is not Window window) return;

            if (DataContext is HostViewModel hostViewModel)
            {
                var dialog = new Dialog.ImportHostDialog(hostViewModel);
                await dialog.ShowDialog(window);
            }
            else
            {
                Console.WriteLine("Current DataContext is not HostViewModel");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in show dialog: {ex}");
        }
    }
}
