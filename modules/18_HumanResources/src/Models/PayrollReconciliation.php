<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * The snapshot of a locked payroll month: payable hours per employee, anomalies at lock time and the override reason.
 *
 * @property int $year
 * @property int $month
 * @property string|null $time_period_closing_id
 * @property string $status
 * @property int $blocking_count
 * @property int $warning_count
 * @property string|null $override_reason
 * @property Carbon|null $locked_at
 * @property string|null $locked_by
 * @property array<string, mixed>|null $totals
 * @property list<array<string, mixed>>|null $employees
 * @property list<array<string, mixed>>|null $anomalies
 */
final class PayrollReconciliation extends BaseEnterpriseModel
{
    public const string StatusActive = 'active';

    public const string StatusSuperseded = 'superseded';

    protected $table = 'hr_payroll_reconciliations';

    protected function casts(): array
    {
        return [
            'year' => 'integer',
            'month' => 'integer',
            'blocking_count' => 'integer',
            'warning_count' => 'integer',
            'locked_at' => 'datetime',
            'totals' => 'array',
            'employees' => 'array',
            'anomalies' => 'array',
        ];
    }
}
