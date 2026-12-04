<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Mobile and handheld scanning (Mod 055 / issue 342)
|--------------------------------------------------------------------------
|
| near_expiry_days: a lot that expires within this many days is flagged "near expiry" (amber) when scanned.
| heartbeat_stale_minutes: a device that sent no heartbeat for this long is shown offline.
| application_package: Android package of the scanning app the provisioning profiles target.
| intent: action and category of the broadcast the vendor scanner services send to the app.
| conflict_policy: what happens to a refused offline event when neither the scanner profile nor the company setting says
|   (manual, server_wins, last_write_wins, merge_quantities).
*/
return [
    'conflict_policy' => env('WMS_SCANNING_CONFLICT_POLICY', 'manual'),
    'near_expiry_days' => (int) env('WMS_SCANNING_NEAR_EXPIRY_DAYS', 30),
    'heartbeat_stale_minutes' => (int) env('WMS_SCANNING_HEARTBEAT_STALE_MINUTES', 5),
    'application_package' => env('WMS_SCANNING_APP_PACKAGE', 'ch.fatturafacile.wms'),
    'intent' => [
        'action' => env('WMS_SCANNING_INTENT_ACTION', 'ch.fatturafacile.wms.SCAN'),
        'category' => env('WMS_SCANNING_INTENT_CATEGORY', 'android.intent.category.DEFAULT'),
    ],
];
