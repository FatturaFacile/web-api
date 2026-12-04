<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Master Data Management (Mod 145, Issue #391)
|--------------------------------------------------------------------------
|
| Registry credentials live in config/services.php (zefix, uid_bfs, vies, registro_imprese). This file holds the behaviour of the lookup cache,
| the circuit breaker, the duplicate engine and the batch scanner.
|
*/

return [
    'registry' => [
        // Seconds a successful lookup stays cached (the same key typed again costs no registry call).
        'cache_ttl' => (int) env('MDM_REGISTRY_CACHE_TTL', 21600),
        'max_results' => 10,
        'circuit_breaker' => [
            // Consecutive failed lookups before a registry is skipped, and for how many seconds.
            'threshold' => (int) env('MDM_BREAKER_THRESHOLD', 3),
            'cooldown' => (int) env('MDM_BREAKER_COOLDOWN', 300),
        ],
    ],

    'duplicates' => [
        // Scores below this percentage are not reported.
        'min_score' => (float) env('MDM_DUPLICATE_MIN_SCORE', 55),
        'max_results' => 10,
        // Stored partners loaded and scored per detection.
        'candidate_pool' => 300,
        // Trigram similarity under this value is not a name match (pg_trgm default threshold is 0.3; business names need stricter).
        'trigram_floor' => 0.45,
        'corroboration_bonus' => 6.0,
    ],

    'batch' => [
        'chunk_size' => (int) env('MDM_BATCH_CHUNK', 50),
        // Registry calls per minute of the whole batch (the registries rate limit anonymous clients).
        'registry_calls_per_minute' => (int) env('MDM_BATCH_CALLS_PER_MINUTE', 30),
        // A partner verified more recently than this many days is not queried again.
        'reverify_after_days' => 90,
        'queue' => env('MDM_BATCH_QUEUE', 'default'),
    ],
];
