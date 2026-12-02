<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Commission (provvigione di fideiussione) of one billing period of a guarantee.
 *
 * @property string $bank_guarantee_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property CarbonInterface $period_start_date
 * @property CarbonInterface $period_end_date
 * @property CarbonInterface $due_date
 * @property string $base_amount
 * @property string $rate_percent
 * @property string $commission_amount
 * @property string $status scheduled|posted|cancelled
 * @property string|null $journal_entry_id
 */
final class BankGuaranteeCommission extends BaseEnterpriseModel
{
    public const string SCHEDULED = 'scheduled';

    public const string POSTED = 'posted';

    public const string CANCELLED = 'cancelled';

    protected $table = 'bank_guarantee_commissions';

    /** @return BelongsTo<BankGuaranteeSurety, $this> */
    public function guarantee(): BelongsTo
    {
        return $this->belongsTo(BankGuaranteeSurety::class, 'bank_guarantee_id');
    }

    protected function casts(): array
    {
        return [
            'period_start_date' => 'date',
            'period_end_date' => 'date',
            'due_date' => 'date',
            'base_amount' => 'decimal:4',
            'rate_percent' => 'decimal:6',
            'commission_amount' => 'decimal:4',
        ];
    }
}
