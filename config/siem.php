<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| SIEM, active sessions and technical logs (Mod 113 / Issue #359)
|--------------------------------------------------------------------------
*/

return [
    'enabled' => env('SIEM_ENABLED', true),

    // Failed authentications inside the window: a burst from one address or against one account is an anomaly.
    'brute_force' => [
        'window_minutes' => (int) env('SIEM_BRUTE_FORCE_WINDOW_MINUTES', 15),
        'ip_threshold' => (int) env('SIEM_BRUTE_FORCE_IP_THRESHOLD', 10),
        'account_threshold' => (int) env('SIEM_BRUTE_FORCE_ACCOUNT_THRESHOLD', 5),
    ],

    // Two successful authentications of one user further apart than a plane can fly in the elapsed time.
    'impossible_travel' => [
        'enabled' => (bool) env('SIEM_IMPOSSIBLE_TRAVEL_ENABLED', true),
        'max_speed_kmh' => (float) env('SIEM_IMPOSSIBLE_TRAVEL_MAX_SPEED_KMH', 900),
        'min_distance_km' => (float) env('SIEM_IMPOSSIBLE_TRAVEL_MIN_DISTANCE_KM', 50),
        'lookback_hours' => 24,
        'block_minutes' => 60,
    ],

    'sessions' => [
        // Seconds between two writes of the last activity of a session.
        'activity_write_interval' => 60,
    ],

    // Address geolocation. Without a database the resolver reads the headers of a trusted edge (Cloudflare / reverse proxy)
    // when `trust_headers` is on, then the static overrides (CIDR or exact address), and falls back to "unknown".
    'geoip' => [
        'trust_headers' => (bool) env('SIEM_GEOIP_TRUST_HEADERS', false),
        'overrides' => [
            // '203.0.113.0/24' => ['country' => 'CH', 'city' => 'Zurich', 'latitude' => 47.3769, 'longitude' => 8.5417],
        ],
    ],

    'telemetry' => [
        'max_batch' => 100,
        'max_message_length' => 2000,
        'max_stack_length' => 20000,
        'public_throttle' => '30,1',
    ],

    // Minimum retention of the administrator access log (Garante Privacy, Provvedimento 27/11/2008: six months).
    'retention' => [
        'access_log_min_months' => 6,
    ],

    // Routes whose use is journaled as personal data access (nLPD / OFDo art. 4): path prefix under api/v1 => entity type.
    'personal_data_routes' => [
        'employees' => 'Employee',
        'contacts' => 'Contact',
        'customers' => 'Customer',
        'patients' => 'Patient',
        'payroll' => 'Payroll',
        'users' => 'User',
    ],

    'export' => [
        'recent_hours' => 24,
        'max_rows' => 50000,
    ],
];
