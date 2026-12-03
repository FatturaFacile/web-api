<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;

/**
 * Preview (or compute for a document line) the pro rata temporis split of an amount across the rate changes of a VAT code inside a service period.
 */
final readonly class CalculateProRataRateSplitCommand
{
    public function __construct(
        public string $vatCode,
        public CarbonImmutable $periodStart,
        public CarbonImmutable $periodEnd,
        public string $netAmount,
        public string $currency,
        public AllocationMethod $method = AllocationMethod::DayCount,
        public string $locale = 'en',
    ) {}
}
