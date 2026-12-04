<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Universal supplier catalogue (Mod 205 / Issue #451)
    |--------------------------------------------------------------------------
    */

    // Queue and storage disk of the price list imports (a price list can be several hundred MB: never process it in the request).
    'queue' => env('SUPPLIER_CATALOG_QUEUE', 'catalog-imports'),
    'disk' => env('SUPPLIER_CATALOG_DISK', 'local'),

    // Articles per bulk upsert batch of the streaming importer, and the largest accepted upload in megabytes.
    'batch_size' => (int) env('SUPPLIER_CATALOG_BATCH_SIZE', 2000),
    'max_upload_mb' => (int) env('SUPPLIER_CATALOG_MAX_UPLOAD_MB', 1024),

    // Price diff alert threshold in percent when an upload names none.
    'default_diff_threshold' => 5.0,

    // Just-in-time promotion: markup on cost for the sale price of a new product, and the VAT rate when the file carries none.
    'default_markup_percent' => (float) env('SUPPLIER_CATALOG_DEFAULT_MARKUP', 30),
    'default_vat_rate' => ['EUR' => 22.0, 'CHF' => 8.1],

    // Largest number of competing supplier offers read per material line of the comparison.
    'max_offers_per_line' => 100,

    // Proofs of origin (EUR.1, REX, approved exporter): days before the end of validity at which the staff is alerted, the roles
    // that receive the alert and the largest attachment in kilobytes.
    'origin_alert_days' => [30, 15, 7, 0],
    'origin_alert_roles' => ['owner', 'admin', 'purchasing', 'procurement_manager'],
    'origin_max_attachment_kb' => 10240,
];
