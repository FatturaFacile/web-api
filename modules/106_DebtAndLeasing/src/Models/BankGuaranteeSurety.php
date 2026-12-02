<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\DebtAndLeasing\Domain\Enums\CommissionBillingFrequency;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteePurpose;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteeStatus;

/**
 * Bank or insurance guarantee (tender deposit, performance bond, lease deposit, customs guarantee, advance payment bond).
 *
 * @property string $issuer_bank_or_insurance_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string $beneficiary_partner_id
 * @property string|null $credit_facility_line_id
 * @property string|null $commission_expense_account_id
 * @property string $guarantee_number
 * @property GuaranteePurpose $guarantee_purpose
 * @property string|null $description
 * @property string $currency
 * @property string $guaranteed_amount
 * @property string $commission_rate_percent
 * @property CommissionBillingFrequency $commission_billing_frequency
 * @property string $minimum_commission_amount
 * @property CarbonInterface $issue_date
 * @property CarbonInterface $expiry_date
 * @property CarbonInterface|null $project_completion_expected_date
 * @property bool $auto_renewal_flag
 * @property int $auto_renewal_notice_days
 * @property CarbonInterface|null $released_returned_at
 * @property CarbonInterface|null $called_at
 * @property string|null $called_amount
 * @property GuaranteeStatus $status
 */
final class BankGuaranteeSurety extends BaseEnterpriseModel
{
    protected $table = 'bank_guarantees_sureties';

    protected function casts(): array
    {
        return [
            'guarantee_purpose' => GuaranteePurpose::class,
            'commission_billing_frequency' => CommissionBillingFrequency::class,
            'status' => GuaranteeStatus::class,
            'guaranteed_amount' => 'decimal:4',
            'commission_rate_percent' => 'decimal:6',
            'minimum_commission_amount' => 'decimal:4',
            'called_amount' => 'decimal:4',
            'issue_date' => 'date',
            'expiry_date' => 'date',
            'project_completion_expected_date' => 'date',
            'released_returned_at' => 'date',
            'called_at' => 'date',
            'auto_renewal_flag' => 'boolean',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function issuer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'issuer_bank_or_insurance_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function beneficiary(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'beneficiary_partner_id');
    }

    /** @return BelongsTo<GuaranteeFacilityLine, $this> */
    public function facility(): BelongsTo
    {
        return $this->belongsTo(GuaranteeFacilityLine::class, 'credit_facility_line_id');
    }

    /** @return HasMany<BankGuaranteeCommission, $this> */
    public function commissions(): HasMany
    {
        return $this->hasMany(BankGuaranteeCommission::class, 'bank_guarantee_id')->orderBy('period_start_date');
    }

    /** @return HasMany<BankGuaranteeAlert, $this> */
    public function alerts(): HasMany
    {
        return $this->hasMany(BankGuaranteeAlert::class, 'bank_guarantee_id');
    }

    /**
     * Guarantees that still weigh on the facility and the off-balance-sheet exposure.
     *
     * @param  Builder<self>  $query
     * @return Builder<self>
     */
    public function scopeOutstanding(Builder $query): Builder
    {
        return $query->whereIn('status', [GuaranteeStatus::ACTIVE->value, GuaranteeStatus::EXPIRING_SOON->value, GuaranteeStatus::PENDING_RELEASE->value]);
    }
}
