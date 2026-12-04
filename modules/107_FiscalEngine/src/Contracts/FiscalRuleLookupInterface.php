<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Contracts;

use Carbon\CarbonInterface;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Looks up the effective-dated fiscal rule that applies on a supply date. A rule of the active company wins over the global one.
 */
interface FiscalRuleLookupInterface
{
    public function find(string $country, string $ruleType, string $code, CarbonInterface $on): ?FiscalRule;

    /**
     * Every rule of a type valid on the date, one per code (the company row replaces the global one).
     *
     * @return array<string, FiscalRule> keyed by code
     */
    public function forType(string $country, string $ruleType, CarbonInterface $on): array;
}
