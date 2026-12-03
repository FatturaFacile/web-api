<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Contracts;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;
use Modules\InternationalTaxEngine\Domain\ValueObjects\VatCodeData;

/**
 * Read access of the domain to the time-versioned VAT codes and rate intervals (the application layer implements it over the database).
 */
interface VatRateCatalog
{
    public function codeByCode(string $code): ?VatCodeData;

    /**
     * The active code of a country and category; with several the lowest sort order.
     */
    public function codeFor(string $country, TaxCategory $category): ?VatCodeData;

    /**
     * The intervals of the code that overlap the period (inclusive), ordered by start date.
     *
     * @return list<RateInterval>
     */
    public function intervalsOverlapping(VatCodeData $code, CarbonImmutable $from, CarbonImmutable $to): array;

    public function intervalAt(VatCodeData $code, CarbonImmutable $date): ?RateInterval;
}
