using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HubLink.Models;

namespace HubLink.Services;

public static class CsvExporter
{
    private static readonly string[] Columns =
        { "TrackingNumber", "Origin", "Destination", "Status", "LastUpdatedUtc" };

    // Builds the CSV text: header row, then one row per shipment.
    public static string BuildCsv(IEnumerable<Shipment> shipments)
    {
        var sb = new StringBuilder();
        sb.Append(string.Join(",", Columns)).Append("\r\n");

        foreach (var s in shipments)
        {
            sb.Append(Escape(s.TrackingNumber)).Append(',')
              .Append(Escape(s.Origin)).Append(',')
              .Append(Escape(s.Destination)).Append(',')
              .Append(Escape(s.Status)).Append(',')
              .Append(Escape(FormatUtc(s.LastUpdatedUtc)))
              .Append("\r\n");
        }

        return sb.ToString();
    }

    // Writes the CSV file. Refuses to export an empty list.
    public static void Export(IReadOnlyCollection<Shipment> shipments, string filePath)
    {
        if (shipments.Count == 0)
            throw new InvalidOperationException("There are no shipments to export.");

        var csv = BuildCsv(shipments);
        File.WriteAllText(filePath, csv, new UTF8Encoding(false));
    }

    // Quote a field if it contains a comma, quote, or line break.
    // Quotes inside the field are doubled.
    public static string Escape(string? value)
    {
        value ??= "";
        var needsQuotes = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
        if (!needsQuotes) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static string FormatUtc(DateTime value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
}