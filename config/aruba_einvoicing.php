<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Aruba Fatturazione Elettronica API v2
|--------------------------------------------------------------------------
|
| Reference: https://fatturazioneelettronica.aruba.it/apidoc/v2/docs.html
| Every label shown to the user lives in the translation seeders (group ARUBA); only technical values are configured here.
*/

return [
    'environments' => [
        'demo' => [
            'auth_url' => env('ARUBA_DEMO_AUTH_URL', 'https://demoauth.fatturazioneelettronica.aruba.it'),
            'ws_url' => env('ARUBA_DEMO_WS_URL', 'https://demows.fatturazioneelettronica.aruba.it'),
        ],
        'production' => [
            'auth_url' => env('ARUBA_PRODUCTION_AUTH_URL', 'https://auth.fatturazioneelettronica.aruba.it'),
            'ws_url' => env('ARUBA_PRODUCTION_WS_URL', 'https://ws.fatturazioneelettronica.aruba.it'),
        ],
    ],

    // SDI recipient code (Codice Destinatario) of the Aruba channel, shown as the default in the tenant configuration.
    'recipient_code' => 'KRRH6B9',

    // Maximum size of an uploaded file (XML or P7M), checked before calling Aruba (HTTP 413 otherwise).
    'max_file_bytes' => 5 * 1024 * 1024,

    'timeout_seconds' => 30,
    'http_retries' => 2,

    // Per-IP limits per minute (chapter 3). The upload limit does not apply to accounts with a tier above 0.
    'rate_limits' => [
        'auth' => 1,
        'upload' => 30,
        'search' => 12,
        'other' => 120,
    ],

    // Tier => [hourly requests, annual requests] (leaky bucket, chapter 4).
    'tiers' => [
        0 => ['hourly' => 60, 'annual' => 10_000],
        1 => ['hourly' => 600, 'annual' => 100_000],
        2 => ['hourly' => 3_000, 'annual' => 500_000],
        3 => ['hourly' => 6_000, 'annual' => 1_000_000],
        4 => ['hourly' => 12_000, 'annual' => 2_000_000],
        5 => ['hourly' => 18_000, 'annual' => 3_000_000],
        6 => ['hourly' => 30_000, 'annual' => 5_000_000],
    ],

    // Search windows are limited to two days by Aruba.
    'search_window_days' => 2,
    'sync_lookback_days' => 30,

    // Aruba callbacks: optional allow-list of the source IPs (comma separated, empty = not checked).
    'webhook_allowed_ips' => array_values(array_filter(array_map('trim', explode(',', (string) env('ARUBA_WEBHOOK_ALLOWED_IPS', ''))))),

    'storage_disk' => env('ARUBA_STORAGE_DISK', 'local'),
    'storage_path' => 'aruba',
];
