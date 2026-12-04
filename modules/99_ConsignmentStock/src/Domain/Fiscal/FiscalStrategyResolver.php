<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Fiscal;

use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;

/** Picks the fiscal strategy from the jurisdiction of the agreement, and proposes the jurisdiction from the country of the company. */
final class FiscalStrategyResolver
{
    /** @var array<string, ConsignmentStockFiscalStrategy> */
    private array $strategies = [];

    /**
     * @param  list<ConsignmentStockFiscalStrategy>  $strategies
     */
    public function __construct(array $strategies)
    {
        foreach ($strategies as $strategy) {
            $this->strategies[$strategy->jurisdiction()->value] = $strategy;
        }
    }

    public static function default(): self
    {
        return new self([new ItArt6Dpr633CallOffStockArt41BisStrategy, new ChKonsignationslagerZollMwStStrategy]);
    }

    public function for(FiscalJurisdiction $jurisdiction): ConsignmentStockFiscalStrategy
    {
        return $this->strategies[$jurisdiction->value];
    }

    /** A Swiss company follows the ESTV practice, every other company the Italian / EU rules. */
    public function jurisdictionFor(?string $companyCountry): FiscalJurisdiction
    {
        return strtoupper((string) $companyCountry) === 'CH' ? FiscalJurisdiction::Ch : FiscalJurisdiction::ItEu;
    }
}
