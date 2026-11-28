using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Models;
using HubLink.Services;

namespace HubLink.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const string AllStatuses = "All";

    private readonly IShipmentApiService _api;
    private List<Shipment> _retrieved = new();   // everything the last successful request returned
    private DateTime? _lastLoadedAt;
    private string _branchCode = "";

    // What the list shows (affected by the filter).
    public ObservableCollection<Shipment> Shipments { get; } = new();

    public IReadOnlyList<string> StatusFilters { get; } = new[]
    {
        AllStatuses,
        ShipmentStatus.Pending,
        ShipmentStatus.InTransit,
        ShipmentStatus.Delivered,
        ShipmentStatus.Exception
    };

    [ObservableProperty]
    private string _selectedStatusFilter = AllStatuses;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportCsvCommand))]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private string _statusMessage = "Loading shipments...";

    [ObservableProperty]
    private string _listMessage = "";

    // Result of the last export (shown in green or red).
    [ObservableProperty]
    private string _exportMessage = "";

    [ObservableProperty]
    private bool _exportSucceeded;

    [ObservableProperty]
    private bool _exportFailed;

    // Summary: always based on ALL retrieved shipments, never on the filter.
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _pendingCount;
    [ObservableProperty] private int _inTransitCount;
    [ObservableProperty] private int _deliveredCount;
    [ObservableProperty] private int _exceptionCount;

    public MainViewModel(IShipmentApiService api)
    {
        _api = api;
    }

    partial void OnSelectedStatusFilterChanged(string value) => ApplyFilter();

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

            _retrieved = response.Shipments!.ToList();
            _branchCode = response.BranchCode;
            _lastLoadedAt = DateTime.Now;

            UpdateSummary();
            ApplyFilter();

            StatusMessage = _retrieved.Count == 0
                ? $"No shipments found for branch {response.BranchCode}. (Last refreshed {_lastLoadedAt:T})"
                : $"Loaded {_retrieved.Count} shipment(s) for branch {response.BranchCode}. Last refreshed {_lastLoadedAt:T}.";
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

    // Export is only possible when something is on screen and no request is running.
    private bool CanExport() => !IsLoading && Shipments.Count > 0;

    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportCsvAsync()
    {
        // Safety check in case the command is triggered with an empty list.
        if (Shipments.Count == 0)
        {
            ShowExportResult(false, "Nothing to export: the list is empty.");
            return;
        }

        // Export exactly what the list shows (the currently filtered shipments).
        var toExport = Shipments.ToList();

        try
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "exports");
            Directory.CreateDirectory(folder);

            var branch = string.IsNullOrWhiteSpace(_branchCode) ? "branch" : _branchCode;
            var fileName = $"shipments-{branch}-{SelectedStatusFilter}-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
            var fullPath = Path.Combine(folder, fileName);

            await Task.Run(() => CsvExporter.Export(toExport, fullPath));

            ShowExportResult(true, $"Exported {toExport.Count} shipment(s) to {fullPath}");
        }
        catch (Exception ex)
        {
            ShowExportResult(false, $"Export failed: {ex.Message}");
        }
    }

    private void ShowExportResult(bool success, string message)
    {
        ExportSucceeded = success;
        ExportFailed = !success;
        ExportMessage = message;
    }

    private void ApplyFilter()
    {
        IEnumerable<Shipment> visible = SelectedStatusFilter == AllStatuses
            ? _retrieved
            : _retrieved.Where(s => s.Status == SelectedStatusFilter);

        Shipments.Clear();
        foreach (var shipment in visible)
            Shipments.Add(shipment);

        if (_retrieved.Count == 0)
            ListMessage = "";
        else if (Shipments.Count == 0)
            ListMessage = $"No shipments with status {SelectedStatusFilter}.";
        else
            ListMessage = $"Showing {Shipments.Count} of {_retrieved.Count} shipment(s).";

        ExportCsvCommand.NotifyCanExecuteChanged();
    }

    private void UpdateSummary()
    {
        TotalCount = _retrieved.Count;
        PendingCount = _retrieved.Count(s => s.Status == ShipmentStatus.Pending);
        InTransitCount = _retrieved.Count(s => s.Status == ShipmentStatus.InTransit);
        DeliveredCount = _retrieved.Count(s => s.Status == ShipmentStatus.Delivered);
        ExceptionCount = _retrieved.Count(s => s.Status == ShipmentStatus.Exception);
    }

    private void ShowFailure(string message)
    {
        HasError = true;
        ErrorMessage = message;

        // Old data stays visible only if it is clearly labeled as old.
        StatusMessage = _retrieved.Count > 0
            ? $"Refresh failed. The data below (and the summary) is PREVIOUSLY LOADED from {_lastLoadedAt:T}, not new data."
            : "Refresh failed. No shipment data is available.";
    }
}