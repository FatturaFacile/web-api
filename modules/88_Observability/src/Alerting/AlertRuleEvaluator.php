<?php

declare(strict_types=1);

namespace Modules\Observability\Alerting;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Domain\Enums\AlertMetric;
use Modules\Observability\Domain\Enums\IncidentStatus;
use Modules\Observability\Snapshots\WindowStats;
use Modules\Observability\Snapshots\WindowStatsCalculator;

/**
 * Evaluates every enabled alert rule against the metrics of its window. A breach has to last `consecutive_breaches` evaluations to open an incident;
 * while the incident stays open the same fingerprint is updated instead of duplicated (deduplication), the notification is repeated at most once per
 * cooldown, and the incident closes by itself, with a notice, once the metric is back inside the threshold (auto-resolution).
 */
final class AlertRuleEvaluator
{
    public function __construct(
        private readonly WindowStatsCalculator $calculator,
        private readonly AlertNotifier $notifier,
    ) {}

    /**
     * @return array{evaluated: int, opened: int, resolved: int, reminders: int, skipped: int}
     */
    public function evaluate(?Carbon $now = null): array
    {
        $now ??= now();
        $summary = ['evaluated' => 0, 'opened' => 0, 'resolved' => 0, 'reminders' => 0, 'skipped' => 0];
        $cache = [];

        $rules = DB::table('observability_alert_rules')->where('enabled', true)->whereNull('deleted_at')->orderBy('created_at')->get();

        foreach ($rules as $rule) {
            $metric = AlertMetric::tryFrom((string) $rule->metric);

            if ($metric === null) {
                $summary['skipped']++;

                continue;
            }

            $scope = $rule->tenant_id !== null && $metric->isTenantScopable() ? (string) $rule->tenant_id : null;
            $key = ($scope ?? 'platform').':'.$rule->window_minutes;
            $cache[$key] ??= $scope !== null
                ? $this->calculator->tenant($scope, (int) $rule->window_minutes, $now)
                : $this->calculator->platform((int) $rule->window_minutes, $now);

            DB::table('observability_alert_rules')->where('id', $rule->id)->update(['last_evaluated_at' => $now]);

            /** @var WindowStats $stats */
            $stats = $cache[$key];

            if (! $stats->hasData) {
                $summary['skipped']++;

                continue;
            }

            $summary['evaluated']++;
            $value = self::valueOf($metric, $stats);
            $breached = self::compare($value, (string) $rule->operator, (float) $rule->threshold);
            $this->apply($rule, $metric, $value, $breached, $now, $summary);
        }

        return $summary;
    }

    public static function valueOf(AlertMetric $metric, WindowStats $stats): float
    {
        return match ($metric) {
            AlertMetric::HttpP95Ms => $stats->p95Ms ?? 0.0,
            AlertMetric::HttpP99Ms => $stats->p99Ms ?? 0.0,
            AlertMetric::HttpErrorRate => $stats->errorRatePercent(),
            AlertMetric::QueueDepth => (float) $stats->queueDepth,
            AlertMetric::QueueFailureRate => $stats->queueFailureRatePercent(),
            AlertMetric::WorkersActive => (float) $stats->workersActive,
            AlertMetric::DbSlowQueries => (float) $stats->slowQueries,
            AlertMetric::DbConnectionSaturation => $stats->dbSaturationPercent ?? 0.0,
            AlertMetric::ConnectorsDown => (float) $stats->connectorsDown(),
            AlertMetric::HealthCheckFailures => (float) $stats->healthFailures,
        };
    }

    public static function compare(float $value, string $operator, float $threshold): bool
    {
        return match ($operator) {
            '>' => $value > $threshold,
            '>=' => $value >= $threshold,
            '<' => $value < $threshold,
            '<=' => $value <= $threshold,
            '=' => abs($value - $threshold) < 0.0001,
            default => false,
        };
    }

