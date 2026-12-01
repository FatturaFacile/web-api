<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * The running balances of an employee: the flexitime bank (Gleitzeit, banca ore), the statutory overtime owed (Ueberzeit, art. 12/13 ArG) and the
 * telework counters of the year. The balances are the sum of the transactions; the counters are recomputed from the timesheets.
 *
 * @property string $employee_id
 * @property int $gleitzeit_balance_minutes
 * @property int $ueberzeit_arg_balance_minutes
 * @property int $ytd_year
 * @property int $telework_days_ytd
 * @property int $total_working_days_ytd
 * @property string $telework_percentage_ytd
 */
final class EmployeeTimeBankLedger extends BaseEnterpriseModel
{
    protected $table = 'attendance_time_bank_ledgers';

    protected function casts(): array
    {
        return [
            'gleitzeit_balance_minutes' => 'integer',
            'ueberzeit_arg_balance_minutes' => 'integer',
            'ytd_year' => 'integer',
            'telework_days_ytd' => 'integer',
            'total_working_days_ytd' => 'integer',
            'telework_percentage_ytd' => 'decimal:2',
        ];
    }

    /** @return HasMany<EmployeeTimeBankTransaction, $this> */
    public function transactions(): HasMany
    {
        return $this->hasMany(EmployeeTimeBankTransaction::class, 'ledger_id');
    }
}
