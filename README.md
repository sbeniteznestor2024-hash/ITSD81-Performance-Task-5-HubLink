# ITSD81-Performance-Task-5-HubLink

ITSD81 Performance Task 5 – HubLink: Regional Logistics Data Exchange using C#, .NET, Avalonia UI, XAML, and REST API.





\# HubLink - Branch Shipments



ITSD81 Performance Task 5



Avalonia + MVVM desktop client that reads shipments from the instructor's

read-only REST API, shows them with a status filter and summary counts, and

exports the filtered list to CSV.



Authors: <your name>, <partner's name>



\## Requirements

\- .NET SDK 10 (the project targets `net10.0`)

\- The HubLink local service package (`HubLink-Service` folder with the Start scripts)



\## How to run

1\. Start the service: double-click `Start-HubLink.cmd` and leave the window

&#x20;  open. If port 5080 is busy, use `Start-HubLink-5081.cmd` and set `BaseUrl`

&#x20;  in `appsettings.json` to `http://127.0.0.1:5081`.

2\. In this project folder, run:

&#x20;  ```

&#x20;  dotnet run

&#x20;  ```

3\. The app loads the shipments for the configured branch automatically.

&#x20;  Use \*\*Refresh\*\* to reload and \*\*Export CSV\*\* to export the list on screen.



\## Configuration (`appsettings.json`)

| Setting | Meaning | Default |

|---|---|---|

| BaseUrl | Service address | http://127.0.0.1:5080 |

| BranchCode | Branch to load | BR-001 |

| ShipmentsPath | Endpoint path | /api/shipments |

| ExtraQuery | Extra query string (used for test modes) | empty |

| TimeoutSeconds | HTTP timeout in seconds | 8 |



Settings are read once at startup, so restart the app after editing. The file

must be complete, valid JSON with all five settings. If it is missing or

invalid, the app falls back to the defaults above.



\## Features

\- Fetches shipments with `HttpClient` (async) and parses JSON with `System.Text.Json`

\- Status filter: All, Pending, InTransit, Delivered, Exception

\- Summary (total and per-status counts) for all retrieved shipments,

&#x20; independent of the filter

\- Refresh with a loading indicator; Refresh is disabled while a request runs,

&#x20; so requests never overlap

\- Error handling for an unreachable service, a timeout, a non-2xx status,

&#x20; invalid JSON and incomplete records. Previously loaded data stays visible

&#x20; only with a "PREVIOUSLY LOADED" label, and Retry is available

\- A 200 response with an empty `shipments` array is shown as "no data",

&#x20; not as an error

\- CSV export of the currently filtered list



\## CSV export

\- Columns, in order: `TrackingNumber,Origin,Destination,Status,LastUpdatedUtc`

\- Header row included. Fields containing commas, quotes or line breaks are

&#x20; wrapped in quotes, and inner quotes are doubled

\- Files are saved in an `exports` folder in the directory the app is run from,

&#x20; named `shipments-<branch>-<filter>-<timestamp>.csv`

\- The Export button is disabled when the list is empty, and the result

&#x20; (success or failure) is shown on screen

\- Sample export from the real API: `docs/sample-export.csv`



\## Testing the failure cases

Edit `appsettings.json` (keep all five settings), then restart the app:



```

"ShipmentsPath": "/api/test/shipments",

"ExtraQuery": "mode=empty"

```



Available modes: `empty`, `bad-request`, `server-error`, `invalid-json`, `delay`.

For the unreachable case, stop the service. Afterwards restore

`/api/shipments` and an empty `ExtraQuery`.



Results are recorded in `docs/verification-checklist.md`.



\## Project structure

```

Configuration/   AppSettings, SettingsLoader (reads appsettings.json)

Models/          Shipment, ShipmentResponse, ShipmentStatus

Services/        IShipmentApiService, ShipmentApiService,

&#x20;                ShipmentApiException, CsvExporter

ViewModels/      MainViewModel (loading, filter, summary, export commands)

Views/           MainWindow.axaml (UI only, no HTTP or data logic)

docs/            Sample CSV, verification checklist, screenshots

```

