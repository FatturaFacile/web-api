<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;

/**
 * Packages and weight of one packaging level for a quantity of product.
 */
final readonly class LevelWeight
{
    public function __construct(
        public PackagingLevel $level,
        public PackagingMaterial $material,
        public string $packages,
        public string $weightKg,
        public PackagingLevelSpec $spec,
    ) {}
}
