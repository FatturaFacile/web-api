<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Plugin framework and extension marketplace (Mod 106 / Issue #256)
|--------------------------------------------------------------------------
|
| core_version: FatturaFacile core version the SemVer compatibility check of a plugin manifest runs against (defaults to the release version).
| sandbox.timeout_ms: time budget of one hook or extension point execution.
| circuit_breaker: consecutive failures that open the circuit of a plugin and seconds before one HALF_OPEN probe is allowed.
|
*/

return [
    'core_version' => env('PLUGINS_CORE_VERSION', env('APP_RELEASE', '1.0.0')),

    'sandbox' => [
        'timeout_ms' => (int) env('PLUGINS_TIMEOUT_MS', 5000),
    ],

    'circuit_breaker' => [
        'failure_threshold' => (int) env('PLUGINS_CIRCUIT_FAILURE_THRESHOLD', 5),
        'cooldown_seconds' => (int) env('PLUGINS_CIRCUIT_COOLDOWN_SECONDS', 300),
    ],
];
