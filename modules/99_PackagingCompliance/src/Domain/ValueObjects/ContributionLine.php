<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\TariffScheme;

/**
 * The contribution of one scheme and tariff code (at one VAT rate) on a document.
 */
final readonly class ContributionLine
{
    public function __construct(
        public TariffScheme $scheme,
        public string $tariffCode,
        public ?string $material,
        public string $taxRate,
        public string $weightKg,
        public string $units,
        public ?string $ratePerKg,
        public ?string $ratePerUnit,
        public string $grossAmount,
        public string $exemptAmount,
        public string $netAmount,
        public string $exemptWeightKg,
        public string $exemptionPercentage,
        public string $currency,
        public ?string $tariffId,
        public bool $isExport = false,
    ) {}

    /** The key that identifies the generated invoice line (replaced on a recalculation). */
    public function lineKey(): string
    {
        return 'CONTRIBUTION:'.$this->scheme->value.':'.$this->tariffCode.':'.$this->taxRate;
    }
}
