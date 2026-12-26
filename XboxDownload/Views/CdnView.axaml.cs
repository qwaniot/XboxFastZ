using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using XboxDownload.ViewModels;

namespace XboxDownload.Views;

public partial class CdnView : UserControl
{
    public CdnView()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is CdnViewModel vm)
        {
            vm.RequestFocus += () =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    CdnIpAddressInput.Focus();
                    CdnIpAddressInput.SelectAll();
                });
            };
        }
    }

    /// <summary>
    /// Clears the custom domain text box so that saving removes all custom domains.
    /// This makes the “Delete Custom Domain” action obvious without changing backend behavior.
    /// </summary>
    private void OnClearCustomDomainClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is CdnViewModel vm)
        {
            vm.AkamaiHost2 = string.Empty;
        }
    }
}