<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Queries\GetAttendanceStatusQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\AttendanceSettingService;
use Modules\AttendanceTracking\Application\Services\AttendanceSummaryService;
use Modules\AttendanceTracking\Application\Services\TimeBankService;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\ItalianLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\SwissLaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Services\WorkdayCalculator;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

/**
 * The clock widget: where the employee stands in the shift right now and what they may do next.
 */
final class GetAttendanceStatusHandler
{
    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly RecordAttendanceClockInOutHandler $recorder,
        private readonly WorkdayCalculator $calculator,
        private readonly TimeBankService $bank,
        private readonly AttendanceSummaryService $summary,
        private readonly AttendanceSettingService $settings,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetAttendanceStatusQuery $query): array
    {
        $employee = $this->directory->employee($query->employeeId);
        $profile = $this->directory->profile($query->employeeId);
        $jurisdiction = $profile->jurisdiction;
        $now = CarbonImmutable::now();
        $local = $now->setTimezone($jurisdiction->timezone());

        $shift = $this->recorder->shiftState($query->employeeId, $now);
        $day = $shift['workDate'] ?? $local->format('Y-m-d');
        $events = AttendanceClockEvent::query()->where('employee_id', $query->employeeId)->where('work_date', $day)->orderBy('occurred_at')->orderBy('id')->get();
        $facts = $this->calculator->calculate($events->map(static fn (AttendanceClockEvent $event) => $event->toPunch())->all(), $jurisdiction);

        $last = $events->last();
        $intervalStart = $shift['state'] !== 'out' ? $last?->occurred_at->toIso8601String() : null;
        $liveWorked = $facts->workedMinutes + ($shift['state'] === 'working' && $last !== null ? max(0, intdiv($now->getTimestamp() - $last->occurred_at->getTimestamp(), 60)) : 0);
        $required = $this->requiredBreak($jurisdiction, $liveWorked);

        $ledger = $this->bank->ledger($query->employeeId);
        $sheet = DailyAttendanceTimesheet::query()->where('employee_id', $query->employeeId)->where('work_date', $day)->first();
        $regime = $profile->effectiveRegime();

        return [
            'employee' => $employee,
            'profile' => $profile,
            'settings' => $this->settings->get(),
            'state' => match ($shift['state']) {
                'working' => 'working',
                'break' => 'on_break',
                default => 'clocked_out',
            },
            'work_mode' => $shift['state'] === 'out' ? null : $events->first()?->work_mode,
            'work_date' => $day,
            'shift_started_at' => $shift['state'] === 'out' ? null : $facts->firstInAt?->toIso8601String(),
            'current_interval_started_at' => $intervalStart,
            'closed_worked_minutes' => $facts->workedMinutes,
            'live_worked_minutes' => $liveWorked,
            'break_minutes' => $facts->breakMinutes,
            'required_break_minutes' => $required,
            'remaining_break_minutes' => max(0, $required - $facts->breakMinutes),
            'allowed_actions' => $this->allowedActions($shift['state'], $regime?->recordsPunches() ?? true),
            'seco_regime' => $regime?->value,
            'simplified_entry' => $regime !== null && ! $regime->recordsPunches(),
            'events' => $events,
            'timesheet' => $sheet,
            'time_bank' => $ledger,
            'meal_vouchers_month' => $this->summary->mealVouchersInMonth($query->employeeId, (int) $local->year, (int) $local->month),
            'telework' => $this->summary->telework($profile, $ledger),
            'geofencing_required_onsite' => $profile->geofencing_required_onsite,
            'sites' => VirtualGeofenceSite::query()->where('is_active', true)->orderBy('name')->get(),
            'server_time' => $now->toIso8601String(),
            'timezone' => $jurisdiction->timezone(),
        ];
    }

    private function requiredBreak(Jurisdiction $jurisdiction, int $workedMinutes): int
    {
        return $jurisdiction === Jurisdiction::Switzerland
            ? SwissLaborComplianceEvaluator::requiredBreakMinutes($workedMinutes)
            : ($workedMinutes > ItalianLaborComplianceEvaluator::BREAK_THRESHOLD_MINUTES ? ItalianLaborComplianceEvaluator::MINIMUM_BREAK_MINUTES : 0);
    }

    /**
     * @return list<string>
     */
    private function allowedActions(string $state, bool $punches): array
    {
        if (! $punches) {
            return ['simplified_daily_entry'];
        }

        return match ($state) {
            'working' => ['break_start', 'clock_out'],
            'break' => ['break_end', 'clock_out'],
            default => ['clock_in'],
        };
    }
}
