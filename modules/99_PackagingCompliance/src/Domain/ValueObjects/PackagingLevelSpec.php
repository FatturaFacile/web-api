<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;

/**
 * One packaging level of a product: its material, how many lower level units it holds and the weight of one package.
 */
final readonly class PackagingLevelSpec
{
    public function __construct(
        public PackagingLevel $level,
        public PackagingMaterial $material,
        public int $unitsPerPackage,
        public string $unitWeightKg,
        public ?string $containerTypeId = null,
        public ?string $swicoSensCode = null,
        public ?string $inobatCategory = null,
        public ?string $vetroSwissCode = null,
        public ?string $batteryWeightKg = null,
        public ?int $unitsSubjectToVrg = null,
        public bool $conaiPaidUpstream = false,
    ) {}
}
