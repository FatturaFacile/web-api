<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Paid hours against hours booked on jobs for one employee and period, and the indirect remainder valued at the blended hourly cost.
 *
 * @property string $run_id
 * @property int $period_year
 * @property int $period_month
 * @property string $employee_id
 * @property string|null $department_id
 * @property string $payroll_hours
 * @property string $direct_hours
 * @property string $indirect_hours
 * @property string $overbooked_hours
 * @property string $hourly_cost_rate
 * @property string $indirect_cost
 */
final class IndirectHourReconciliation extends BaseEnterpriseModel
{
    protected $table = 'indirect_hour_reconciliations';

    protected function casts(): array
    {
        return [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'payroll_hours' => 'decimal:2',
            'direct_hours' => 'decimal:2',
            'indirect_hours' => 'decimal:2',
            'overbooked_hours' => 'decimal:2',
            'hourly_cost_rate' => 'decimal:6',
            'indirect_cost' => 'decimal:2',
        ];
    }
}
