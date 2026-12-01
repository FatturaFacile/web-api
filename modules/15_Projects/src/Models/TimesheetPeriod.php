<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * The project hours of one employee in one ISO week (Mod 080). The daily rows of project_timesheets belong to it; the
 * period carries the weekly totals, the line manager decision and the comparison with the clocked attendance.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property string $employee_id
 * @property string $week_iso
 * @property CarbonInterface $start_date
 * @property CarbonInterface $end_date
 * @property string $total_logged_hours
 * @property string $billable_hours
 * @property string $non_billable_hours
 * @property string $status
 * @property CarbonInterface|null $submitted_at
 * @property string|null $line_manager_id
 * @property string|null $line_manager_approved_by
 * @property CarbonInterface|null $line_manager_approved_at
 * @property string|null $rejected_by
 * @property CarbonInterface|null $rejected_at
 * @property string|null $rejection_reason
 * @property string|null $attendance_hours
 * @property string|null $attendance_delta_hours
 * @property string|null $attendance_status
 * @property string|null $discrepancy_note
 * @property string|null $workflow_instance_id
 */
final class TimesheetPeriod extends BaseEnterpriseModel
{
    public const string Draft = 'Draft';

    public const string Submitted = 'Submitted';

    public const string Approved = 'Approved';

    public const string Rejected = 'Rejected';

    public const string Locked = 'Locked';

    /** Statuses in which the employee can still change the grid. */
    public const array EditableStatuses = [self::Draft, self::Rejected];

    protected $table = 'project_timesheet_periods';

    protected function casts(): array
    {
        return [
            'start_date' => 'date',
            'end_date' => 'date',
            'total_logged_hours' => 'decimal:2',
            'billable_hours' => 'decimal:2',
            'non_billable_hours' => 'decimal:2',
            'attendance_hours' => 'decimal:2',
            'attendance_delta_hours' => 'decimal:2',
            'submitted_at' => 'datetime',
            'line_manager_approved_at' => 'datetime',
            'rejected_at' => 'datetime',
        ];
    }

    public function isEditable(): bool
    {
        return in_array($this->status, self::EditableStatuses, true);
    }

    /**
     * @return HasMany<ProjectTimesheet, $this>
     */
    public function entries(): HasMany
    {
        return $this->hasMany(ProjectTimesheet::class, 'timesheet_period_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(User::class, 'employee_id');
    }
}
