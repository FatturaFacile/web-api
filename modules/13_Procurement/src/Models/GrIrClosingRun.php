<?php

declare(strict_types=1);

namespace Modules\Procurement\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * The GR/IR closing of one period of a tenant: the goods received not invoiced at the period end, the accrual entry that
 * moves them from the clearing account to the accrued liability account, and the reversal entry of the first day of the
 * next period.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $period_key
 * @property Carbon $period_end
 * @property string $status
 * @property string $reversal_status
 * @property Carbon $reversal_date
 * @property string $accounting_standard
 * @property string $clearing_account_code
 * @property string $accrued_account_code
 * @property string $currency
 * @property string $total_amount
 * @property int $line_count
 * @property string|null $journal_entry_id
 * @property string|null $reversal_journal_entry_id
 * @property Carbon|null $posted_at
 * @property Carbon|null $reversed_at
 * @property string|null $run_by
 * @property string|null $reversed_by
 * @property string|null $reversal_reason
 */
final class GrIrClosingRun extends BaseEnterpriseModel
{
    public const string StatusPosted = 'posted';

    public const string StatusReversed = 'reversed';

    public const string StatusNoAccrual = 'no_accrual';

    public const string ReversalPending = 'pending';

    public const string ReversalPosted = 'posted';

    public const string ReversalNotRequired = 'not_required';

    protected $table = 'grir_closing_runs';

    /**
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'period_end' => 'date',
            'reversal_date' => 'date',
            'total_amount' => 'decimal:2',
            'line_count' => 'integer',
            'posted_at' => 'datetime',
            'reversed_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<GrIrClosingLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(GrIrClosingLine::class, 'run_id');
    }
}
