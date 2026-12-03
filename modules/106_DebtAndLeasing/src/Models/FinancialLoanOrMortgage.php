<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LoanStatus;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;

/**
 * Loan or mortgage (chirographic, Italian mortgage, Swiss fixed-rate or SARON mortgage).
 *
 * @property string $bank_partner_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $ledger_account_id
 * @property string|null $interest_expense_account_id
 * @property string|null $fees_expense_account_id
 * @property string|null $payment_bank_account_id
 * @property string $code
 * @property string|null $description
 * @property string|null $contract_number
 * @property Jurisdiction $jurisdiction
 * @property LoanType $loan_type
 * @property MortgageRank $mortgage_rank
 * @property string $currency
 * @property string $principal_amount
 * @property string $residual_principal
 * @property CarbonInterface $disbursement_date
 * @property CarbonInterface $first_installment_date
 * @property CarbonInterface $maturity_date
 * @property int $duration_months
 * @property InstallmentFrequency $installment_frequency
 * @property InterestType $interest_type
 * @property string $base_rate_percent
 * @property string $spread_bps
 * @property string|null $floor_rate_percent
 * @property string|null $cap_rate_percent
 * @property int $saron_lookback_days
 * @property bool $saron_observation_shift
 * @property AmortizationMethod $amortization_method
 * @property AmortizationMode $amortization_mode
 * @property string|null $amortizing_amount
 * @property int|null $amortization_months
 * @property CarbonInterface|null $borrower_retirement_date
 * @property DayCountConvention $day_count_convention
 * @property string $ancillary_fees_per_installment
 * @property string $upfront_costs
 * @property string $early_settlement_penalty_percent
 * @property string|null $taeg_isc_percent
 * @property string|null $tegm_usury_threshold_percent
 * @property LoanStatus $status
 * @property string|null $renegotiated_from_id
 * @property CarbonInterface|null $settled_at
 * @property CarbonInterface|null $schedule_generated_at
 */
final class FinancialLoanOrMortgage extends BaseEnterpriseModel
{
    protected $table = 'financial_loans_mortgages';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'loan_type' => LoanType::class,
            'mortgage_rank' => MortgageRank::class,
            'installment_frequency' => InstallmentFrequency::class,
            'interest_type' => InterestType::class,
            'amortization_method' => AmortizationMethod::class,
            'amortization_mode' => AmortizationMode::class,
            'day_count_convention' => DayCountConvention::class,
            'status' => LoanStatus::class,
            'principal_amount' => 'decimal:4',
            'residual_principal' => 'decimal:4',
            'base_rate_percent' => 'decimal:6',
            'spread_bps' => 'decimal:2',
            'floor_rate_percent' => 'decimal:6',
            'cap_rate_percent' => 'decimal:6',
            'amortizing_amount' => 'decimal:4',
            'ancillary_fees_per_installment' => 'decimal:4',
            'upfront_costs' => 'decimal:4',
            'early_settlement_penalty_percent' => 'decimal:4',
            'taeg_isc_percent' => 'decimal:6',
            'tegm_usury_threshold_percent' => 'decimal:6',
            'saron_observation_shift' => 'boolean',
            'disbursement_date' => 'date',
            'first_installment_date' => 'date',
            'maturity_date' => 'date',
            'borrower_retirement_date' => 'date',
            'settled_at' => 'date',
            'schedule_generated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function bank(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'bank_partner_id');
    }

    /** @return HasMany<AmortizationInstallment, $this> */
    public function installments(): HasMany
    {
        return $this->hasMany(AmortizationInstallment::class, 'owner_id')
            ->where('owner_type', ScheduleOwnerType::LOAN->value)
            ->orderBy('installment_number');
    }

    /**
     * @param  Builder<self>  $query
     * @return Builder<self>
     */
    public function scopeOutstanding(Builder $query): Builder
    {
        return $query->whereIn('status', [LoanStatus::ACTIVE->value, LoanStatus::RENEGOTIATED->value]);
    }
}
