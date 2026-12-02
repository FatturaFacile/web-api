<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\BillsPortfolio\Domain\Enums\ListStatus;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\Treasury\Models\BankAccount;

/**
 * A bank presentation list (distinta): discount, SBF, after collection or cheque deposit.
 *
 * @property string $company_bank_account_id
 * @property int $batch_number
 * @property string $list_number
 * @property PortfolioListType $list_type
 * @property ListStatus $status
 * @property CarbonInterface $presentation_date
 * @property CarbonInterface|null $value_date
 * @property string $currency
 * @property int $effects_count
 * @property string $total_nominal_amount
 * @property string $advance_percentage
 * @property string $discount_rate_percentage
 * @property int $value_days
 * @property string $average_bank_days
 * @property string $commission_percentage
 * @property string $commission_fixed_per_effect
 * @property string $discount_interest_amount
 * @property string $collection_commission_amount
 * @property string $bank_exposure_amount
 * @property string $net_proceeds_amount
 * @property CarbonInterface|null $credited_at
 * @property CarbonInterface|null $closed_at
 * @property string|null $presentation_journal_entry_id
 * @property string|null $settlement_journal_entry_id
 * @property string|null $notes
 */
final class BillDiscountList extends BaseEnterpriseModel
{
    protected $table = 'bill_discount_lists';

    protected function casts(): array
    {
        return [
            'list_type' => PortfolioListType::class,
            'status' => ListStatus::class,
            'presentation_date' => 'date',
            'value_date' => 'date',
            'credited_at' => 'date',
            'closed_at' => 'date',
            'batch_number' => 'integer',
            'effects_count' => 'integer',
            'value_days' => 'integer',
            'total_nominal_amount' => 'decimal:2',
            'advance_percentage' => 'decimal:2',
            'discount_rate_percentage' => 'decimal:4',
            'average_bank_days' => 'decimal:2',
            'commission_percentage' => 'decimal:4',
            'commission_fixed_per_effect' => 'decimal:2',
            'discount_interest_amount' => 'decimal:2',
            'collection_commission_amount' => 'decimal:2',
            'bank_exposure_amount' => 'decimal:2',
            'net_proceeds_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'company_bank_account_id');
    }

    /** @return HasMany<BillDiscountListItem, $this> */
    public function items(): HasMany
    {
        return $this->hasMany(BillDiscountListItem::class, 'bill_discount_list_id');
    }
}
