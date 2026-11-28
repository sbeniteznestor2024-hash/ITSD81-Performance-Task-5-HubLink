\# Verification Checklist - HubLink



Tested on 2026-11-28 against the local HubLink service, branch BR-001.

Tested by: <your name>, <partner's name>



| # | AC | Scenario | Setup | Expected | Observed | Result | Evidence |

|---|---|---|---|---|---|---|---|

| 1 | AC-\_\_ | Load shipments | Normal settings | 5 shipments; summary Total 5, Pending 1, InTransit 2, Delivered 1, Exception 1 | As expected | Pass | screenshots/01-load.png |

| 2 | AC-\_\_ | Filter by status | Choose each status in turn | Only that status is listed; "All" shows 5 | As expected | Pass | screenshots/02-filter.png |

| 3 | AC-\_\_ | Summary independent of filter | Change the filter | Summary stays 5/1/2/1/1 | As expected | Pass | screenshots/02-filter.png |

| 4 | AC-\_\_ | Loading indicator, no overlapping requests | mode=delay | Loading bar shown, Refresh disabled, window stays responsive | As expected | Pass | screenshots/04-loading.png |

| 5 | AC-\_\_ | Timeout | mode=delay | Banner "did not respond within 8 seconds" with Retry | As expected | Pass | screenshots/05-timeout.png |

| 6 | AC-\_\_ | HTTP 400 | mode=bad-request | Banner "(HTTP 400)" with Retry | As expected | Pass | screenshots/06-http400.png |

| 7 | AC-\_\_ | HTTP 500 | mode=server-error | Banner "(HTTP 500)" with Retry | As expected | Pass | screenshots/07-http500.png |

| 8 | AC-\_\_ | Invalid JSON | mode=invalid-json | Banner "could not be read as shipment data" with Retry | As expected | Pass | screenshots/08-invalid-json.png |

| 9 | AC-\_\_ | Unreachable service | Service stopped | Banner "Could not reach the shipment service" with Retry | As expected | Pass | screenshots/09-unreachable.png |

| 10 | AC-\_\_ | Empty result is not an error | mode=empty | "No shipments found for branch BR-001", no error banner, counts 0 | As expected | Pass | screenshots/10-empty.png |

| 11 | AC-\_\_ | Old data labeled | Load data, stop service, click Refresh | Red banner, old rows kept, status says PREVIOUSLY LOADED | As expected | Pass | screenshots/11-previously-loaded.png |

| 12 | AC-\_\_ | Retry recovers | Restart service, click Retry | Banner clears and data refreshes | As expected | Pass | screenshots/12-retry.png |

| 13 | AC-\_\_ | CSV export, filtered list | Filter Exception, Export CSV | Header plus 1 row; comma and quotes escaped | As expected | Pass | screenshots/13-csv-filtered.png |

| 14 | AC-\_\_ | CSV export, all shipments | Filter All, Export CSV | Header plus 5 rows | As expected | Pass | docs/sample-export.csv |

| 15 | AC-\_\_ | CSV export blocked when empty | mode=empty | Export CSV button disabled, no file created | As expected | Pass | screenshots/15-export-disabled.png |

| 16 | AC-\_\_ | Configuration outside the code | Edit appsettings.json | Behavior changes with no code change | As expected | Pass | n/a |



\## Sample CSV (from the real API, filter All)



`docs/sample-export.csv`



```

TrackingNumber,Origin,Destination,Status,LastUpdatedUtc

HUB-1001,Cagayan de Oro,Valencia,InTransit,2026-11-10T08:30:00Z

HUB-1002,Iligan,Malaybalay,Pending,2026-11-09T13:15:00Z

HUB-1003,Valencia,Cagayan de Oro,Delivered,2026-11-08T06:45:00Z

HUB-1004,"Butuan, Agusan del Norte","Depot ""North""",Exception,2026-11-07T09:00:00Z

HUB-1005,Manolo Fortich,Valencia,InTransit,2026-11-06T12:00:00Z

```

