<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\ValueObjects\ContractId;

/**
 * Allocates an FX forward (all or part of its notional) to a customer / supplier invoice or an order: the forward rate is locked in for the amount.
 * The amount is in the currency of the item.
 */
final readonly class AllocateFxForwardToCommercialItemCommand
{
    public function __construct(
        public ContractId $contractId,
        public CommercialItemType $itemType,
        public string $itemId,
        public string $allocatedAmount,
        public ?string $actorId = null,
    ) {}
}
