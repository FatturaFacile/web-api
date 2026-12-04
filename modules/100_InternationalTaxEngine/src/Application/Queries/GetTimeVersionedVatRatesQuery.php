<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

/**
 * VAT codes with their rate history, filtered by jurisdiction (CH, IT, any ISO code or EU-27), category, a date (the rate valid on it) and a search text.
 */
final readonly class GetTimeVersionedVatRatesQuery
{
    public function __construct(
        public ?string $country = null,
        public ?string $category = null,
        public ?string $onDate = null,
        public ?string $search = null,
        public string $locale = 'en',
    ) {}
}
