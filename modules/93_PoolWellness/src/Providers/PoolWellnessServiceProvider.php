<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PoolWellness\Application\Contracts\VanStockGateway;
use Modules\PoolWellness\Application\Services\InventoryVanStockGateway;
use Modules\PoolWellness\Domain\Services\ComplianceEvaluator;
use Modules\PoolWellness\Domain\Services\DosingCalculator;
use Modules\PoolWellness\Domain\Services\LangelierSaturationCalculator;
use Modules\PoolWellness\Domain\Services\PhotometerPayloadParser;
use Modules\PoolWellness\Domain\Services\TdsEstimator;
use Modules\PoolWellness\Models\ChemicalDosingRule;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\RegisterEntry;
use Modules\PoolWellness\Models\SeasonalContract;
use Modules\PoolWellness\Models\ServiceVisit;
use Modules\PoolWellness\Models\ServiceVisitConsumable;
use Modules\PoolWellness\Models\TechnicalRoomAsset;
use Modules\PoolWellness\Models\WaterChemistryLog;
use Modules\PoolWellness\Policies\PoolWellnessPolicy;

/**
 * Mod 362 — swimming pools, wellness centers and water treatment: technical registry, Langelier index and normative evaluation (UNI 10637 / SIA 385/9),
 * exact chemical dosing on the volume, seasonal contracts, mass opening / winterizing campaigns and weekly rounds, visit execution with van stock
 * deduction and billable lines, and the sanitary self-control register (Issue #608).
 */
final class PoolWellnessServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(LangelierSaturationCalculator::class, static fn (): LangelierSaturationCalculator => new LangelierSaturationCalculator(
            (float) config('pool_wellness.lsi.corrosive_below'),
            (float) config('pool_wellness.lsi.scale_forming_above'),
        ));
        $this->app->singleton(TdsEstimator::class, static fn (): TdsEstimator => new TdsEstimator((array) config('pool_wellness.lsi.tds_estimation')));
        $this->app->singleton(ComplianceEvaluator::class, static fn (): ComplianceEvaluator => new ComplianceEvaluator((float) config('pool_wellness.breakpoint_factor')));
        $this->app->singleton(DosingCalculator::class, static fn (): DosingCalculator => new DosingCalculator(
            (float) config('pool_wellness.breakpoint_factor'),
            (float) config('pool_wellness.dosing.reference_alkalinity'),
            (float) config('pool_wellness.dosing.buffer_min_factor'),
            (float) config('pool_wellness.dosing.buffer_max_factor'),
        ));
        $this->app->singleton(PhotometerPayloadParser::class, static fn (): PhotometerPayloadParser => new PhotometerPayloadParser((array) config('pool_wellness.ingestion.aliases')));
        $this->app->bind(VanStockGateway::class, InventoryVanStockGateway::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            Installation::class, TechnicalRoomAsset::class, SeasonalContract::class, ChemicalDosingRule::class, ServiceVisit::class,
            ServiceVisitConsumable::class, WaterChemistryLog::class, RegisterEntry::class,
        ] as $model) {
            Gate::policy($model, PoolWellnessPolicy::class);
        }
    }
}
