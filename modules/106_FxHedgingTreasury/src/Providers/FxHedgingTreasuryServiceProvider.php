<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\FxHedgingTreasury\Domain\Compliance\ChEstvSafeHarbourInterestFer27Strategy;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\ItOic32StrumentiFinanziariDerivatiStrategy;

/**
 * Mod 166 — securities, FX hedging (OIC 32 / Swiss GAAP FER 27) and group treasury: the FX exposure and hedge ratio matrix, FX forward / swap / collar
 * contracts with mark-to-market and allocation to invoices and orders, the securities portfolio, and group cash pooling with the ESTV safe harbour
 * validation, the Hamburg scalar ledger and the quarterly interest liquidation (Issue #412).
 */
final class FxHedgingTreasuryServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ChEstvSafeHarbourInterestFer27Strategy::class);
        $this->app->singleton(ItOic32StrumentiFinanziariDerivatiStrategy::class);
        $this->app->singleton(ComplianceStrategyResolver::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
