<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Events;

/**
 * A B2B order was taken at a showroom or trade fair.
 */
final readonly class TradeOrderSubmitted
{
    public function __construct(
        public string $orderId,
        public string $reference,
        public int $quantity,
    ) {}
}
