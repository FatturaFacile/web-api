<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\ValueObjects\ContractId;

/**
 * Values a derivative at a date (discounted forward method on the BCE / BNS curve), splits the result into effective and ineffective portion and
 * generates the accounting entry of the change since the previous valuation (posted to the ledger on request).
 */
final readonly class ComputeFxDerivativeMarkToMarketCommand
{
    public function __construct(
        public ContractId $contractId,
        public CarbonImmutable $valuationDate,
        public bool $postToLedger = false,
        public ?string $actorId = null,
    ) {}
}
