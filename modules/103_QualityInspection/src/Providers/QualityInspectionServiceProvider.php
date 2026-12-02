<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Inventory\Contracts\ShipmentReleaseGuard;
use Modules\Manufacturing\Events\OperationConfirmedEvent;
use Modules\Manufacturing\Events\ProductionOrderCompletedEvent;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Listeners\OpenInboundInspectionsListener;
use Modules\QualityInspection\Listeners\OpenProductionInspectionsListener;
use Modules\QualityInspection\Models\QiCertificate;
use Modules\QualityInspection\Models\QiControlPlan;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiNcr;
use Modules\QualityInspection\Policies\QualityInspectionPolicy;
use Modules\QualityInspection\Services\CopqService;
use Modules\QualityInspection\Services\LaravelErpGateway;
use Modules\QualityInspection\Services\PreShipmentReleaseGuard;
use Modules\QualityInspection\Services\QiDictionary;
use Modules\QualityInspection\Services\SpcService;

/**
 * Mod 066 — quality control plans, inspection executions with tolerance checks, non-conformance reports with disposition and cost of poor
 * quality, 8D / CAPA investigations, SPC capability and EN 10204 certificates (Issue #200). It is wired into goods receipt (Mod 047),
 * production (Mod 064) and shipping (Mod 056) through domain events and the shipment release guard.
 */
final class QualityInspectionServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ErpGateway::class, LaravelErpGateway::class);
        $this->app->singleton(QiDictionary::class);
        $this->app->singleton(SpcService::class);
        $this->app->singleton(CopqService::class);
        $this->app->singleton(PreShipmentReleaseGuard::class);
        $this->app->tag([PreShipmentReleaseGuard::class], ShipmentReleaseGuard::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'quality-inspection');

        foreach ([QiControlPlan::class, QiInspection::class, QiNcr::class, QiEightD::class, QiCertificate::class] as $model) {
            Gate::policy($model, QualityInspectionPolicy::class);
        }

        Event::listen(GoodsReceivedEvent::class, [OpenInboundInspectionsListener::class, 'handle']);
        Event::listen(OperationConfirmedEvent::class, [OpenProductionInspectionsListener::class, 'onOperationConfirmed']);
        Event::listen(ProductionOrderCompletedEvent::class, [OpenProductionInspectionsListener::class, 'onOrderCompleted']);
    }
}
