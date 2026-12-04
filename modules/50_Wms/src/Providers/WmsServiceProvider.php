<?php

declare(strict_types=1);

namespace Modules\Wms\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\Wms\Contracts\TransferScanGateway;
use Modules\Wms\Contracts\WmsOperationsFeed;
use Modules\Wms\Contracts\WmsStockGateway;
use Modules\Wms\Enterprise\Models\WmsCarrierManifest;
use Modules\Wms\Enterprise\Models\WmsCarrierService;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveRule;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Models\WmsCartonType;
use Modules\Wms\Models\WmsCrossDockLine;
use Modules\Wms\Models\WmsCrossDockOrder;
use Modules\Wms\Models\WmsDockAppointment;
use Modules\Wms\Models\WmsDockDoor;
use Modules\Wms\Models\WmsItemLogisticsProfile;
use Modules\Wms\Models\WmsPalletBuild;
use Modules\Wms\Models\WmsSlottingRecommendation;
use Modules\Wms\Models\WmsSlottingRule;
use Modules\Wms\Models\WmsTask;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Models\WmsWave;
use Modules\Wms\Models\WmsWaveRule;
use Modules\Wms\Picking\Contracts\PickingShipmentGateway;
use Modules\Wms\Picking\Contracts\PickingStockGateway;
use Modules\Wms\Picking\Services\DeliveryNotePickingShipmentGateway;
use Modules\Wms\Picking\Services\InventoryPickingStockGateway;
use Modules\Wms\Policies\WmsPolicy;
use Modules\Wms\Scanning\Models\WmsScanEvent;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScannerProfile;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;
use Modules\Wms\Scanning\Models\WmsScanSyncSetting;
use Modules\Wms\Services\DatabaseWmsOperationsFeed;
use Modules\Wms\Services\InventoryTransferScanGateway;
use Modules\Wms\Services\InventoryWmsStockGateway;

/**
 * Registers the routes and the policy of the Warehouse management (WMS) module.
 */
final class WmsServiceProvider extends ServiceProvider
{
    /**
     * Binds the stock gateway to the inventory module.
     */
    public function register(): void
    {
        $this->mergeConfigFrom(__DIR__.'/../../config/vlm.php', 'wms_vlm');
        $this->app->bind(WmsStockGateway::class, InventoryWmsStockGateway::class);
        $this->app->bind(TransferScanGateway::class, InventoryTransferScanGateway::class);
        $this->app->bind(PickingStockGateway::class, InventoryPickingStockGateway::class);
        $this->app->bind(PickingShipmentGateway::class, DeliveryNotePickingShipmentGateway::class);
        $this->app->bind(WmsOperationsFeed::class, DatabaseWmsOperationsFeed::class);
    }

    /**
     * Bootstrap the module.
     */
    public function boot(): void
    {
        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
            $this->loadRoutesFrom(__DIR__.'/../../routes/picking.php');
            $this->loadRoutesFrom(__DIR__.'/../../routes/enterprise.php');
            $this->loadRoutesFrom(__DIR__.'/../../routes/scanning.php');
            $this->loadRoutesFrom(__DIR__.'/../../routes/logistics.php');
            $this->loadRoutesFrom(__DIR__.'/../../routes/vlm.php');
        });

        foreach ([
            WmsDockDoor::class,
            WmsWaveRule::class,
            WmsWave::class,
            WmsTask::class,
            WmsSlottingRule::class,
            WmsSlottingRecommendation::class,
            WmsCrossDockOrder::class,
            WmsCrossDockLine::class,
            WmsDockAppointment::class,
            PickingWaveRule::class,
            PickingWave::class,
            PickingTask::class,
            PickingTaskLine::class,
            PickingCart::class,
            PackingStation::class,
            PackingSession::class,
            ShipmentParcel::class,
            WmsLoadUnit::class,
            WmsCarrierService::class,
            WmsShipment::class,
            WmsCarrierManifest::class,
            WmsScannerDevice::class,
            WmsScannerProfile::class,
            WmsScanEvent::class,
            WmsScanSyncLog::class,
            WmsScanSyncSetting::class,
            WmsVlmDevice::class,
            WmsVlmRequest::class,
            WmsCartonType::class,
            WmsItemLogisticsProfile::class,
            WmsPalletBuild::class,
        ] as $model) {
            Gate::policy($model, WmsPolicy::class);
        }
    }
}
