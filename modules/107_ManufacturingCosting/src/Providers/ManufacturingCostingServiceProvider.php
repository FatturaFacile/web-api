<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Manufacturing\Events\MaterialConsumedEvent;
use Modules\Manufacturing\Events\OperationConfirmedEvent;
use Modules\Manufacturing\Events\SubcontractOrderReceivedEvent;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\ManufacturingCosting\Listeners\PostProductionEventsToCostLedgerListener;
use Modules\ManufacturingCosting\Models\CoProductCostAllocationRule;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;
use Modules\ManufacturingCosting\Models\StandardCostRollupNode;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;
use Modules\ManufacturingCosting\Policies\ManufacturingCostingPolicy;

/**
 * Mod 067 — manufacturing costing: versioned multi-level standard cost rollups, the real-time WIP cost ledger of every production order fed by the
 * production events of Mod 064 / Mod 065, the settlement and closing of the order costing under actual or standard cost valuation, the variance
 * decomposition and the statutory WIP valuation (OIC 13 / art. 92 TUIR, art. 960c CO / Swiss GAAP FER 17) (Issue #344).
 */
final class ManufacturingCostingServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([StandardCostRollupVersion::class, StandardCostItemBreakdown::class, StandardCostRollupNode::class, ProductionOrderCostLedger::class, ProductionCostLedgerEntry::class, ProductionCostVarianceBreakdown::class, CoProductCostAllocationRule::class] as $model) {
            Gate::policy($model, ManufacturingCostingPolicy::class);
        }

        // The order itself is authorised by its own policy; the settlement ability is checked on the cost ledger of the order, so the gate is declared here.
        Gate::define('manufacturing-costing.settle', static fn ($user, MfgProductionOrder $order): bool => app(ManufacturingCostingPolicy::class)->settle($user, $order));

        Event::listen(MaterialConsumedEvent::class, [PostProductionEventsToCostLedgerListener::class, 'handleMaterialConsumed']);
        Event::listen(OperationConfirmedEvent::class, [PostProductionEventsToCostLedgerListener::class, 'handleOperationConfirmed']);
        Event::listen(SubcontractOrderReceivedEvent::class, [PostProductionEventsToCostLedgerListener::class, 'handleSubcontractReceived']);
    }
}
