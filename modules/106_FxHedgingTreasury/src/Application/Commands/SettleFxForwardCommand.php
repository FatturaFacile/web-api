<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\ValueObjects\ContractId;

/**
 * Settles a forward at the locked-in rate when the hedged item is paid (an allocation, for the amount in the currency of the item) or directly at
 * maturity (no allocation, the amount is a buy-currency notional). Computes the realised FX result against the unhedged spot.
 */
final readonly class SettleFxForwardCommand
{
    public function __construct(
        public ContractId $contractId,
        public CarbonImmutable $settlementDate,
        public ?string $allocationId = null,
        public ?string $amount = null,
        public ?string $spotRate = null,
        public bool $postToLedger = false,
        public ?string $actorId = null,
    ) {}
}
