<?php

declare(strict_types=1);

namespace Modules\Payroll\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\SoftDeletes;
use Modules\HumanResources\Models\Employee;

/**
 * Where an employee worked on a day: the ledger behind the teleworking ratio, the border return attestation and the
 * cantonal financial compensation. One row per employee and day.
 *
 * @property string $employee_id
 * @property string $location
 * @property string $day_fraction
 * @property string $source
 */
final class PayrollFrontierWorkLog extends PayrollRecord
{
    use SoftDeletes;

    protected $table = 'payroll_frontier_work_logs';

    protected function casts(): array
    {
        return ['work_date' => 'date:Y-m-d', 'day_fraction' => 'decimal:2'];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
