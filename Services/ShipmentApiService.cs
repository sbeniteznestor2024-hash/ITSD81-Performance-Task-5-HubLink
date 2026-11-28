using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HubLink.Configuration;
using HubLink.Models;

namespace HubLink.Services;

public class ShipmentApiService : IShipmentApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private readonly AppSettings _settings;

    public ShipmentApiService(HttpClient http, AppSettings settings)
    {
        _http = http;
        _settings = settings;
        _http.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
    }

    public async Task<ShipmentResponse> GetShipmentsAsync(CancellationToken cancellationToken = default)
    {
        var uri = BuildUri();

        HttpResponseMessage response;
        try
        {
            response = await _http.GetAsync(uri, cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ShipmentApiException(ApiFailureKind.Timeout,
                $"The service did not respond within {_settings.TimeoutSeconds} seconds. Please try again.");
        }
        catch (HttpRequestException ex)
        {
            throw new ShipmentApiException(ApiFailureKind.Unreachable,
                "Could not reach the shipment service. Check that it is running and the address is correct.", ex);
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var code = (int)response.StatusCode;
                throw new ShipmentApiException(ApiFailureKind.HttpError,
                    $"The service returned an error (HTTP {code}).");
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            ShipmentResponse? result;
            try
            {
                result = JsonSerializer.Deserialize<ShipmentResponse>(body, JsonOptions);
            }
            catch (JsonException ex)
            {
                throw new ShipmentApiException(ApiFailureKind.InvalidResponse,
                    "The service sent a response that could not be read as shipment data.", ex);
            }

            if (result?.Shipments is null)
            {
                throw new ShipmentApiException(ApiFailureKind.InvalidResponse,
                    "The service response did not contain a shipment list.");
            }

            return result;
        }
    }

    private Uri BuildUri()
    {
        try
        {
            var baseUrl = _settings.BaseUrl.TrimEnd('/');
            var path = _settings.ShipmentsPath.StartsWith('/')
                ? _settings.ShipmentsPath
                : "/" + _settings.ShipmentsPath;

            var query = "branchCode=" + Uri.EscapeDataString(_settings.BranchCode);
            if (!string.IsNullOrWhiteSpace(_settings.ExtraQuery))
                query += "&" + _settings.ExtraQuery.TrimStart('&');

            return new Uri($"{baseUrl}{path}?{query}");
        }
        catch (UriFormatException ex)
        {
            throw new ShipmentApiException(ApiFailureKind.Configuration,
                "The service address in appsettings.json is not valid.", ex);
        }
    }
}
