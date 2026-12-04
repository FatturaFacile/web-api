<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Queries;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Observability\Domain\Enums\IncidentStatus;
use Modules\Observability\Snapshots\WindowStatsCalculator;

/**
 * Read model of the Golden Signals dashboard: latency (p50 / p95 / p99), traffic, errors and saturation of the window, a time series of
 * them (every step is the difference of two snapshots) and the incidents that are open right now.
 */
final class GoldenSignalsHandler
{
    public function __construct(private readonly WindowStatsCalculator $calculator) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(int $windowMinutes = 60, int $points = 30): array
    {
        $now = now();
        $stats = $this->calculator->platform($windowMinutes, $now);
        $step = max(1, intdiv($windowMinutes, max(1, $points)));
        $series = [];

        for ($i = $points - 1; $i >= 0; $i--) {
            $end = $now->copy()->subMinutes($i * $step);
            $slice = $this->calculator->platform($step, $end);

            if (! $slice->hasData) {
                continue;
            }

            $series[] = [
                'at' => $end->toIso8601String(),
                'requests_per_second' => $slice->requestsPerSecond(),
                'error_rate_percent' => $slice->errorRatePercent(),
                'p50_ms' => $slice->p50Ms,
                'p95_ms' => $slice->p95Ms,
                'p99_ms' => $slice->p99Ms,
                'queue_depth' => $slice->queueDepth,
                'workers_active' => $slice->workersActive,
                'db_saturation_percent' => $slice->dbSaturationPercent,
            ];
        }

        return [
            'window_minutes' => $windowMinutes,
            'generated_at' => $now->toIso8601String(),
            'has_data' => $stats->hasData,
            'current' => $stats->toArray(),
            'series' => $series,
            'open_incidents' => $this->openIncidents(),
            'last_snapshot_at' => $this->lastSnapshot($now),
        ];
    }

    /**
     * @return array<string, int>
     */
    private function openIncidents(): array
    {
        $counts = DB::table('observability_alert_incidents')->whereIn('status', IncidentStatus::active())->selectRaw('severity, COUNT(*) AS total')->groupBy('severity')->pluck('total', 'severity');

        return [
            'info' => (int) ($counts['info'] ?? 0),
            'warning' => (int) ($counts['warning'] ?? 0),
            'critical' => (int) ($counts['critical'] ?? 0),
        ];
    }

    private function lastSnapshot(Carbon $now): ?string
    {
        $at = DB::table('observability_metric_snapshots')->where('recorded_at', '<=', $now->format('Y-m-d H:i:s.u'))->max('recorded_at');

        return $at === null ? null : Carbon::parse((string) $at)->toIso8601String();
    }
}
