<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\TariffScheme;

/**
 * A booked contribution entry as the declarations read it.
 */
final readonly class ContributionFact
{
    public function __construct(
        public TariffScheme $scheme,
        public string $tariffCode,
        public ?string $material,
        public string $weightKg,
        public string $units,
        public string $grossAmount,
        public string $exemptAmount,
        public string $netAmount,
        public string $exemptWeightKg,
        public ?string $contactCountry,
        public ?string $conaiStatus,
        public string $currency,
    ) {}
}
