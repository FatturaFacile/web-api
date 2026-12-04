<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Queries;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Domain\Enums\IncidentStatus;

/**
 * Read side of the alerting: rules, incidents and runbooks as plain arrays (the resources shape them for the API).
 */
final class AlertingQueries
{
    /**
     * @return list<array<string, mixed>>
     */
    public function rules(?string $tenantId = null): array
    {
        return DB::table('observability_alert_rules as r')
            ->leftJoin('observability_alert_incidents as i', function ($join): void {
                $join->on('i.rule_id', '=', 'r.id')->whereIn('i.status', IncidentStatus::active());
            })
            ->whereNull('r.deleted_at')
            ->when($tenantId, fn ($query, string $id) => $query->where('r.tenant_id', $id))
            ->groupBy('r.id')
            ->orderBy('r.created_at')
            ->selectRaw('r.*, COUNT(i.id) AS open_incidents')
            ->get()
            ->map(fn (object $row): array => $this->rule($row))
            ->all();
    }

    /**
     * @return array<string, mixed>|null
     */
    public function rule(object|string $row): ?array
    {
        if (is_string($row)) {
            $found = DB::table('observability_alert_rules')->where('id', $row)->whereNull('deleted_at')->first();

            if ($found === null) {
                return null;
            }

            $row = $found;
            $row->open_incidents = DB::table('observability_alert_incidents')->where('rule_id', $row->id)->whereIn('status', IncidentStatus::active())->count();
        }

        $channels = is_string($row->channels) ? json_decode($row->channels, true) : [];

        return [
            'id' => (string) $row->id,
            'tenant_id' => $row->tenant_id,
            'runbook_id' => $row->runbook_id,
            'name' => (string) $row->name,
            'metric' => (string) $row->metric,
            'component' => $row->component,
            'operator' => (string) $row->operator,
            'threshold' => (float) $row->threshold,
            'window_minutes' => (int) $row->window_minutes,
            'severity' => (string) $row->severity,
            'cooldown_minutes' => (int) $row->cooldown_minutes,
            'consecutive_breaches' => (int) $row->consecutive_breaches,
            'channels' => is_array($channels) ? $channels : [],
            'enabled' => (bool) $row->enabled,
            'open_incidents' => (int) ($row->open_incidents ?? 0),
            'last_evaluated_at' => $row->last_evaluated_at,
            'last_triggered_at' => $row->last_triggered_at,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function incidents(?string $status = null, ?string $severity = null, ?string $tenantId = null, int $limit = 50): array
    {
        return DB::table('observability_alert_incidents')
            ->when($status === 'active', fn ($query) => $query->whereIn('status', IncidentStatus::active()))
            ->when($status !== null && $status !== 'active', fn ($query) => $query->where('status', $status))
            ->when($severity, fn ($query, string $value) => $query->where('severity', $value))
            ->when($tenantId, fn ($query, string $id) => $query->where('tenant_id', $id))
            ->orderByDesc('opened_at')
            ->limit($limit)
            ->get()
            ->map(static fn (object $row): array => [
                'id' => (string) $row->id,
                'tenant_id' => $row->tenant_id,
                'rule_id' => $row->rule_id,
                'runbook_id' => $row->runbook_id,
                'title' => (string) $row->title,
                'metric' => $row->metric,
                'severity' => (string) $row->severity,
                'status' => (string) $row->status,
                'component' => $row->component,
                'observed_value' => $row->observed_value === null ? null : (float) $row->observed_value,
                'threshold' => $row->threshold === null ? null : (float) $row->threshold,
                'occurrences' => (int) $row->occurrences,
                'is_public' => (bool) $row->is_public,
                'public_title' => $row->public_title,
                'public_message' => $row->public_message,
                'acknowledged_by' => $row->acknowledged_by,
                'opened_at' => (string) $row->opened_at,
                'acknowledged_at' => $row->acknowledged_at,
                'resolved_at' => $row->resolved_at,
            ])
            ->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function runbooks(): array
    {
        return DB::table('observability_runbooks')->whereNull('deleted_at')->orderBy('title')->get()->map(fn (object $row): array => $this->runbook($row))->all();
    }

    /**
     * @return array<string, mixed>|null
     */
    public function runbookById(string $id): ?array
    {
        $row = DB::table('observability_runbooks')->where('id', $id)->whereNull('deleted_at')->first();

        return $row === null ? null : $this->runbook($row);
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function maintenanceWindows(): array
    {
        return DB::table('observability_maintenance_windows')->orderByDesc('starts_at')->limit(100)->get()->map(static function (object $row): array {
            $components = is_string($row->components) ? json_decode($row->components, true) : [];

            return [
                'id' => (string) $row->id,
                'title' => (string) $row->title,
                'message' => $row->message,
                'components' => is_array($components) ? $components : [],
                'starts_at' => (string) $row->starts_at,
                'ends_at' => (string) $row->ends_at,
            ];
        })->all();
    }

    /**
     * @return array<string, mixed>
     */
    private function runbook(object $row): array
    {
        $decode = static fn (mixed $value): mixed => is_string($value) ? json_decode($value, true) : null;

        return [
            'id' => (string) $row->id,
            'tenant_id' => $row->tenant_id,
            'title' => (string) $row->title,
            'summary' => $row->summary,
            'steps' => $decode($row->steps) ?? [],
            'diagnostics' => $decode($row->diagnostics) ?? [],
            'escalation' => $decode($row->escalation) ?? [],
            'oncall' => $decode($row->oncall) ?? [],
            'rule_count' => DB::table('observability_alert_rules')->where('runbook_id', $row->id)->whereNull('deleted_at')->count(),
        ];
    }
}
