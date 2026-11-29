<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\CuttingOptimizer\Models\DemandItem;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;
use Modules\CuttingOptimizer\Policies\CuttingPolicy;

/**
 * Mod 359 — 1D / 2D cutting stock and nesting optimizer: bar, guillotine and true-shape solvers with remnant-first allocation, WMS reusable
 * remnants, step by step cut execution and the CNC / shop-floor exports (Issue #605).
 */
final class CuttingOptimizerServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'cutting-optimizer');

        foreach ([OptimizationJob::class, DemandItem::class, Pattern::class, Placement::class, RemnantLot::class, StockProfile::class] as $model) {
            Gate::policy($model, CuttingPolicy::class);
        }
    }
}
