<?php

declare(strict_types=1);

namespace Modules\Observability\Slo;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Snapshots\HistogramQuantile;
use Modules\Observability\Snapshots\WindowStatsCalculator;

/**
 * Service Level Indicators (availability, share of fast requests) of the five core components, the Service Level Objectives set for them and the
 * error budget left. Availability of the API and of the authentication comes from the request / error counters, of the workers from the job
 * failure ratio, of the database from the health probe, of electronic invoicing from the probes of the SDI connector.
 */
final class SloCalculator
{
    public function __construct(private readonly WindowStatsCalculator $calculator) {}

    /**
     * @return array{component: string, availability_target: float, latency_target_ms: int, latency_compliance_target: float, window_days: int}
     */
    public function objective(StatusComponent $component): array
    {
        $row = DB::table('observability_slo_objectives')->where('component', $component->value)->first();
        /** @var array{availability_target: float, latency_target_ms: int, latency_compliance_target: float, window_days: int} $default */
        $default = array_merge(
            ['availability_target' => 99.9, 'latency_target_ms' => 500, 'latency_compliance_target' => 95.0, 'window_days' => 30],
            (array) config('observability.slo.defaults.'.$component->value, []),
        );

        if ($row === null) {
            return ['component' => $component->value] + $default;
        }

        return [
            'component' => $component->value,
            'availability_target' => (float) $row->availability_target,
            'latency_target_ms' => (int) $row->latency_target_ms,
            'latency_compliance_target' => (float) $row->latency_compliance_target,
            'window_days' => (int) $row->window_days,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function report(?Carbon $now = null): array
    {
        $now ??= now();

        return array_map(fn (StatusComponent $component): array => $this->forComponent($component, $now), StatusComponent::cases());
    }

    /**
     * @return array<string, mixed>
     */
    public function forComponent(StatusComponent $component, ?Carbon $now = null): array
    {
        $now ??= now();
        $objective = $this->objective($component);
        $from = $now->copy()->subDays($objective['window_days']);
        $availability = $this->availability($component, $from, $now);
        $latency = $this->latencyCompliance($component, $from, $now, $objective['latency_target_ms']);
        $allowed = max(0.0001, 100 - $objective['availability_target']);
        $consumed = $availability === null ? 0.0 : max(0.0, 100 - $availability);
        $remaining = max(0.0, (1 - $consumed / $allowed) * 100);
        $budgetMinutes = $objective['window_days'] * 1440 * ($allowed / 100);

        $status = 'no_data';

        if ($availability !== null) {
            $status = match (true) {
                $availability < $objective['availability_target'] => 'breached',
                $remaining < 25.0 => 'at_risk',
                default => 'meeting',
            };
        }

        return [
            'component' => $component->value,
            'objective' => $objective,
            'availability_percent' => $availability === null ? null : round($availability, 3),
            'latency_compliance_percent' => $latency === null ? null : round($latency, 3),
            'latency_met' => $latency === null ? null : $latency >= $objective['latency_compliance_target'],
            'error_budget' => [
                'allowed_percent' => round($allowed, 4),
                'consumed_percent' => round(min($consumed, 100.0), 4),
                'remaining_percent' => round($remaining, 2),
                'remaining_minutes' => round($budgetMinutes * $remaining / 100, 1),
                'total_minutes' => round($budgetMinutes, 1),
            ],
            'status' => $status,
        ];
    }

    /**
     * Availability SLI in percent over [from, to]; null when no data covers the interval.
     */
    public function availability(StatusComponent $component, Carbon $from, Carbon $to): ?float
    {
        return match ($component) {
            StatusComponent::CoreApi => $this->ratio($from, $to, 'requests_total', 'errors_total'),
            StatusComponent::Authentication => $this->ratio($from, $to, 'auth_requests_total', 'auth_errors_total'),
            StatusComponent::BackgroundWorkers => $this->ratio($from, $to, 'jobs_total', 'jobs_failed_total'),
            StatusComponent::Database => $this->databaseHealth($from, $to),
            StatusComponent::ElectronicInvoicing => $this->connectorUptime($from, $to),
        };
    }

    public function latencyCompliance(StatusComponent $component, Carbon $from, Carbon $to, int $targetMs): ?float
    {
        if ($component === StatusComponent::ElectronicInvoicing) {
            $checks = DB::table('observability_connector_checks')
                ->where('connector_key', 'sdi')
                ->where('ok', true)
                ->whereBetween('checked_at', [$from->format('Y-m-d H:i:s.u'), $to->format('Y-m-d H:i:s.u')]);
            $total = (clone $checks)->count();

            return $total === 0 ? null : (clone $checks)->where('latency_ms', '<=', $targetMs)->count() / $total * 100;
        }

        if ($component !== StatusComponent::CoreApi && $component !== StatusComponent::Authentication) {
            return null;
        }

        [$start, $end] = $this->edges($from, $to);

        if ($start === null || $end === null) {
            return null;
        }

        $startBuckets = json_decode((string) $start->duration_buckets, true) ?: [];
        $endBuckets = json_decode((string) $end->duration_buckets, true) ?: [];
        $buckets = [];

        foreach ($endBuckets as $bound => $cumulative) {
            $previous = (int) ($startBuckets[$bound] ?? 0);
            $buckets[$bound] = (int) $cumulative >= $previous ? (int) $cumulative - $previous : (int) $cumulative;
        }

        $count = (int) $end->duration_count >= (int) $start->duration_count ? (int) $end->duration_count - (int) $start->duration_count : (int) $end->duration_count;
        $share = HistogramQuantile::shareAtOrBelow($buckets, $count, $targetMs / 1000);

        return $share === null ? null : $share * 100;
    }

    /**
     * @return array{0: object|null, 1: object|null}
     */
    private function edges(Carbon $from, Carbon $to): array
    {
        $end = $this->calculator->latest($to);

        if ($end === null) {
            return [null, null];
        }

        $start = DB::table('observability_metric_snapshots')
            ->where('recorded_at', '<=', $from->format('Y-m-d H:i:s.u'))
            ->where('recorded_at', '<', $end->recorded_at)
            ->orderByDesc('recorded_at')
            ->first()
            ?? DB::table('observability_metric_snapshots')
                ->where('recorded_at', '>=', $from->format('Y-m-d H:i:s.u'))
                ->where('recorded_at', '<', $end->recorded_at)
                ->orderBy('recorded_at')
                ->first();

        return [$start, $start === null ? null : $end];
    }

    private function ratio(Carbon $from, Carbon $to, string $totalColumn, string $errorColumn): ?float
    {
        [$start, $end] = $this->edges($from, $to);

        if ($start === null || $end === null) {
            return null;
        }

        $total = (int) $end->{$totalColumn} >= (int) $start->{$totalColumn} ? (int) $end->{$totalColumn} - (int) $start->{$totalColumn} : (int) $end->{$totalColumn};
        $errors = (int) $end->{$errorColumn} >= (int) $start->{$errorColumn} ? (int) $end->{$errorColumn} - (int) $start->{$errorColumn} : (int) $end->{$errorColumn};

        return $total === 0 ? 100.0 : max(0.0, (1 - min($errors, $total) / $total) * 100);
    }

    private function databaseHealth(Carbon $from, Carbon $to): ?float
    {
        $rows = DB::table('observability_metric_snapshots')->whereBetween('recorded_at', [$from->format('Y-m-d H:i:s.u'), $to->format('Y-m-d H:i:s.u')]);
        $total = (clone $rows)->count();

        return $total === 0 ? null : (clone $rows)->where('db_healthy', true)->count() / $total * 100;
    }

    private function connectorUptime(Carbon $from, Carbon $to): ?float
    {
        $checks = DB::table('observability_connector_checks')
            ->where('connector_key', 'sdi')
            ->whereBetween('checked_at', [$from->format('Y-m-d H:i:s.u'), $to->format('Y-m-d H:i:s.u')]);
        $total = (clone $checks)->count();

        return $total === 0 ? null : (clone $checks)->where('ok', true)->count() / $total * 100;
    }
}
