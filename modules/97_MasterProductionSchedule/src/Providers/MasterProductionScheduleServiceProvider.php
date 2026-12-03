<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Providers;

use Illuminate\Support\ServiceProvider;
use Modules\MasterProductionSchedule\Domain\Contracts\CapacityPort;
use Modules\MasterProductionSchedule\Domain\Contracts\FirmOrderPort;
use Modules\MasterProductionSchedule\Domain\Contracts\ForecastPort;
use Modules\MasterProductionSchedule\Domain\Contracts\SalesQuotaPort;
use Modules\MasterProductionSchedule\Domain\Contracts\StockPositionPort;
use Modules\MasterProductionSchedule\Domain\Contracts\WorkingCalendarPort;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\AiForecastAdapter;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\CrmSalesQuotaAdapter;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\InventoryStockAdapter;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\ManufacturingCalendarAdapter;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\ManufacturingCapacityAdapter;
use Modules\MasterProductionSchedule\Infrastructure\Adapters\SalesOrderFirmOrderAdapter;

/**
 * Master Production Schedule (Mod 062): binds the ports towards the upstream modules (AI forecast Mod 094, CRM quotas Mod 035,
 * sales orders Mod 037, inventory Mod 051, working calendars and capacity Mod 061/074) and loads the routes. The release to
 * MRP I & II (Mod 063) needs no port: it writes `mps_lines`, which the MRP master schedule gateway reads.
 */
final class MasterProductionScheduleServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(ForecastPort::class, AiForecastAdapter::class);
        $this->app->bind(SalesQuotaPort::class, CrmSalesQuotaAdapter::class);
        $this->app->bind(FirmOrderPort::class, SalesOrderFirmOrderAdapter::class);
        $this->app->bind(StockPositionPort::class, InventoryStockAdapter::class);
        $this->app->bind(WorkingCalendarPort::class, ManufacturingCalendarAdapter::class);
        $this->app->bind(CapacityPort::class, ManufacturingCapacityAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
