<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Providers;

use Illuminate\Support\ServiceProvider;

/**
 * Mod 148 — advanced industrial cost accounting: BAB cost center allocation (step-down and reciprocal), activity based costing, standard versus actual
 * variances and the OIC 13 / Swiss GAAP FER valuation of WIP and finished goods (Issue #394).
 */
final class IndustrialCostAccountingServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
