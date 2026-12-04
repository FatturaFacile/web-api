<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\MultiEchelonInventory\Console\OptimizeMultiEchelonInventoryCommand;

/**
 * Mod 235 — multi-echelon inventory optimization (Issue #481): ABC x XYZ matrix, dynamic safety stock, seasonal indices, transfer vs. buy balancing
 * between warehouses, working capital and the service level what-if. The writes are guarded by the inventory module's `inventory.manage` gate.
 */
final class MultiEchelonInventoryServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        if ($this->app->runningInConsole()) {
            $this->commands([OptimizeMultiEchelonInventoryCommand::class]);
        }
    }
}
