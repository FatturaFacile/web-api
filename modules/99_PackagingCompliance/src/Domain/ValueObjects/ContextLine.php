<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

/**
 * A document line with the packaging profile of its product.
 */
final readonly class ContextLine
{
    public function __construct(
        public string $productId,
        public string $quantity,
        public string $taxRate,
        public PackagingProfile $profile,
    ) {}
}
