<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;
use Modules\HumanResources\Models\Employee;

/**
 * The monthly closure of an employee: the totals and the payroll-ready payload handed to the payroll modules (Mod 076 / 077).
 *
 * @property string $employee_id
 * @property int $year
 * @property int $month
 * @property Jurisdiction $jurisdiction
 * @property array<string, mixed> $totals
 * @property array<string, mixed> $payroll_payload
 * @property string|null $closed_by_user_id
 * @property CarbonInterface $closed_at
 */
final class AttendanceMonthlyClosure extends BaseEnterpriseModel
{
    protected $table = 'attendance_monthly_closures';

    protected static function booted(): void
    {
        self::deleting(static function (self $closure): void {
            $configured = AttendanceSetting::query()->value('retention_lock_years');
            $periodEnd = CarbonImmutable::create($closure->year, $closure->month, 1, 0, 0, 0, 'UTC')->endOfMonth();
            (new RetentionPolicyService)->guardDeletable(
                $periodEnd,
                null,
                $configured !== null ? (int) $configured : null,
            );
        });
    }

    protected function casts(): array
    {
        return [
            'year' => 'integer',
            'month' => 'integer',
            'jurisdiction' => Jurisdiction::class,
            'totals' => 'array',
            'payroll_payload' => 'array',
            'closed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
