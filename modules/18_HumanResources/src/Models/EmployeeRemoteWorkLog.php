<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Tracks telework / home-office days for cross-border workers.
 *
 * @property Carbon $work_date
 */
final class EmployeeRemoteWorkLog extends BaseEnterpriseModel
{
    protected $table = 'employee_remote_work_logs';

    protected function casts(): array
    {
        return [
            'work_date' => 'date',
            'day_fraction' => 'decimal:1',
        ];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
