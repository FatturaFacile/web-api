<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Modules\Payroll\Exceptions\PayrollException;
use Modules\Payroll\Services\LegalParameterResolver;

/**
 * The frontier rules of a year from the legal parameters: `frontier_italy` is required, `frontier_tax_it` refines the
 * statutory defaults (franchigia, IRPEF brackets, thresholds, average CHF/EUR rate) when it exists.
 */
final class FrontierRulesResolver
{
    public function __construct(private readonly LegalParameterResolver $parameters) {}

    public function forYear(int $year): FrontierRules
    {
        $italy = $this->parameters->resolve('frontier_italy', $year);

        try {
            $tax = $this->parameters->resolve('frontier_tax_it', $year);
        } catch (PayrollException) {
            $tax = null;
        }

        return FrontierRules::fromSets($italy, $tax);
    }
}
