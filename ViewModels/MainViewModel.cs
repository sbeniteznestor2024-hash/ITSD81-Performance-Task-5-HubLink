using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Models;
using HubLink.Services;

namespace HubLink.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IShipmentApiService _api;
    private DateTime? _lastLoadedAt;

    public ObservableCollection<Shipment> Shipments { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _statusMessage = "Loading shipments...";

    public MainViewModel(IShipmentApiService api)
    {
        _api = api;
    }

    // Blocks a second request while one is running (no overlapping refreshes).
    private bool CanRefresh() => !IsLoading;

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private async Task RefreshAsync()
    {
        IsLoading = true;
        HasError = false;
        ErrorMessage = "";
        StatusMessage = "Loading shipments...";

        try
        {
            var response = await _api.GetShipmentsAsync();

            Shipments.Clear();
            foreach (var shipment in response.Shipments!)
                Shipments.Add(shipment);

            _lastLoadedAt = DateTime.Now;

            StatusMessage = Shipments.Count == 0
                ? $"No shipments found for branch {response.BranchCode}. (Last refreshed {_lastLoadedAt:T})"
                : $"Loaded {Shipments.Count} shipment(s) for branch {response.BranchCode}. Last refreshed {_lastLoadedAt:T}.";
        }
        catch (ShipmentApiException ex)
        {
            ShowFailure(ex.Message);
        }
        catch (Exception)
        {
            ShowFailure("An unexpected error occurred while loading shipments.");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ShowFailure(string message)
    {
        HasError = true;
        ErrorMessage = message;

        // Old data may stay visible only if it is clearly labeled as old.
        StatusMessage = Shipments.Count > 0
            ? $"Refresh failed. The list below is PREVIOUSLY LOADED data from {_lastLoadedAt:T}, not new data."
            : "Refresh failed. No shipment data is available.";
    }
}