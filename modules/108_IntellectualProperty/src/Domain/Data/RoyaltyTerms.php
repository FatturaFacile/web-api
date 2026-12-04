<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Data;

use Modules\IntellectualProperty\Domain\Enums\GuaranteePeriod;
use Modules\IntellectualProperty\Domain\Enums\RoyaltyBasis;
use Modules\IntellectualProperty\Domain\Enums\TierMode;
use Modules\IntellectualProperty\Domain\Enums\WithholdingRegime;

/**
 * Commercial terms of a licensing agreement that drive the royalty calculation.
 *
 * @phpstan-type Tier array{min: float, max: float|null, rate_percent: float|null, fixed_unit_amount: float|null}
 */
final readonly class RoyaltyTerms
{
    /**
     * @param  list<Tier>  $tiers
     * @param  array{returns: bool, unconditional_discounts: bool, freight: bool}  $deductibles
     */
    public function __construct(
        public RoyaltyBasis $basis,
        public TierMode $tierMode,
        public array $tiers,
        public array $deductibles,
        public float $minimumGuarantee,
        public ?GuaranteePeriod $guaranteePeriod,
        public float $advanceBalance,
        public WithholdingRegime $withholdingRegime,
        public float $withholdingRate,
    ) {}
}
