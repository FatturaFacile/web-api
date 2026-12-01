<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Strategies;

use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Strategies\ITaxPaymentComplianceStrategy;

/** Picks the strategy of a jurisdiction. */
final readonly class TaxPaymentStrategyResolver
{
    /**
     * @param  list<ITaxPaymentComplianceStrategy>  $strategies
     */
    public function __construct(private array $strategies) {}

    public function for(string $country): ITaxPaymentComplianceStrategy
    {
        foreach ($this->strategies as $strategy) {
            if ($strategy->country() === strtoupper($country)) {
                return $strategy;
            }
        }

        throw TaxPaymentRuleViolation::because('COUNTRY_UNSUPPORTED', ['country' => $country]);
    }
}
