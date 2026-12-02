<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentBasis;
use Modules\CorporateInsurance\Domain\Enums\Jurisdiction;
use Modules\CorporateInsurance\Domain\Enums\PaymentFrequency;
use Modules\CorporateInsurance\Domain\Enums\PolicyCategory;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;

/**
 * A corporate insurance policy (aggregate root): cover terms, fiscal terms of Italy or Switzerland and the year-end adjustment parameters.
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
 * @property string $policy_number
 * @property string $internal_protocol
 * @property PolicyCategory $category
 * @property PolicyStatus $status
 * @property string|null $insurer_id
 * @property string $insurer_name
 * @property string|null $broker_id
 * @property string|null $broker_name
 * @property string|null $broker_email
 * @property string|null $broker_phone
 * @property Carbon $effective_date
 * @property Carbon $expiration_date
 * @property bool $tacit_renewal
 * @property int $cancellation_notice_days
 * @property list<int>|null $alert_thresholds
 * @property string $provisional_premium
 * @property PaymentFrequency $payment_frequency
 * @property string $currency
 * @property Jurisdiction $fiscal_jurisdiction
 * @property string $tax_rate
 * @property string $tax_amount
 * @property string $gross_premium
 * @property string|null $vat_exemption_code
 * @property string|null $ceiling_amount
 * @property list<array{label: string, amount: float|int|string}>|null $sub_limits
 * @property string $deductible_fixed
 * @property string $uncovered_percentage
 * @property string $uncovered_min
 * @property string|null $uncovered_max
 * @property bool $is_adjustable
 * @property AdjustmentBasis|null $adjustment_basis
 * @property string|null $adjustment_rate_per_mille
 * @property array<string, float|int|string>|null $adjustment_rate_overrides
 * @property string|null $minimum_guaranteed_premium
 * @property string|null $inception_journal_entry_id
 * @property string|null $notes
 */
final class CorporatePolicy extends BaseEnterpriseModel
{
    protected $table = 'corporate_policies';

    protected function casts(): array
    {
        return [
            'category' => PolicyCategory::class,
            'status' => PolicyStatus::class,
            'payment_frequency' => PaymentFrequency::class,
            'fiscal_jurisdiction' => Jurisdiction::class,
            'adjustment_basis' => AdjustmentBasis::class,
            'effective_date' => 'date',
            'expiration_date' => 'date',
            'tacit_renewal' => 'boolean',
            'cancellation_notice_days' => 'integer',
            'alert_thresholds' => 'array',
            'provisional_premium' => 'decimal:2',
            'tax_rate' => 'decimal:3',
            'tax_amount' => 'decimal:2',
            'gross_premium' => 'decimal:2',
            'ceiling_amount' => 'decimal:2',
            'sub_limits' => 'array',
            'deductible_fixed' => 'decimal:2',
            'uncovered_percentage' => 'decimal:2',
            'uncovered_min' => 'decimal:2',
            'uncovered_max' => 'decimal:2',
            'is_adjustable' => 'boolean',
            'adjustment_rate_per_mille' => 'decimal:4',
            'adjustment_rate_overrides' => 'array',
            'minimum_guaranteed_premium' => 'decimal:2',
        ];
    }

    /** @return HasMany<CoveredAsset, $this> */
    public function assets(): HasMany
    {
        return $this->hasMany(CoveredAsset::class, 'policy_id');
    }

    /** @return HasMany<DeferralSchedule, $this> */
    public function deferrals(): HasMany
    {
        return $this->hasMany(DeferralSchedule::class, 'policy_id');
    }

    /** @return HasMany<PremiumAdjustment, $this> */
    public function adjustments(): HasMany
    {
        return $this->hasMany(PremiumAdjustment::class, 'policy_id');
    }

    /** @return HasMany<CorporateClaim, $this> */
    public function claims(): HasMany
    {
        return $this->hasMany(CorporateClaim::class, 'policy_id');
    }
}
