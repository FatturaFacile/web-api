<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

/**
 * The ordered decision matrix with the rule names and explanations in the language of the request.
 */
final readonly class GetTaxDeterminationRulesQuery
{
    public function __construct(public string $locale = 'en', public bool $includeInactive = false) {}
}
