<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

/**
 * Breakdown line of a declaration by material / tariff code.
 */
final readonly class DeclarationLineData
{
    public function __construct(
        public string $tariffCode,
        public ?string $material,
        public string $totalWeightKg,
        public string $totalWeightTons,
        public string $totalUnits,
        public string $exemptWeightKg,
        public string $exemptAmount,
        public string $netWeightKg,
        public string $netUnits,
        public string $contributionAmount,
    ) {}
}
