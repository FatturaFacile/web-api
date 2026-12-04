<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Contracts;

/**
 * What the supplier catalogue needs from the customs rules of the company: whether a free trade agreement covers the trade
 * between the origin country of an article and the country of the company (the agreement master data of the customs module).
 */
interface PreferentialOriginPolicy
{
    /**
     * The agreement that covers the two countries, or null when there is none.
     *
     * @return array{code: string, supports_rex: bool, supports_approved_exporter: bool}|null
     */
    public function agreementBetween(string $originCountry, string $destinationCountry, ?string $preferredCode = null): ?array;
}
