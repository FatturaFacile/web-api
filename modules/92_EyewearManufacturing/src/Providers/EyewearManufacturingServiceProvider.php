<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\EyewearManufacturing\Models\BomRule;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use Modules\EyewearManufacturing\Models\ComplianceRecord;
use Modules\EyewearManufacturing\Models\PopDisplayRule;
use Modules\EyewearManufacturing\Models\ProductionLot;
use Modules\EyewearManufacturing\Models\SampleBag;
use Modules\EyewearManufacturing\Models\StageTransfer;
use Modules\EyewearManufacturing\Models\TradeOrder;
use Modules\EyewearManufacturing\Models\Variant;
use Modules\EyewearManufacturing\Policies\EyewearPolicy;

/**
 * Mod 378 — eyewear manufacturing, subcontracting, sample bags and UDI: collection models with the 4D variant matrix, the parametric bill
 * of materials, production lots through the chained subcontracting stages, agent sample bags, the B2B trade fair order grid and the EU MDR /
 * PPE compliance documents (Issue #624).
 */
final class EyewearManufacturingServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CollectionModel::class, Caliber::class, Colorway::class, Variant::class, BomRule::class, ProductionLot::class, StageTransfer::class, SampleBag::class, PopDisplayRule::class, TradeOrder::class, ComplianceRecord::class] as $model) {
            Gate::policy($model, EyewearPolicy::class);
        }
    }
}
