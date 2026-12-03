<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;

/**
 * Lease contract with its maxicanone, installments and redemption price (OIC 12 patrimonial method or IFRS 16 / FER 13).
 *
 * @property string $lessor_company_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $linked_asset_id
 * @property string|null $lease_liability_account_id
 * @property string|null $interest_expense_account_id
 * @property string|null $lease_cost_account_id
 * @property string|null $prepaid_account_id
 * @property string|null $asset_acquisition_account_id
 * @property string|null $payment_bank_account_id
 * @property string $contract_number
 * @property string|null $description
 * @property string $currency
 * @property string $asset_value
 * @property string $initial_down_payment_maxicanone
 * @property int $monthly_installments_count
 * @property string $periodic_installment_amount
 * @property string $final_redemption_buyout_amount
 * @property InstallmentFrequency $installment_frequency
 * @property string|null $implicit_interest_rate_tir
 * @property CarbonInterface $start_date
 * @property CarbonInterface $end_date
 * @property int $total_contract_days
 * @property int|null $useful_life_months
 * @property LeasingAccountingMethod $accounting_method
 * @property LeasingStatus $status
 * @property CarbonInterface|null $schedule_generated_at
 */
final class LeasingContractSchedule extends BaseEnterpriseModel
{
    protected $table = 'leasing_contracts';

    protected function casts(): array
    {
        return [
            'installment_frequency' => InstallmentFrequency::class,
            'accounting_method' => LeasingAccountingMethod::class,
            'status' => LeasingStatus::class,
            'asset_value' => 'decimal:4',
            'initial_down_payment_maxicanone' => 'decimal:4',
            'periodic_installment_amount' => 'decimal:4',
            'final_redemption_buyout_amount' => 'decimal:4',
            'implicit_interest_rate_tir' => 'decimal:6',
            'start_date' => 'date',
            'end_date' => 'date',
            'schedule_generated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function lessor(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'lessor_company_id');
    }

    /** @return BelongsTo<FixedAsset, $this> */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(FixedAsset::class, 'linked_asset_id');
    }

    /** @return HasMany<AmortizationInstallment, $this> */
    public function installments(): HasMany
    {
        return $this->hasMany(AmortizationInstallment::class, 'owner_id')
            ->where('owner_type', ScheduleOwnerType::LEASING->value)
            ->orderBy('installment_number');
    }

    /** @return HasMany<MaxicanonePosting, $this> */
    public function maxicanonePostings(): HasMany
    {
        return $this->hasMany(MaxicanonePosting::class, 'leasing_contract_id')->orderBy('fiscal_year');
    }

    /**
     * @param  Builder<self>  $query
     * @return Builder<self>
     */
    public function scopeOutstanding(Builder $query): Builder
    {
        return $query->where('status', LeasingStatus::ACTIVE->value);
    }
}
