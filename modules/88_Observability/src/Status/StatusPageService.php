<?php

declare(strict_types=1);

namespace Modules\Observability\Status;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Domain\Enums\IncidentStatus;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Slo\SloCalculator;

/**
 * The public face of the platform health: the status of every core component, its daily uptime for the last 90 days, the SLO standing, the incidents
 * an administrator published and the scheduled maintenance. Nothing tenant-specific or internal (metric names, thresholds, tenant ids) leaves this
 * class; the result is cached for a minute and dropped when an incident or a maintenance window changes.
 */
final class StatusPageService
{
    public const string CACHE_KEY = 'obs:status-page:v1';

    public const int HISTORY_DAYS = 90;

    public function __construct(private readonly SloCalculator $slo) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(): array
    {
        $ttl = (int) config('observability.status_page.cache_seconds', 60);

        if ($ttl <= 0) {
            return $this->build(now());
        }

        /** @var array<string, mixed> $summary */
        $summary = Cache::remember(self::CACHE_KEY, $ttl, fn (): array => $this->build(now()));

        return $summary;
    }

    public static function forget(): void
    {
        Cache::forget(self::CACHE_KEY);
    }

    /**
     * @return array<string, mixed>
     */
    public function build(Carbon $now): array
    {
        $maintenance = $this->maintenance($now);
        $incidents = $this->incidents($now);
        $components = [];

        foreach (StatusComponent::cases() as $component) {
            $status = $this->componentStatus($component, $maintenance['active'], $now);
            $slo = $this->slo->forComponent($component, $now);
            $components[] = [
                'key' => $component->value,
                'status' => $status,
                'uptime_percent' => $slo['availability_percent'],
                'slo_target_percent' => $slo['objective']['availability_target'],
                'slo_status' => $slo['status'],
                'error_budget_remaining_percent' => $slo['error_budget']['remaining_percent'],
                'history' => $this->history($component, $now),
            ];
        }

        return [
            'overall_status' => $this->overall(array_column($components, 'status')),
            'components' => $components,
            'incidents' => $incidents,
            'maintenance' => $maintenance,
            'generated_at' => $now->toIso8601String(),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $activeMaintenance
     */
    public function componentStatus(StatusComponent $component, array $activeMaintenance, Carbon $now): string
    {
        foreach ($activeMaintenance as $window) {
            if ($window['components'] === [] || in_array($component->value, $window['components'], true)) {
                return 'maintenance';
            }
        }

        $severities = DB::table('observability_alert_incidents')
            ->whereNull('tenant_id')
            ->where('component', $component->value)
            ->whereIn('status', IncidentStatus::active())
            ->pluck('severity')
            ->all();

        $status = match (true) {
            in_array('critical', $severities, true) => 'outage',
            in_array('warning', $severities, true) => 'degraded',
            default => 'operational',
        };

        if ($component === StatusComponent::ElectronicInvoicing) {
            $connector = DB::table('observability_connector_statuses')->where('connector_key', 'sdi')->value('status');
            $status = match ($connector) {
                'outage' => 'outage',
                'degraded' => $status === 'outage' ? 'outage' : 'degraded',
                default => $status,
            };
        }

        return $status;
    }

    /**
     * @param  list<string>  $statuses
     */
    private function overall(array $statuses): string
    {
        return match (true) {
            in_array('outage', $statuses, true) => 'outage',
            in_array('degraded', $statuses, true) => 'degraded',
            in_array('maintenance', $statuses, true) => 'maintenance',
            default => 'operational',
        };
    }

    /**
     * Daily availability, oldest first; days without data are null (grey bar).
     *
     * @return list<array{day: string, availability_percent: float|null}>
     */
    private function history(StatusComponent $component, Carbon $now): array
    {
        $from = $now->copy()->subDays(self::HISTORY_DAYS - 1)->startOfDay();
        $stored = DB::table('observability_status_daily')
            ->where('component', $component->value)
            ->where('day', '>=', $from->toDateString())
            ->pluck('availability', 'day')
            ->mapWithKeys(static fn ($value, $day): array => [Str::substr((string) $day, 0, 10) => (float) $value])
            ->all();

        $days = [];

        for ($offset = 0; $offset < self::HISTORY_DAYS; $offset++) {
            $day = $from->copy()->addDays($offset)->toDateString();
            $days[] = ['day' => $day, 'availability_percent' => $stored[$day] ?? null];
        }

        return $days;
    }

    /**
     * Incidents an administrator published: the ones still running and the resolved ones of the last 90 days.
     *
     * @return array{active: list<array<string, mixed>>, recent: list<array<string, mixed>>}
     */
    private function incidents(Carbon $now): array
    {
        $rows = DB::table('observability_alert_incidents')
            ->where('is_public', true)
            ->whereNull('tenant_id')
            ->where(function ($query) use ($now): void {
                $query->whereIn('status', IncidentStatus::active())
                    ->orWhere('resolved_at', '>=', $now->copy()->subDays(self::HISTORY_DAYS)->format('Y-m-d H:i:s'));
            })
            ->orderByDesc('opened_at')
            ->limit(50)
            ->get();

        $active = [];
        $recent = [];

        foreach ($rows as $row) {
            $item = [
                'id' => (string) $row->id,
                'title' => (string) ($row->public_title ?: $row->title),
                'message' => $row->public_message,
                'severity' => (string) $row->severity,
                'status' => (string) $row->status,
                'component' => $row->component,
                'opened_at' => Carbon::parse($row->opened_at)->toIso8601String(),
                'resolved_at' => $row->resolved_at === null ? null : Carbon::parse($row->resolved_at)->toIso8601String(),
            ];

            if ($row->status === IncidentStatus::Resolved->value) {
                $recent[] = $item;
            } else {
                $active[] = $item;
            }
        }

        return ['active' => $active, 'recent' => $recent];
    }

    /**
     * @return array{active: list<array<string, mixed>>, upcoming: list<array<string, mixed>>}
     */
    private function maintenance(Carbon $now): array
    {
        $rows = DB::table('observability_maintenance_windows')
            ->whereNull('tenant_id')
            ->where('ends_at', '>=', $now->format('Y-m-d H:i:s'))
            ->where('starts_at', '<=', $now->copy()->addDays(30)->format('Y-m-d H:i:s'))
            ->orderBy('starts_at')
            ->get();

        $active = [];
        $upcoming = [];

        foreach ($rows as $row) {
            $components = is_string($row->components) ? json_decode($row->components, true) : [];
            $item = [
                'id' => (string) $row->id,
                'title' => (string) $row->title,
                'message' => $row->message,
                'components' => is_array($components) ? array_values($components) : [],
                'starts_at' => Carbon::parse($row->starts_at)->toIso8601String(),
                'ends_at' => Carbon::parse($row->ends_at)->toIso8601String(),
            ];

            if (Carbon::parse($row->starts_at)->lte($now)) {
                $active[] = $item;
            } else {
                $upcoming[] = $item;
            }
        }

        return ['active' => $active, 'upcoming' => $upcoming];
    }
}
