<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal;

use Modules\Fleet\Fiscal\Contracts\FleetFiscalAndFringeBenefitStrategyInterface;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;

/**
 * Picks the fiscal strategy of a jurisdiction.
 */
final readonly class FleetFiscalStrategyResolver
{
    public function __construct(private ItalyFleetFiscalStrategy $italy, private SwitzerlandFleetFiscalStrategy $switzerland) {}

    public function for(FiscalJurisdiction $jurisdiction): FleetFiscalAndFringeBenefitStrategyInterface
    {
        return match ($jurisdiction) {
            FiscalJurisdiction::Italy => $this->italy,
            FiscalJurisdiction::Switzerland => $this->switzerland,
        };
    }
}
