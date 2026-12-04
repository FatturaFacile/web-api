<?php

declare(strict_types=1);

namespace Modules\Observability\Snapshots;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Metrics\MetricCatalog;
use Modules\Observability\Metrics\MetricsRegistry;
use Modules\Observability\Metrics\ScrapeTimeCollector;

/**
 * Stores one point in time of the cumulative RED / USE counters. Counters only grow, so the traffic of any window is the difference of the
 * snapshots at its edges (see WindowStatsCalculator); gauges (queue depth, workers, connections) are read from the newest one.
 */
final class MetricSnapshotRecorder
{
    public function __construct(
        private readonly MetricsRegistry $registry,
        private readonly ScrapeTimeCollector $gauges,
        private readonly HealthChecker $health,
    ) {}

    /**
     * @return array<string, mixed> the stored row
     */
    public function record(?Carbon $at = null): array
    {
        $this->gauges->collect();
        $metrics = $this->registry->collect();
        $health = $this->health->check();

        $requests = 0;
        $errors = 0;
        $authRequests = 0;
        $authErrors = 0;

        foreach ($metrics[MetricCatalog::HTTP_REQUESTS]['series'] ?? [] as $series) {
            $value = (int) round($series['value']);
            $requests += $value;
            $isError = str_starts_with($series['labels']['status'] ?? '', '5');
            $errors += $isError ? $value : 0;

            if (str_contains($series['labels']['route'] ?? '', 'auth')) {
                $authRequests += $value;
                $authErrors += $isError ? $value : 0;
            }
        }

        $buckets = [];
        $durationCount = 0;
        $durationSum = 0.0;

        foreach ($metrics[MetricCatalog::HTTP_DURATION]['series'] ?? [] as $series) {
            foreach ($series['buckets'] ?? [] as $bound => $cumulative) {
                $buckets[(string) $bound] = ($buckets[(string) $bound] ?? 0) + $cumulative;
            }

            $durationCount += $series['count'] ?? 0;
            $durationSum += $series['sum'] ?? 0.0;
        }

        $jobs = 0;
        $failedJobs = 0;

        foreach ($metrics[MetricCatalog::QUEUE_JOBS]['series'] ?? [] as $series) {
            $value = (int) round($series['value']);
            $status = $series['labels']['status'] ?? '';

            if ($status === 'failed') {
                $failedJobs += $value;
                $jobs += $value;
            } elseif ($status === 'processed' || $status === 'success' || $status === 'completed') {
                $jobs += $value;
            }
        }

        $slow = 0;

        foreach ($metrics[MetricCatalog::DB_SLOW_QUERIES]['series'] ?? [] as $series) {
            $slow += (int) round($series['value']);
        }

        $hits = 0;
        $misses = 0;

        foreach ($metrics[MetricCatalog::CACHE_OPERATIONS]['series'] ?? [] as $series) {
            if (($series['labels']['result'] ?? '') === 'hit') {
                $hits += (int) round($series['value']);
            } else {
                $misses += (int) round($series['value']);
            }
        }

        $queueDepth = 0;

        foreach ($metrics[MetricCatalog::QUEUE_DEPTH]['series'] ?? [] as $series) {
            $queueDepth += (int) round($series['value']);
        }

        $connections = null;

        foreach ($metrics[MetricCatalog::PG_CONNECTIONS]['series'] ?? [] as $series) {
            $connections = ($connections ?? 0) + (int) round($series['value']);
        }

        $maxConnections = isset($metrics[MetricCatalog::PG_MAX_CONNECTIONS]['series'][0]) ? (int) round($metrics[MetricCatalog::PG_MAX_CONNECTIONS]['series'][0]['value']) : null;
        $workers = isset($metrics[MetricCatalog::QUEUE_WORKERS]['series'][0]) ? (int) round($metrics[MetricCatalog::QUEUE_WORKERS]['series'][0]['value']) : 0;

        $row = [
            'id' => (string) Str::uuid7(),
            'tenant_id' => null,
            'requests_total' => $requests,
            'errors_total' => $errors,
            'duration_count' => $durationCount,
            'duration_sum' => round($durationSum, 6),
            'duration_buckets' => json_encode($buckets, JSON_THROW_ON_ERROR),
            'jobs_total' => $jobs,
            'jobs_failed_total' => $failedJobs,
            'slow_queries_total' => $slow,
            'cache_hits_total' => $hits,
            'cache_misses_total' => $misses,
            'queue_depth' => $queueDepth,
            'workers_active' => $workers,
            'db_connections' => $connections,
            'db_max_connections' => $maxConnections,
            'memory_mb' => (int) ceil(memory_get_peak_usage(true) / 1_048_576),
            'auth_requests_total' => $authRequests,
            'auth_errors_total' => $authErrors,
            'health_failures' => $health['failures'],
            'db_healthy' => $health['db'],
            'connectors' => json_encode($this->connectorStatuses(), JSON_THROW_ON_ERROR),
            'recorded_at' => ($at ?? now())->format('Y-m-d H:i:s.u'),
        ];

        DB::table('observability_metric_snapshots')->insert($row);

        return $row;
    }

    /**
     * @return array<string, string>
     */
    private function connectorStatuses(): array
    {
        /** @var array<string, string> $statuses */
        $statuses = DB::table('observability_connector_statuses')->pluck('status', 'connector_key')->all();

        return $statuses;
    }
}