    /**
     * @param  array{evaluated: int, opened: int, resolved: int, reminders: int, skipped: int}  $summary
     */
    private function apply(object $rule, AlertMetric $metric, float $value, bool $breached, Carbon $now, array &$summary): void
    {
        $fingerprint = hash('sha256', 'rule:'.$rule->id);
        $open = DB::table('observability_alert_incidents')
            ->where('fingerprint', $fingerprint)
            ->whereIn('status', IncidentStatus::active())
            ->orderByDesc('opened_at')
            ->first();

        if (! $breached) {
            DB::table('observability_alert_rules')->where('id', $rule->id)->update(['breach_count' => 0]);

            if ($open !== null) {
                DB::table('observability_alert_incidents')->where('id', $open->id)->update([
                    'status' => IncidentStatus::Resolved->value,
                    'resolved_at' => $now,
                    'observed_value' => $value,
                    'updated_at' => $now,
                ]);
                $summary['resolved']++;
                $this->notify($rule, (string) $open->id, 'resolved', $value, $now, $open);
            }

            return;
        }

        $breaches = (int) $rule->breach_count + 1;
        DB::table('observability_alert_rules')->where('id', $rule->id)->update(['breach_count' => $breaches]);

        if ($breaches < (int) $rule->consecutive_breaches) {
            return;
        }

        if ($open !== null) {
            DB::table('observability_alert_incidents')->where('id', $open->id)->update([
                'observed_value' => $value,
                'occurrences' => (int) $open->occurrences + 1,
                'updated_at' => $now,
            ]);

            if ($open->status === IncidentStatus::Open->value && $this->cooledDown($open->last_notified_at, (int) $rule->cooldown_minutes, $now)) {
                $summary['reminders']++;
                $this->notify($rule, (string) $open->id, 'reminder', $value, $now, $open);
            }

            return;
        }

        $id = (string) Str::uuid7();
        DB::table('observability_alert_incidents')->insert([
            'id' => $id,
            'tenant_id' => $rule->tenant_id,
            'rule_id' => $rule->id,
            'runbook_id' => $rule->runbook_id,
            'fingerprint' => $fingerprint,
            'title' => $rule->name,
            'metric' => $metric->value,
            'severity' => $rule->severity,
            'status' => IncidentStatus::Open->value,
            'component' => $rule->component ?: $metric->defaultComponent()->value,
            'observed_value' => $value,
            'threshold' => $rule->threshold,
            'is_public' => false,
            'occurrences' => 1,
            'opened_at' => $now,
            'created_at' => $now,
            'updated_at' => $now,
        ]);
        $summary['opened']++;

        // A rule that re-opens inside its cooldown (flapping) still records the incident but stays quiet.
        if ($this->cooledDown($rule->last_triggered_at, (int) $rule->cooldown_minutes, $now)) {
            $this->notify($rule, $id, 'opened', $value, $now, DB::table('observability_alert_incidents')->where('id', $id)->first());
        }

        DB::table('observability_alert_rules')->where('id', $rule->id)->update(['last_triggered_at' => $now]);
    }

    private function cooledDown(mixed $since, int $cooldownMinutes, Carbon $now): bool
    {
        return $since === null || Carbon::parse($since)->addMinutes($cooldownMinutes)->lte($now);
    }

    private function notify(object $rule, string $incidentId, string $event, float $value, Carbon $now, ?object $incident): void
    {
        $channels = is_string($rule->channels) ? json_decode($rule->channels, true) : null;

        if (is_array($channels) && $channels !== []) {
            /** @var list<array{type: string, target: string}> $channels */
            $this->notifier->notify($channels, [
                'event' => $event,
                'title' => (string) $rule->name,
                'severity' => (string) $rule->severity,
                'metric' => (string) $rule->metric,
                'observed_value' => $value,
                'threshold' => (float) $rule->threshold,
                'component' => $incident->component ?? null,
                'incident_id' => $incidentId,
                'runbook_id' => $rule->runbook_id,
                'opened_at' => Carbon::parse($incident->opened_at ?? $now)->toIso8601String(),
                'resolved_at' => $event === 'resolved' ? $now->toIso8601String() : null,
            ]);
        }

        DB::table('observability_alert_incidents')->where('id', $incidentId)->update(['last_notified_at' => $now]);
    }
}
