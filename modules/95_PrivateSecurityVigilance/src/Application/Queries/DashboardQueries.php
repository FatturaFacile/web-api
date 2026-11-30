<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Queries;

use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Modules\PrivateSecurityVigilance\Application\Services\PatrolService;
use Modules\PrivateSecurityVigilance\Domain\Enums\ComplianceLevel;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

/**
 * KPIs and live lists of the central operations room console.
 */
final class DashboardQueries
{
    public function __construct(private readonly ComplianceService $compliance, private readonly PatrolService $patrols) {}

    /**
     * @return array<string, mixed>
     */
    public function dashboard(): array
    {
        $now = now();
        $active = GuardShiftSchedule::query()->with(['securityGuard', 'site', 'tour'])->where('shift_status', ShiftStatus::IN_PROGRESS->value)->orderBy('scheduled_start_at')->get();
        $recent = AlarmIntervention::query()->whereNotNull('sla_met')->where('alarm_received_at', '>=', $now->copy()->subDays(30));
        $measured = (clone $recent)->count();
        $met = (clone $recent)->where('sla_met', true)->count();
        $levels = SecurityGuard::query()->with('licenses')->where('is_active', true)->get()->map(fn (SecurityGuard $guard): string => $this->compliance->level($guard)->value)->countBy();
        $licenses = FirearmLicense::query()->whereNotIn('verification_status', [VerificationStatus::SUSPENDED->value, VerificationStatus::REVOKED->value]);

        return [
            'kpis' => [
                'active_shifts' => $active->count(),
                'active_patrols' => $active->whereNotNull('patrol_tour_id')->count(),
                'open_alarms' => AlarmIntervention::query()->whereNull('intervention_closed_at')->count(),
                'sla_measured' => $measured,
                'sla_compliance_percent' => $measured === 0 ? null : round($met / $measured * 100, 1),
                'expiring_credentials' => (clone $licenses)->where('verification_status', VerificationStatus::EXPIRING_SOON->value)->count(),
                'expired_credentials' => (clone $licenses)->where('verification_status', VerificationStatus::EXPIRED->value)->count(),
                'blocked_guards' => (int) $levels->get(ComplianceLevel::BLOCKED->value, 0),
                'guards_expiring_soon' => (int) $levels->get(ComplianceLevel::EXPIRING_SOON->value, 0),
                'unacknowledged_alerts' => OperationalAlert::query()->whereNull('acknowledged_at')->count(),
                'man_down_active' => GuardShiftSchedule::query()->where('man_down_alert_active', true)->count(),
            ],
            'active_shifts' => $active->map(fn (GuardShiftSchedule $shift): array => [
                'id' => (string) $shift->id,
                'guard_name' => $shift->securityGuard->full_name,
                'badge_number' => $shift->securityGuard->badge_number,
                'site_name' => $shift->site?->name,
                'service_type' => $shift->service_type->value,
                'scheduled_start_at' => $shift->scheduled_start_at->toIso8601String(),
                'scheduled_end_at' => $shift->scheduled_end_at->toIso8601String(),
                'man_down_alert_active' => $shift->man_down_alert_active,
                'patrol' => $shift->patrol_tour_id === null ? null : $this->patrolSummary($shift),
            ])->values()->all(),
            'open_alerts' => OperationalAlert::query()->whereNull('acknowledged_at')
                ->orderByRaw("CASE severity WHEN 'critical' THEN 0 WHEN 'high' THEN 1 ELSE 2 END")->orderByDesc('created_at')->limit(20)->get()
                ->map(static fn (OperationalAlert $alert): array => [
                    'id' => (string) $alert->id, 'alert_type' => $alert->alert_type->value, 'severity' => $alert->severity->value, 'title_key' => $alert->title_key,
                    'message' => $alert->message, 'context' => $alert->context, 'created_at' => $alert->created_at?->toIso8601String(),
                ])->all(),
        ];
    }

    /**
     * @return array{tour_code: string|null, checkpoints: int, scanned: int, missed: int}
     */
    private function patrolSummary(GuardShiftSchedule $shift): array
    {
        $rows = $this->patrols->progress($shift);

        return [
            'tour_code' => $shift->tour?->tour_code,
            'checkpoints' => count($rows),
            'scanned' => count(array_filter($rows, static fn (array $row): bool => $row['scan_status'] !== null && $row['scan_status'] !== 'missed')),
            'missed' => count(array_filter($rows, static fn (array $row): bool => $row['scan_status'] === 'missed')),
        ];
    }
}
