<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\CollectionRemittances\Domain\Enums\CreditFacilityType;
use Modules\Treasury\Models\BankAccount;

/**
 * Credit facility of a bank account (castelletto): SBF Ri.Ba., invoice advance and the two factoring forms.
 *
 * @property string $company_bank_account_id
 * @property CreditFacilityType $facility_type
 * @property string $granted_limit_amount
 * @property string $utilized_amount
 * @property string $available_amount
 * @property string $interest_rate_percentage
 * @property string $commission_fee_amount
 * @property string $advance_percentage
 * @property string $currency
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 */
final class BankCreditLine extends BaseEnterpriseModel
{
    protected $table = 'bank_credit_lines';

    protected function casts(): array
    {
        return [
            'facility_type' => CreditFacilityType::class,
            'granted_limit_amount' => 'decimal:2',
            'utilized_amount' => 'decimal:2',
            'available_amount' => 'decimal:2',
            'interest_rate_percentage' => 'decimal:4',
            'commission_fee_amount' => 'decimal:2',
            'advance_percentage' => 'decimal:2',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'company_bank_account_id');
    }

    /** @return HasMany<CollectionRemittanceBatch, $this> */
    public function batches(): HasMany
    {
        return $this->hasMany(CollectionRemittanceBatch::class, 'bank_credit_line_id');
    }

    public function isValidOn(string $date): bool
    {
        return $this->is_active
            && ($this->valid_from === null || $this->valid_from->toDateString() <= $date)
            && ($this->valid_to === null || $this->valid_to->toDateString() >= $date);
    }
}
