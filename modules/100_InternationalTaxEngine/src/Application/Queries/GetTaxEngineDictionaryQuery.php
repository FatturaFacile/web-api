<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

/**
 * Every text, enumeration label, tooltip and explanation of the module in the language of the request, plus the catalogues of codes.
 */
final readonly class GetTaxEngineDictionaryQuery
{
    public function __construct(public string $locale = 'en') {}
}
