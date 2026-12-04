<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Providers;

use Illuminate\Contracts\Foundation\Application;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\WorkshopTireShop\Application\Services\TireShopDictionary;
use Modules\WorkshopTireShop\Console\RunCampaignsCommand;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\RegulatoryTariffRepository;
use Modules\WorkshopTireShop\Domain\Contracts\TireBinGateway;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderInvoiceGateway;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderStockGateway;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Strategies\ChMfkTypenscheinStrategy;
use Modules\WorkshopTireShop\Domain\Strategies\ItRevisionePfuStrategy;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Infrastructure\Channels\ChannelRegistry;
use Modules\WorkshopTireShop\Infrastructure\Gateways\InventoryBinGateway;
use Modules\WorkshopTireShop\Infrastructure\Gateways\InventoryWorkOrderStockGateway;
use Modules\WorkshopTireShop\Infrastructure\Gateways\InvoicingEngineGateway;
use Modules\WorkshopTireShop\Infrastructure\Gateways\WorkshopModuleBayGateway;
use Modules\WorkshopTireShop\Infrastructure\Persistence\EloquentTariffRepository;
use Modules\WorkshopTireShop\Infrastructure\Persistence\SystemClock;
use Modules\WorkshopTireShop\Models\BayProfile;
use Modules\WorkshopTireShop\Models\CampaignDispatch;
use Modules\WorkshopTireShop\Models\CampaignRun;
use Modules\WorkshopTireShop\Models\CampaignSetting;
use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;
use Modules\WorkshopTireShop\Models\StorageTariff;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\VehicleLookupCache;
use Modules\WorkshopTireShop\Models\WorkOrder;
use Modules\WorkshopTireShop\Models\WorkOrderLaborLine;
use Modules\WorkshopTireShop\Models\WorkOrderPartLine;
use Modules\WorkshopTireShop\Policies\WorkshopTireShopPolicy;

/**
 * Mod 124 — workshop and tire shop vertical (Switzerland and Italy): vehicle registry and digital service book, tire hotel with warehouse put-away, the
 * regulatory strategies (MFK / Typenschein / vRG, revisione / PFU), work orders on the bays of the workshop module with invoice conversion, the planner,
 * online booking with tire hotel readiness and the seasonal tire and inspection campaigns (Issue #370).
 */
final class WorkshopTireShopServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(Clock::class, SystemClock::class);
        $this->app->bind(RegulatoryTariffRepository::class, EloquentTariffRepository::class);
        $this->app->bind(TireBinGateway::class, InventoryBinGateway::class);
        $this->app->bind(WorkOrderStockGateway::class, InventoryWorkOrderStockGateway::class);
        $this->app->bind(WorkshopBayGateway::class, WorkshopModuleBayGateway::class);
        $this->app->bind(WorkOrderInvoiceGateway::class, InvoicingEngineGateway::class);
        $this->app->singleton(ChannelRegistry::class);
        $this->app->singleton(TireShopDictionary::class);

        $this->app->bind(RegulatoryStrategyResolver::class, function (Application $app): RegulatoryStrategyResolver {
            $clock = $app->make(Clock::class);
            $tariffs = $app->make(RegulatoryTariffRepository::class);
            $vat = fn (string $country): array => array_map('floatval', (array) config('workshop_tire_shop.vat.'.$country));

            return new RegulatoryStrategyResolver([
                new ChMfkTypenscheinStrategy($clock, $tariffs, (array) config('workshop_tire_shop.inspection.CH'), $vat('CH')),
                new ItRevisionePfuStrategy($clock, $tariffs, (array) config('workshop_tire_shop.inspection.IT'), $vat('IT')),
            ], CountryCode::tryFrom((string) config('workshop_tire_shop.default_country', 'CH')) ?? CountryCode::CH);
        });
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'workshop-tire-shop');

        foreach ([
            Vehicle::class, ServiceHistoryEntry::class, TireDeposit::class, StorageTariff::class, PfuBracketRow::class, ChDisposalTariffRow::class, BayProfile::class,
            WorkOrder::class, WorkOrderLaborLine::class, WorkOrderPartLine::class, CampaignSetting::class, CampaignRun::class, CampaignDispatch::class,
            VehicleLookupCache::class,
        ] as $model) {
            Gate::policy($model, WorkshopTireShopPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([RunCampaignsCommand::class]);
        }
    }
}
