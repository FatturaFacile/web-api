<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Compliance;

use Modules\MultiBranch\Domain\Enums\FiscalJurisdiction;

/** Selects the compliance strategy from the fiscal jurisdiction of the tenant (CH / LI → Swiss, everything else → Italian). */
final class ComplianceStrategyResolver
{
    /**
     * @param  array<string, IMultiBranchComplianceStrategy>  $strategies  Keyed by the value of the jurisdiction.
     */
    public function __construct(private readonly array $strategies) {}

    public static function default(): self
    {
        return new self([
            FiscalJurisdiction::It->value => new ItUnitaLocaleReaSezionaliArt36Strategy,
            FiscalJurisdiction::Ch->value => new ChSuccursaleBurReeZefixStrategy,
        ]);
    }

    public function for(FiscalJurisdiction $jurisdiction): IMultiBranchComplianceStrategy
    {
        return $this->strategies[$jurisdiction->value] ?? $this->strategies[FiscalJurisdiction::It->value];
    }

    public function forCountry(?string $country): IMultiBranchComplianceStrategy
    {
        return $this->for(FiscalJurisdiction::fromCountry($country));
    }
}
