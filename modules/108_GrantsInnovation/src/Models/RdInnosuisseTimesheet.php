<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\GrantsInnovation\Domain\Enums\ContributionType;
use Modules\GrantsInnovation\Domain\Enums\TimesheetStatus;

/**
 * Monthly R&D / Innosuisse hours of an employee on a project with the real hourly cost, the cap and the dual signature.
 *
 * @property string $project_id
 * @property string $employee_id
 * @property int $period_year
 * @property int $period_month
 * @property ContributionType $contribution_type
 * @property string|null $role_category
 * @property string $hours_logged
 * @property string $total_employee_worked_hours_month
 * @property string $actual_hourly_employer_cost
 * @property array<string, mixed>|null $cost_breakdown
 * @property string|null $innosuisse_max_hourly_cap
 * @property string $applied_hourly_rate
 * @property string $total_eligible_cost
 * @property bool $double_dipping_verified
 * @property CarbonInterface|null $researcher_signed_at
 * @property string|null $researcher_signature_hash
 * @property string|null $researcher_signed_by
 * @property CarbonInterface|null $pm_signed_at
 * @property string|null $pm_signature_hash
 * @property string|null $pm_signed_by
 * @property TimesheetStatus $status
 */
final class RdInnosuisseTimesheet extends BaseEnterpriseModel
{
    protected $table = 'grants_rd_innosuisse_timesheets';

    protected function casts(): array
    {
        return [
            'contribution_type' => ContributionType::class,
            'status' => TimesheetStatus::class,
            'hours_logged' => 'decimal:2',
            'total_employee_worked_hours_month' => 'decimal:2',
            'actual_hourly_employer_cost' => 'decimal:4',
            'cost_breakdown' => 'array',
            'innosuisse_max_hourly_cap' => 'decimal:2',
            'applied_hourly_rate' => 'decimal:4',
            'total_eligible_cost' => 'decimal:2',
            'double_dipping_verified' => 'boolean',
            'researcher_signed_at' => 'datetime',
            'pm_signed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
