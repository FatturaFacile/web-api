<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\TimeBankBucket;
use Modules\AttendanceTracking\Domain\Enums\TimeBankTransactionType;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;

/**
 * An immutable posting of the time bank, linked to the daily timesheet it comes from or to the monthly closure that paid it out.
 *
 * @property string $ledger_id
 * @property string $employee_id
 * @property string|null $daily_attendance_timesheet_id
 * @property string|null $monthly_closure_id
 * @property TimeBankBucket $bucket
 * @property TimeBankTransactionType $type
 * @property int $minutes
 * @property int $balance_after_minutes
 * @property CarbonInterface $effective_date
 * @property string|null $reason_code
 * @property string|null $reference_type
 * @property string|null $reference_id
 * @property string|null $notes
 * @property string|null $created_by_user_id
 */
final class EmployeeTimeBankTransaction extends BaseEnterpriseModel
{
    protected $table = 'attendance_time_bank_transactions';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw AttendanceException::because('ledger_immutable', [], 409);
        });
        self::deleting(static function (): never {
            throw AttendanceException::because('ledger_immutable', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'bucket' => TimeBankBucket::class,
            'type' => TimeBankTransactionType::class,
            'minutes' => 'integer',
            'balance_after_minutes' => 'integer',
            'effective_date' => 'date:Y-m-d',
        ];
    }

    /** @return BelongsTo<EmployeeTimeBankLedger, $this> */
    public function ledger(): BelongsTo
    {
        return $this->belongsTo(EmployeeTimeBankLedger::class, 'ledger_id');
    }
}
