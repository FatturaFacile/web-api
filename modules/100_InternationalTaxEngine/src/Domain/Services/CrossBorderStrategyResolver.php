<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Services;

use Modules\InternationalTaxEngine\Domain\Contracts\ICrossBorderTaxEngineStrategy;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;

/**
 * Picks the national strategy for a matched rule: the first one, in registration order, that supports the case. The Swiss strategy is registered first
 * (it owns the Swiss sellers and the mail-order regime); the Italian / EU strategy takes everything else.
 */
final class CrossBorderStrategyResolver
{
    /**
     * @param  list<ICrossBorderTaxEngineStrategy>  $strategies
     */
    public function __construct(private readonly array $strategies) {}

    public function for(TaxDeterminationInput $input, RuleMatch $match): ICrossBorderTaxEngineStrategy
    {
        foreach ($this->strategies as $strategy) {
            if ($strategy->supports($input, $match)) {
                return $strategy;
            }
        }

        throw TaxEngineException::because('no_strategy', ['seller' => $input->sellerCountry]);
    }
}
