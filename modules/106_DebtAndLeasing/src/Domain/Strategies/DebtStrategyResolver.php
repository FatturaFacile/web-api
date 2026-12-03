<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Strategies;

use Modules\DebtAndLeasing\Domain\Contracts\DebtAndLeasingAccountingStrategyInterface;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;

/**
 * Picks the jurisdiction strategy: by jurisdiction for loans, by accounting method for leases.
 */
final class DebtStrategyResolver
{
    public function forJurisdiction(Jurisdiction $jurisdiction): DebtAndLeasingAccountingStrategyInterface
    {
        return match ($jurisdiction) {
            Jurisdiction::CH => new ChSaronMortgageLeasingFerStrategy,
            Jurisdiction::IT => new ItOic12LeasingNotaIntegrativaStrategy,
        };
    }

    public function forLeasing(LeasingAccountingMethod $method): DebtAndLeasingAccountingStrategyInterface
    {
        return match ($method) {
            LeasingAccountingMethod::PATRIMONIAL_IFRS16_SWISS_GAAP => new ChSaronMortgageLeasingFerStrategy,
            LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12 => new ItOic12LeasingNotaIntegrativaStrategy,
        };
    }

    public function italian(): ItOic12LeasingNotaIntegrativaStrategy
    {
        return new ItOic12LeasingNotaIntegrativaStrategy;
    }
}
