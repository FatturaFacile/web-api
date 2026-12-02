<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;

/**
 * An intercompany interest rate to validate against the annual ESTV circular. The direction is seen from the Swiss company. The average
 * principal and the year fraction of the period turn a rate gap into an interest amount.
 */
final readonly class RateCheckInput
{
    public function __construct(
        public string $appliedRatePercent,
        public SafeHarbourDirection $direction,
        public string $currency,
        public int $fiscalYear,
        public string $averagePrincipal,
        public string $yearFraction,
        public ?string $minLendingRate,
        public ?string $maxBorrowingRate,
        public ?string $circularReference,
        public bool $rateKnown = true,
    ) {}
}
