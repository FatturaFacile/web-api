<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;
use Modules\FxHedgingTreasury\Domain\ValueObjects\HoldingId;

/**
 * Records a movement of the securities ledger. Buy / sell carry quantity (nominal for bonds) and price; a coupon receipt the gross amount; a maturity
 * redemption the redemption price (par for percent-quoted classes); a year-end valuation the market price.
 */
final readonly class RecordSecurityTransactionCommand
{
    public function __construct(
        public HoldingId $holdingId,
        public SecurityTransactionType $type,
        public CarbonImmutable $tradeDate,
        public ?string $quantity = null,
        public ?string $price = null,
        public ?string $amount = null,
        public string $fees = '0',
        public string $accruedInterest = '0',
        public ?string $withholdingTax = null,
        public ?string $notes = null,
        public ?string $actorId = null,
    ) {}
}
