<?php

declare(strict_types=1);

namespace Modules\Observability\Snapshots;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;

/**
 * RED / USE figures of a window. Platform-wide values come from the difference of two metric snapshots; the HTTP figures of a single tenant come
 * from its endpoint samples (every slow request plus a ratio of the others, so the tenant error rate is an estimate).
 */
final class WindowStatsCalculator
{
    /**
     * @return WindowStats empty (hasData = false) when fewer than two snapshots cover the window
     */
    public function platform(int $windowMinutes, ?Carbon $now = null): WindowStats
    {
        $now ??= now();
        $end = $this->latest($now);

        if ($end === null) {
            return WindowStats::empty();
        }

        $start = $this->latestAtOrBefore($now->copy()->subMinutes($windowMinutes), $end);

        if ($start === null) {
            // Younger than the window: use the oldest snapshot still inside it.
            $start = DB::table('observability_metric_snapshots')
                ->where('recorded_at', '>=', $now->copy()->subMinutes($windowMinutes)->format('Y-m-d H:i:s.u'))
                ->where('recorded_at', '<', $end->recorded_at)
                ->orderBy('recorded_at')
                ->first();
        }

        return $start === null ? WindowStats::empty() : $this->between($start, $end);
    }

    /**
     * Difference of two snapshots (counter resets after a deploy or a cache flush count as "since the reset").
     */
    public function between(object $start, object $end): WindowStats
    {
        $requests = $this->delta($start->requests_total, $end->requests_total);
        $durationCount = $this->delta($start->duration_count, $end->duration_count);
        $startBuckets = $this->decode($start->duration_buckets);
        $endBuckets = $this->decode($end->duration_buckets);
        $buckets = [];

        foreach ($endBuckets as $bound => $cumulative) {
            $buckets[$bound] = $this->delta((int) ($startBuckets[$bound] ?? 0), (int) $cumulative);
        }

        $quantile = static fn (float $q): ?float => ($seconds = HistogramQuantile::estimate($buckets, $durationCount, $q)) === null ? null : round($seconds * 1000, 2);

        $hits = $this->delta($start->cache_hits_total, $end->cache_hits_total);
        $misses = $this->delta($start->cache_misses_total, $end->cache_misses_total);
        $saturation = $end->db_connections !== null && (int) $end->db_max_connections > 0 ? round((int) $end->db_connections / (int) $end->db_max_connections * 100, 2) : null;

        return new WindowStats(
            hasData: true,
            requests: $requests,
            errors: $this->delta($start->errors_total, $end->errors_total),
            p50Ms: $quantile(0.50),
            p95Ms: $quantile(0.95),
            p99Ms: $quantile(0.99),
            jobs: $this->delta($start->jobs_total, $end->jobs_total),
            jobsFailed: $this->delta($start->jobs_failed_total, $end->jobs_failed_total),
            slowQueries: $this->delta($start->slow_queries_total, $end->slow_queries_total),
            cacheHitRatio: $hits + $misses > 0 ? round($hits / ($hits + $misses), 4) : null,
            queueDepth: (int) $end->queue_depth,
            workersActive: (int) $end->workers_active,
            dbSaturationPercent: $saturation,
            healthFailures: (int) $end->health_failures,
            connectors: array_map('strval', $this->decode($end->connectors)),
            memoryMb: (int) $end->memory_mb,
            windowSeconds: max(1, Carbon::parse($end->recorded_at)->diffInSeconds(Carbon::parse($start->recorded_at), true)),
        );
    }

    /**
     * HTTP figures of one tenant over the window, from its endpoint samples.
     */
    public function tenant(string $tenantId, int $windowMinutes, ?Carbon $now = null): WindowStats
    {
        $now ??= now();
        $rows = DB::table('observability_endpoint_samples')
            ->where('tenant_id', $tenantId)
            ->where('captured_at', '>=', $now->copy()->subMinutes($windowMinutes)->format('Y-m-d H:i:s'))
            ->where('captured_at', '<=', $now->format('Y-m-d H:i:s'))
            ->get(['status_code', 'duration_ms']);

        if ($rows->isEmpty()) {
            return WindowStats::empty();
        }

        $durations = $rows->pluck('duration_ms')->map(static fn ($value): float => (float) $value)->sort()->values()->all();

        return new WindowStats(
            hasData: true,
            requests: $rows->count(),
            errors: $rows->filter(static fn (object $row): bool => (int) $row->status_code >= 500)->count(),
            p50Ms: $this->percentile($durations, 0.50),
            p95Ms: $this->percentile($durations, 0.95),
            p99Ms: $this->percentile($durations, 0.99),
            windowSeconds: $windowMinutes * 60,
        );
    }

    /**
     * Newest snapshot taken up to $now.
     */
    public function latest(Carbon $now): ?object
    {
        return DB::table('observability_metric_snapshots')
            ->where('recorded_at', '<=', $now->format('Y-m-d H:i:s.u'))
            ->orderByDesc('recorded_at')
            ->first();
    }

    private function latestAtOrBefore(Carbon $moment, object $end): ?object
    {
        return DB::table('observability_metric_snapshots')
            ->where('recorded_at', '<=', $moment->format('Y-m-d H:i:s.u'))
            ->where('recorded_at', '<', $end->recorded_at)
            ->orderByDesc('recorded_at')
            ->first();
    }

    private function delta(int|string|null $start, int|string|null $end): int
    {
        $start = (int) $start;
        $end = (int) $end;

        return $end >= $start ? $end - $start : $end;
    }

    /**
     * @return array<string, mixed>
     */
    private function decode(mixed $json): array
    {
        if (! is_string($json) || $json === '') {
            return [];
        }

        $decoded = json_decode($json, true);

        return is_array($decoded) ? $decoded : [];
    }

    /**
     * @param  list<float>  $sorted
     */
    private function percentile(array $sorted, float $quantile): float
    {
        $index = (int) ceil($quantile * count($sorted)) - 1;

        return round($sorted[max(0, min(count($sorted) - 1, $index))], 2);
    }
}
