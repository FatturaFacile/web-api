<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;

/**
 * Settlement of a share of a derivative (the settlement of an allocation to a commercial item). The share is the settled fraction of the
 * notional (0..1]; the cash result is signed (positive: the company receives the settlement amount).
 */
final readonly class SettlementAccountingContext
{
    public function __construct(
        public HedgePurpose $purpose,
        public string $share,
        public string $carryingAmount,
        public string $effectivePortion,
        public string $cashResult,
        public string $description,
    ) {}
}
