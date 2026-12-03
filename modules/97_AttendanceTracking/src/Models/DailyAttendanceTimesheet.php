<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\ComplianceStatus;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;
use Modules\HumanResources\Models\Employee;

/**
 * The computed summary of one working day of an employee, rebuilt from the punches after every punch and correction until the month is closed
 * for payroll.
 *
 * @property string $employee_id
 * @property CarbonInterface $work_date
 * @property Jurisdiction $jurisdiction
 * @property SecoRegime|null $seco_regime
 * @property WorkMode|null $work_mode
 * @property CarbonInterface|null $first_clock_in_at
 * @property CarbonInterface|null $last_clock_out_at
 * @property int $scheduled_minutes
 * @property int $actual_worked_minutes
 * @property int $break_minutes
 * @property int $mandatory_unpaid_break_deducted_minutes
 * @property int $delta_flextime_minutes
 * @property int $swiss_ueberstunden_minutes
 * @property int $swiss_ueberzeit_minutes
 * @property int $italian_overtime_minutes
 * @property int $approved_overtime_minutes
 * @property OvertimeCompensationMode|null $overtime_compensation_mode
 * @property int $night_shift_minutes
 * @property int $sunday_holiday_minutes
 * @property bool $meal_voucher_eligible
 * @property ComplianceStatus $compliance_status
 * @property list<array{code: string, severity: string, params: array<string, mixed>}>|null $compliance_anomalies
 * @property TimesheetStatus $status
 * @property CarbonInterface|null $validated_at
 * @property string|null $validated_by_user_id
 * @property string|null $validation_note
 * @property CarbonInterface|null $closed_at
 * @property string|null $closed_by_user_id
 */
final class DailyAttendanceTimesheet extends BaseEnterpriseModel
{
    protected $table = 'attendance_daily_timesheets';

    protected static function booted(): void
    {
        self::deleting(static function (self $sheet): void {
            $configured = AttendanceSetting::query()->value('retention_lock_years');
            (new RetentionPolicyService)->guardDeletable(
                CarbonImmutable::parse($sheet->work_date->format('Y-m-d'), 'UTC'),
                null,
                $configured !== null ? (int) $configured : null,
            );
        });
    }

    protected function casts(): array
    {
        return [
            'work_date' => 'date:Y-m-d',
            'jurisdiction' => Jurisdiction::class,
            'seco_regime' => SecoRegime::class,
            'work_mode' => WorkMode::class,
            'first_clock_in_at' => 'datetime',
            'last_clock_out_at' => 'datetime',
            'scheduled_minutes' => 'integer',
            'actual_worked_minutes' => 'integer',
            'break_minutes' => 'integer',
            'mandatory_unpaid_break_deducted_minutes' => 'integer',
            'delta_flextime_minutes' => 'integer',
            'swiss_ueberstunden_minutes' => 'integer',
            'swiss_ueberzeit_minutes' => 'integer',
            'italian_overtime_minutes' => 'integer',
            'approved_overtime_minutes' => 'integer',
            'overtime_compensation_mode' => OvertimeCompensationMode::class,
            'night_shift_minutes' => 'integer',
            'sunday_holiday_minutes' => 'integer',
            'meal_voucher_eligible' => 'boolean',
            'compliance_status' => ComplianceStatus::class,
            'compliance_anomalies' => 'array',
            'status' => TimesheetStatus::class,
            'validated_at' => 'datetime',
            'closed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    public function isClosed(): bool
    {
        return $this->status === TimesheetStatus::ClosedForPayroll;
    }

    /** The overtime of the day that the labour law counts for the jurisdiction. */
    public function overtimeMinutes(): int
    {
        return $this->swiss_ueberstunden_minutes + $this->swiss_ueberzeit_minutes + $this->italian_overtime_minutes;
    }

    /**
     * @return list<string>
     */
    public function anomalyCodes(): array
    {
        return array_map(static fn (array $anomaly): string => (string) $anomaly['code'], $this->compliance_anomalies ?? []);
    }
}
