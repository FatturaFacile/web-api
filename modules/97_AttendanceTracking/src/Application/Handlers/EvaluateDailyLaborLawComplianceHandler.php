<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Application\Commands\EvaluateDailyLaborLawComplianceCommand;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\AttendanceSettingService;
use Modules\AttendanceTracking\Application\Services\TimeBankService;
use Modules\AttendanceTracking\Domain\Contracts\ApprovedAbsencePort;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\GeofenceEnforcementMode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Services\HolidayCalendar;
use Modules\AttendanceTracking\Domain\Services\LaborComplianceResolver;
use Modules\AttendanceTracking\Domain\Services\WeeklyRestCalculator;
use Modules\AttendanceTracking\Domain\Services\WorkdayCalculator;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborAnomaly;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;

/**
 * Rebuilds the daily timesheet of an employee from the punches and judges it against the labour law of the employee: the minutes worked, the
 * breaks, the overtime of the week, the night and holiday work, the meal voucher and the anomalies; then posts the day to the time bank. A closed
 * day is never touched. The days that follow in the same week are rebuilt too, because their overtime depends on the total of the week.
 */
final class EvaluateDailyLaborLawComplianceHandler
{
    /** A shift that lasts longer than this without a clock out is a forgotten clock out. */
    public const int MAXIMUM_SHIFT_MINUTES = 960;

    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly WorkdayCalculator $calculator,
        private readonly LaborComplianceResolver $evaluators,
        private readonly HolidayCalendar $holidays,
        private readonly ApprovedAbsencePort $absences,
        private readonly TimeBankService $bank,
        private readonly AttendanceSettingService $settings,
        private readonly WeeklyRestCalculator $weeklyRest,
    ) {}

    /**
     * @return list<DailyAttendanceTimesheet> the timesheets that were rebuilt or kept, in date order
     */
    public function handle(EvaluateDailyLaborLawComplianceCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $profile = $this->directory->profile($command->employeeId);
            $first = CarbonImmutable::parse($command->workDate->format('Y-m-d'), 'UTC')->startOfDay();
            $dates = $this->datesToEvaluate($command->employeeId, $first, $command->cascade);
            $absent = $this->absences->absentDates($command->employeeId, $dates[0], $dates[count($dates) - 1]);

            $sheets = [];

            foreach ($dates as $date) {
                $sheet = $this->evaluateDay($command->employeeId, $profile, $date, $absent);

                if ($sheet instanceof DailyAttendanceTimesheet) {
                    $sheets[] = $sheet;
                }
            }

            $this->bank->refreshTeleworkCounters($command->employeeId, (int) CarbonImmutable::now()->year);

            return $sheets;
        });
    }

    /**
     * @return non-empty-list<CarbonImmutable>
     */
    private function datesToEvaluate(string $employeeId, CarbonImmutable $first, bool $cascade): array
    {
        $dates = [$first->format('Y-m-d') => $first];

        if ($cascade) {
            // The day before is rebuilt too when it exists: a shift that was left open yesterday is a forgotten clock out from today on.
            $previous = $first->subDay();

            if (DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', $previous->format('Y-m-d'))->exists()) {
                $dates[$previous->format('Y-m-d')] = $previous;
            }

            $last = $first->endOfWeek()->startOfDay()->max($first->addDay());
            $known = DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', '>', $first->format('Y-m-d'))->where('work_date', '<=', $last->format('Y-m-d'))->pluck('work_date')
                ->merge(AttendanceClockEvent::query()->where('employee_id', $employeeId)->where('work_date', '>', $first->format('Y-m-d'))->where('work_date', '<=', $last->format('Y-m-d'))->distinct()->pluck('work_date'));

            foreach ($known as $date) {
                $day = CarbonImmutable::parse(substr((string) $date, 0, 10), 'UTC')->startOfDay();
                $dates[$day->format('Y-m-d')] = $day;
            }
        }

        ksort($dates);

        return array_values($dates);
    }

    /**
     * @param  array<string, true>  $absent
     */
    private function evaluateDay(string $employeeId, EmployeeAttendanceProfile $profile, CarbonImmutable $date, array $absent): ?DailyAttendanceTimesheet
    {
        $day = $date->format('Y-m-d');
        $existing = DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', $day)->first();

        if ($existing instanceof DailyAttendanceTimesheet && $existing->isClosed()) {
            return $existing;
        }

        $jurisdiction = $profile->jurisdiction;
        $regime = $profile->effectiveRegime();
        /** @var Collection<int, AttendanceClockEvent> $events */
        $events = AttendanceClockEvent::query()->where('employee_id', $employeeId)->where('work_date', $day)->orderBy('occurred_at')->orderBy('id')->get();
        $workingDay = $date->dayOfWeekIso <= 5 && ! $this->holidays->isHoliday($jurisdiction, $date) && ! isset($absent[$day]);
        $scheduled = $workingDay && $regime !== SecoRegime::WaiverArt73a ? $profile->dailyContractualMinutes() : 0;

        if ($events->isEmpty() && ! $existing instanceof DailyAttendanceTimesheet && $scheduled === 0) {
            return null;
        }

        $setting = $this->settings->get();
        $facts = $this->calculator->calculate($events->map(static fn (AttendanceClockEvent $event) => $event->toPunch())->all(), $jurisdiction);
        $now = CarbonImmutable::now();
        $today = $now->setTimezone($jurisdiction->timezone())->format('Y-m-d');
        $missingClockOut = $facts->open && ($day < $today || ($facts->firstInAt !== null && $now->getTimestamp() - $facts->firstInAt->getTimestamp() > self::MAXIMUM_SHIFT_MINUTES * 60));
        $mode = $this->workMode($events) ?? $existing->work_mode ?? WorkMode::OnSiteOffice;

        [$teleworkDays, $workingDays] = $this->yearCounters($employeeId, $date, $mode === WorkMode::RemoteSmartWorking, $facts->workedMinutes > 0);
        $outsideGeofence = $setting->geofence_enforcement_mode !== GeofenceEnforcementMode::Disabled
            && $profile->geofencing_required_onsite
            && $mode === WorkMode::OnSiteOffice
            && $this->hasUnverifiedPunch($events);

        $ytdOvertimeBefore = $jurisdiction === Jurisdiction::Italy
            ? $this->sumYtdItalianOvertime($employeeId, $date)
            : 0;
        $maxWeeklyRest = $jurisdiction === Jurisdiction::Italy && $facts->firstInAt !== null && $facts->lastOutAt !== null
            ? $this->maxConsecutiveRestLast7Days($employeeId, $date, $facts->firstInAt, $facts->lastOutAt)
            : null;

        $input = new LaborInput(
            $jurisdiction,
            $regime,
            $date,
            $mode,
            $facts->workedMinutes,
            $facts->breakMinutes,
            $facts->firstInAt,
            $facts->lastOutAt,
            $this->previousShiftEnd($employeeId, $day),
            $missingClockOut,
            $this->sumWorked($employeeId, $date->startOfWeek()->format('Y-m-d'), $day),
            $this->sumWorked($employeeId, $date->subDays(119)->format('Y-m-d'), $day),
            $profile->weekly_contractual_minutes,
            $profile->swiss_max_weekly_legal_minutes,
            $profile->auto_deduct_mandatory_break,
            $profile->meal_voucher_eligible,
            $profile->meal_voucher_min_worked_minutes,
            $profile->is_cross_border_commuter,
            (float) $profile->telework_max_percentage,
            $teleworkDays,
            $workingDays,
            $outsideGeofence,
            $ytdOvertimeBefore,
            $setting->annual_overtime_cap_minutes,
            $maxWeeklyRest,
        );

        $verdict = $this->evaluators->for($jurisdiction)->evaluate($input);
        $waiver = $regime === SecoRegime::WaiverArt73a;
        // A waiver (art. 73a) keeps no hours judgement: the day is recorded for the telework counters, the Sunday and night work only.
        $actual = $waiver ? $facts->workedMinutes : $verdict->netWorkedMinutes;
        $codes = array_map(static fn (LaborAnomaly $anomaly): string => $anomaly->code->value, $verdict->anomalies);
        $anomalies = array_map(static fn (LaborAnomaly $anomaly): array => $anomaly->toArray(), $verdict->anomalies);
        $needsReview = array_filter($verdict->anomalies, static fn (LaborAnomaly $anomaly): bool => $anomaly->code->needsReview() || $anomaly->severity->value === 'violation') !== [];

        $keepValidated = $existing instanceof DailyAttendanceTimesheet && $existing->status === TimesheetStatus::Validated
            && $this->sameCodes($existing->anomalyCodes(), $codes) && $existing->actual_worked_minutes === $actual;
        $status = $keepValidated ? TimesheetStatus::Validated : ($needsReview ? TimesheetStatus::AnomalyPending : TimesheetStatus::Open);

        /** @var DailyAttendanceTimesheet $sheet */
        $sheet = DailyAttendanceTimesheet::query()->updateOrCreate(
            ['employee_id' => $employeeId, 'work_date' => $day],
            [
                'jurisdiction' => $jurisdiction,
                'seco_regime' => $regime,
                'work_mode' => $events->isEmpty() ? null : $mode,
                'first_clock_in_at' => $facts->firstInAt,
                'last_clock_out_at' => $facts->lastOutAt,
                'scheduled_minutes' => $scheduled,
                'actual_worked_minutes' => $actual,
                'break_minutes' => $facts->breakMinutes,
                'mandatory_unpaid_break_deducted_minutes' => $verdict->deductedBreakMinutes,
                'delta_flextime_minutes' => $waiver ? 0 : $actual - $scheduled,
                'swiss_ueberstunden_minutes' => $verdict->ueberstundenMinutes,
                'swiss_ueberzeit_minutes' => $verdict->ueberzeitMinutes,
                'italian_overtime_minutes' => $verdict->italianOvertimeMinutes,
                'night_shift_minutes' => $facts->nightMinutes,
                'sunday_holiday_minutes' => $facts->sundayHolidayMinutes,
                'meal_voucher_eligible' => $verdict->mealVoucherEligible,
                'compliance_status' => $verdict->status(),
                'compliance_anomalies' => $anomalies,
                'status' => $status,
                'validated_at' => $keepValidated ? $existing->validated_at : null,
                'validated_by_user_id' => $keepValidated ? $existing->validated_by_user_id : null,
                'validation_note' => $keepValidated ? $existing->validation_note : null,
            ],
        );

        $this->bank->syncTimesheet($sheet);

        return $sheet;
    }

    /**
     * @param  Collection<int, AttendanceClockEvent>  $events
     */
    private function workMode(Collection $events): ?WorkMode
    {
        $opening = $events->first(static fn (AttendanceClockEvent $event): bool => in_array($event->event_type, [ClockEventType::ClockIn, ClockEventType::SimplifiedDailyEntry], true));

        return ($opening ?? $events->first())?->work_mode;
    }

    /**
     * @param  Collection<int, AttendanceClockEvent>  $events
     */
    private function hasUnverifiedPunch(Collection $events): bool
    {
        return $events->contains(static fn (AttendanceClockEvent $event): bool => ! $event->is_manual_correction
            && in_array($event->event_type, [ClockEventType::ClockIn, ClockEventType::ClockOut], true)
            && in_array($event->channel, [ClockChannel::Web, ClockChannel::MobileApp], true)
            && $event->is_within_geofence !== true
            && ! $event->wifi_ssid_matched);
    }

    private function sumWorked(string $employeeId, string $from, string $before): int
    {
        return (int) DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', '>=', $from)->where('work_date', '<', $before)->sum('actual_worked_minutes');
    }

    private function sumYtdItalianOvertime(string $employeeId, CarbonImmutable $date): int
    {
        return (int) DailyAttendanceTimesheet::query()
            ->where('employee_id', $employeeId)
            ->where('work_date', '>=', $date->format('Y').'-01-01')
            ->where('work_date', '<', $date->format('Y-m-d'))
            ->sum('italian_overtime_minutes');
    }

    private function maxConsecutiveRestLast7Days(string $employeeId, CarbonImmutable $date, CarbonImmutable $todayStart, CarbonImmutable $todayEnd): ?int
    {
        /** @var Collection<int, DailyAttendanceTimesheet> $prior */
        $prior = DailyAttendanceTimesheet::query()
            ->where('employee_id', $employeeId)
            ->where('work_date', '>=', $date->subDays(7)->format('Y-m-d'))
            ->where('work_date', '<', $date->format('Y-m-d'))
            ->whereNotNull('first_clock_in_at')
            ->whereNotNull('last_clock_out_at')
            ->orderBy('work_date')
            ->get(['first_clock_in_at', 'last_clock_out_at']);

        $shifts = [];

        foreach ($prior as $sheet) {
            if ($sheet->first_clock_in_at !== null && $sheet->last_clock_out_at !== null) {
                $shifts[] = [
                    'start' => $sheet->first_clock_in_at->toImmutable()->utc(),
                    'end' => $sheet->last_clock_out_at->toImmutable()->utc(),
                ];
            }
        }

        $shifts[] = ['start' => $todayStart->utc(), 'end' => $todayEnd->utc()];

        return $this->weeklyRest->maxConsecutiveRestMinutes($shifts, $todayEnd->utc());
    }

    private function previousShiftEnd(string $employeeId, string $day): ?CarbonImmutable
    {
        $previous = DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', '<', $day)->whereNotNull('last_clock_out_at')->orderByDesc('work_date')->first();

        return $previous?->last_clock_out_at?->toImmutable();
    }

    /**
     * The remote days and the days with worked time of the year, this day included.
     *
     * @return array{0: int, 1: int}
     */
    private function yearCounters(string $employeeId, CarbonImmutable $date, bool $remoteToday, bool $workedToday): array
    {
        $sheets = DailyAttendanceTimesheet::query()
            ->where('employee_id', $employeeId)
            ->where('work_date', '>=', $date->format('Y').'-01-01')
            ->where('work_date', '<', $date->format('Y-m-d'))
            ->where('actual_worked_minutes', '>', 0)
            ->get(['work_mode']);

        $telework = $sheets->filter(static fn (DailyAttendanceTimesheet $sheet): bool => $sheet->work_mode === WorkMode::RemoteSmartWorking)->count();

        return [$telework + ($remoteToday && $workedToday ? 1 : 0), $sheets->count() + ($workedToday ? 1 : 0)];
    }

    /**
     * @param  list<string>  $before
     * @param  list<string>  $after
     */
    private function sameCodes(array $before, array $after): bool
    {
        sort($before);
        sort($after);

        return $before === $after;
    }
}
