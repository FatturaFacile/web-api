<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IntellectualProperty\Domain\Enums\AgreementDirection;
use Modules\IntellectualProperty\Domain\Enums\AgreementStatus;
use Modules\IntellectualProperty\Domain\Enums\BillingFrequency;
use Modules\IntellectualProperty\Domain\Enums\Exclusivity;
use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;

/**
 * @property string $contract_code
 * @property string $title
 * @property AgreementDirection $direction
 * @property string $counterparty_id
 * @property list<string>|null $ip_family_ids
 * @property list<string>|null $covered_product_skus
 * @property list<string>|null $territory_codes
 * @property Exclusivity $exclusivity
 * @property CarbonInterface $effective_date
 * @property CarbonInterface|null $expiration_date
 * @property RoyaltyBasis $royalty_basis
 * @property TierMode $tier_mode
 * @property list<array<string, mixed>>|null $royalty_rate_tiers
 * @property array<string, bool>|null $deductible_items_config
 * @property BillingFrequency $billing_frequency
 * @property string $minimum_guarantee_amount
 * @property GuaranteePeriod|null $minimum_guarantee_period
 * @property string $upfront_advance_amount
 * @property string $advance_recoupment_balance
 * @property WithholdingRegime $withholding_tax_regime
 * @property string $withholding_tax_rate
 * @property string $currency
 * @property AgreementStatus $status
 */
final class IpLicensingAgreement extends BaseEnterpriseModel
{
    protected $table = 'ip_licensing_agreements';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'direction' => AgreementDirection::class,
            'exclusivity' => Exclusivity::class,
            'royalty_basis' => RoyaltyBasis::class,
            'tier_mode' => TierMode::class,
            'billing_frequency' => BillingFrequency::class,
            'minimum_guarantee_period' => GuaranteePeriod::class,
            'withholding_tax_regime' => WithholdingRegime::class,
            'status' => AgreementStatus::class,
            'effective_date' => 'date:Y-m-d',
            'expiration_date' => 'date:Y-m-d',
            'ip_family_ids' => 'array',
            'covered_product_skus' => 'array',
            'territory_codes' => 'array',
            'royalty_rate_tiers' => 'array',
            'deductible_items_config' => 'array',
            'minimum_guarantee_amount' => 'decimal:2',
            'upfront_advance_amount' => 'decimal:2',
            'advance_recoupment_balance' => 'decimal:2',
            'withholding_tax_rate' => 'decimal:2',
        ];
    }

    /** @return HasMany<IpRoyaltyStatement, $this> */
    public function statements(): HasMany
    {
        return $this->hasMany(IpRoyaltyStatement::class, 'agreement_id');
    }
}
