# Verification Checklist - HubLink

Tested on 2026-11-28 against the local HubLink service, branch BR-001.

Tested by: Nestor S. Benitez

Screenshots are in `HubLink-Verification-Screenshots.docx` (same folder). "Row" refers to the row number in that file.

| # | AC | Scenario | Setup | Expected | Observed | Result | Evidence |
|---|---|---|---|---|---|---|---|
| 1 | AC-01 | Load shipments | Normal settings | 5 shipments; summary Total 5, Pending 1, InTransit 2, Delivered 1, Exception 1 | As expected | Pass | HubLink-Verification-Screenshots.docx, row 1 |
| 2 | AC-02 | Filter by status | Choose each status in turn | Only that status is listed; "All" shows 5 | As expected | Pass | observed, no screenshot |
| 3 | AC-03 | Summary independent of filter | Change the filter | Summary stays 5/1/2/1/1 | As expected | Pass | HubLink-Verification-Screenshots.docx, row 13 (summary unchanged under the Exception filter) |
| 4 | AC-04 | Loading indicator, no overlapping requests | mode=delay | Loading bar shown, Refresh disabled, window stays responsive | As expected | Pass | observed, no screenshot |
| 5 | AC-05 | Timeout | mode=delay | Banner "did not respond within 8 seconds" with Retry | As expected | Pass | HubLink-Verification-Screenshots.docx, row 5 |
| 6 | AC-05 | HTTP 400 | mode=bad-request | Banner "(HTTP 400)" with Retry | As expected | Pass | HubLink-Verification-Screenshots.docx, row 6 |
| 7 | AC-05 | HTTP 500 | mode=server-error | Banner "(HTTP 500)" with Retry | As expected | Pass | HubLink-Verification-Screenshots.docx, row 7 |
| 8 | AC-05 | Invalid JSON | mode=invalid-json | Banner "could not be read as shipment data" with Retry | As expected | Pass | HubLink-Verification-Screenshots.docx, row 8 |
| 9 | AC-05 | Unreachable service | Service stopped | Banner "Could not reach the shipment service" with Retry | As expected | Pass | HubLink-Verification-Screenshots.docx, row 9 |
| 10 | AC-06 | Empty result is not an error | mode=empty | "No shipments found for branch BR-001", no error banner, counts 0 | As expected | Pass | HubLink-Verification-Screenshots.docx, row 10 |
| 11 | AC-05 | Old data labeled | Load data, stop service, click Refresh | Red banner, old rows kept, status says PREVIOUSLY LOADED | As expected | Pass | observed, no screenshot |
| 12 | AC-05 | Retry recovers | Restart service, click Retry | Banner clears and data refreshes | As expected | Pass | observed, no screenshot |
| 13 | AC-07 | CSV export, filtered list | Filter Exception, Export CSV | Header plus 1 row; comma and quotes escaped | As expected | Pass | HubLink-Verification-Screenshots.docx, row 13 |
| 14 | AC-07 | CSV export, all shipments | Filter All, Export CSV | Header plus 5 rows | As expected | Pass | docs/sample-export.csv; HubLink-Verification-Screenshots.docx, row 14 |
| 15 | AC-08 | CSV export blocked when empty | mode=empty | Export CSV button disabled, no file created | As expected | Pass | HubLink-Verification-Screenshots.docx, row 10 (Export CSV greyed out) |
| 16 | AC-08 | Configuration outside the code | Edit appsettings.json | Behavior changes with no code change | As expected | Pass | n/a |

## Sample CSV (from the real API, filter All)

`docs/sample-export.csv`

```
TrackingNumber,Origin,Destination,Status,LastUpdatedUtc
HUB-1001,Cagayan de Oro,Valencia,InTransit,2026-11-10T08:30:00Z
HUB-1002,Iligan,Malaybalay,Pending,2026-11-09T13:15:00Z
HUB-1003,Valencia,Cagayan de Oro,Delivered,2026-11-08T06:45:00Z
HUB-1004,"Butuan, Agusan del Norte","Depot ""North""",Exception,2026-11-07T09:00:00Z
HUB-1005,Manolo Fortich,Valencia,InTransit,2026-11-06T12:00:00Z
```