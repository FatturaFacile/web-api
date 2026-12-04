<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\ValueObjects;

use Modules\SupplierPortal\Enums\VendorRatingKpi;

/**
 * The outcome of one KPI calculator: a 0-100 value (null when the supplier has no data for it, so the KPI is left out and
 * the weights are renormalised) and the sample the value rests on.
 */
final readonly class KpiResult
{
    /**
     * @param  array<string, int|string|null>  $sample  counts and ratios behind the value (never personal data)
     */
    public function __construct(
        public VendorRatingKpi $kpi,
        public ?string $value,
        public array $sample = [],
    ) {}

    public function hasData(): bool
    {
        return $this->value !== null;
    }
}
