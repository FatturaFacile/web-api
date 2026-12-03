<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\ValueObjects;

/**
 * The open balance of one lot position as the FIFO allocator sees it: oldest delivery first, with the references that every invoice line must cite.
 */
final readonly class LotBalance
{
    public function __construct(
        public string $lotId,
        public string $productId,
        public string $deliveryDate,
        public float $remainingQty,
        public float $unitPrice,
        public float $taxRate,
        public ?string $ddtNumber,
        public ?string $ddtDate,
        public ?string $batchOrSerialNumber,
    ) {}
}
