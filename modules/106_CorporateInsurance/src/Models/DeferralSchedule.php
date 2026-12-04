<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\DeferralStatus;

/**
 * One calendar-month segment of the premium competence plan (risconto attivo); posted once to the ledger.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 * @property Carbon|null $deleted_at
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 * @property string $policy_id
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property int $fiscal_year
 * @property int $days
 * @property int $total_days
 * @property string $amount
 * @property DeferralStatus $status
 * @property string|null $journal_entry_id
 * @property Carbon|null $posted_at
 * @property string|null $posted_by
 */
final class DeferralSchedule extends BaseEnterpriseModel
{
    protected $table = 'policy_deferral_schedules';

    protected function casts(): array
    {
        return [
            'status' => DeferralStatus::class,
            'period_start' => 'date',
            'period_end' => 'date',
            'fiscal_year' => 'integer',
            'days' => 'integer',
            'total_days' => 'integer',
            'amount' => 'decimal:2',
            'posted_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CorporatePolicy, $this> */
    public function policy(): BelongsTo
    {
        return $this->belongsTo(CorporatePolicy::class, 'policy_id');
    }
}
