<?php

declare(strict_types=1);

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/ObservabilitySupport.php';

/**
 * A metric snapshot (cumulative counters), by default one with no traffic.
 *
 * @param  array<string, mixed>  $overrides
 */
function opsSnapshot(array $overrides = []): void
{
    $at = $overrides['recorded_at'] ?? now();
    $at = $at instanceof Carbon ? $at->format('Y-m-d H:i:s.u') : $at;

    DB::table('observability_metric_snapshots')->insert(array_merge([
        'id' => (string) Str::uuid7(), 'tenant_id' => null, 'requests_total' => 0, 'errors_total' => 0, 'duration_count' => 0, 'duration_sum' => 0,
        'duration_buckets' => json_encode([]), 'jobs_total' => 0, 'jobs_failed_total' => 0, 'slow_queries_total' => 0, 'cache_hits_total' => 0,
        'cache_misses_total' => 0, 'queue_depth' => 0, 'workers_active' => 1, 'db_connections' => null, 'db_max_connections' => null, 'memory_mb' => 64,
        'auth_requests_total' => 0, 'auth_errors_total' => 0, 'health_failures' => 0, 'db_healthy' => true, 'connectors' => json_encode([]),
    ], $overrides, ['recorded_at' => $at]));
}

/**
 * Two snapshots a minute apart that describe a window with the given traffic: 1000 requests, $errors of them 5xx, and p95 near 0.4 s.
 */
function opsTrafficWindow(int $errors = 0, int $minutesAgo = 5): void
{
    $buckets = ['0.1' => 0, '0.5' => 0, '1' => 0, '5' => 0];
    opsSnapshot(['recorded_at' => now()->subMinutes($minutesAgo), 'duration_buckets' => json_encode($buckets)]);
    opsSnapshot([
        'recorded_at' => now(),
        'requests_total' => 1000,
        'errors_total' => $errors,
        'duration_count' => 1000,
        'duration_buckets' => json_encode(['0.1' => 500, '0.5' => 980, '1' => 1000, '5' => 1000]),
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function opsRule(array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('observability_alert_rules')->insert(array_merge([
        'id' => $id, 'tenant_id' => null, 'runbook_id' => null, 'name' => 'Error rate', 'metric' => 'http_error_rate', 'component' => null,
        'operator' => '>', 'threshold' => 5, 'window_minutes' => 10, 'severity' => 'critical', 'cooldown_minutes' => 15, 'consecutive_breaches' => 1,
        'channels' => json_encode([]), 'enabled' => true, 'breach_count' => 0, 'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function opsIncident(array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('observability_alert_incidents')->insert(array_merge([
        'id' => $id, 'tenant_id' => null, 'rule_id' => null, 'runbook_id' => null, 'fingerprint' => hash('sha256', $id), 'title' => 'API errors',
        'metric' => 'http_error_rate', 'severity' => 'critical', 'status' => 'open', 'component' => 'core_api', 'observed_value' => 12, 'threshold' => 5,
        'is_public' => false, 'occurrences' => 1, 'opened_at' => now()->subMinutes(10), 'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * @return array<string, mixed>
 */
function opsRuleBody(array $overrides = []): array
{
    return array_merge([
        'name' => 'Latency p95', 'metric' => 'http_p95_ms', 'operator' => '>', 'threshold' => 800, 'window_minutes' => 5, 'severity' => 'warning',
        'cooldown_minutes' => 10, 'channels' => [['type' => 'email', 'target' => 'oncall@example.com']],
    ], $overrides);
}

/**
 * @return array<string, mixed>
 */
function opsRunbookBody(array $overrides = []): array
{
    return array_merge([
        'title' => 'API error spike',
        'summary' => 'Steps to follow when the 5xx rate rises.',
        'steps' => [['title' => 'Check the deploy', 'detail' => 'Was something released in the last hour?'], ['title' => 'Roll back']],
        'diagnostics' => [['label' => 'Tail the log', 'command' => 'php artisan pail']],
        'escalation' => [['level' => 1, 'contact' => 'oncall@example.com', 'after_minutes' => 0], ['level' => 2, 'contact' => 'cto@example.com', 'after_minutes' => 30]],
        'oncall' => ['rotation' => 'weekly', 'timezone' => 'Europe/Rome', 'members' => [['name' => 'Anna', 'contact' => 'anna@example.com']]],
    ], $overrides);
}
