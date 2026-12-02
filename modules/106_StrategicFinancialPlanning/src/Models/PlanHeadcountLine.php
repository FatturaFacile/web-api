<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Planned hires (positive headcount) or exits (negative) of a role.
 *
 * @property string $plan_id
 * @property string $role
 * @property string $headcount
 * @property string $gross_annual_salary
 * @property int $start_month
 * @property int|null $end_month
 */
final class PlanHeadcountLine extends BaseEnterpriseModel
{
    protected $table = 'plan_headcount_lines';

    protected function casts(): array
    {
        return ['headcount' => 'decimal:2', 'gross_annual_salary' => 'decimal:2', 'start_month' => 'integer', 'end_month' => 'integer'];
    }

    /** @return BelongsTo<FinancialPlan, $this> */
    public function plan(): BelongsTo
    {
        return $this->belongsTo(FinancialPlan::class, 'plan_id');
    }
}
