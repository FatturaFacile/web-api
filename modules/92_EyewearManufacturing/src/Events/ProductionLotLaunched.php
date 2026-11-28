<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Events;

/**
 * A production lot was launched through the subcontracting chain.
 */
final readonly class ProductionLotLaunched
{
    public function __construct(
        public string $lotId,
        public string $reference,
        public int $quantity,
    ) {}
}
