<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Seeder;
use Modules\Manufacturing\Models\MfgItem;
use Modules\MasterProductionSchedule\Application\Commands\ImportDemandForecastIntoMpsCommand;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsItemScheduleCommand;
use Modules\MasterProductionSchedule\Application\Commands\SaveMpsPlanningHorizonCommand;
use Modules\MasterProductionSchedule\Application\Handlers\ImportDemandForecastIntoMpsHandler;
use Modules\MasterProductionSchedule\Application\Handlers\SaveMpsItemScheduleHandler;
use Modules\MasterProductionSchedule\Application\Handlers\SaveMpsPlanningHorizonHandler;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\ForecastSource;
use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;

/**
 * Demo master schedule (Mod 062): a weekly horizon of 18 weeks with a one-week frozen and a two-week slushy fence over up to
 * three finished goods of each tenant, planned with the four lot sizing policies in turn and filled from the forecasts and
 * confirmed orders that exist. Tenants without finished goods are skipped; running it twice changes nothing.
 */
final class MpsDemoSeeder extends Seeder
{
    private const string HorizonCode = 'MPS-DEMO';

    public function run(): void
    {
        foreach (Tenant::all() as $tenant) {
            app(TenantContext::class)->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (MpsPlanningHorizon::query()->where('tenant_id', $tenant->id)->where('code', self::HorizonCode)->exists()) {
            return;
        }

        $items = MfgItem::query()->where('tenant_id', $tenant->id)->where('item_type', 'finished_good')->orderBy('item_code')->limit(3)->get();
        if ($items->isEmpty()) {
            return;
        }

        $anchor = CarbonImmutable::now()->startOfWeek();
        $horizon = app(SaveMpsPlanningHorizonHandler::class)->handle(new SaveMpsPlanningHorizonCommand(
            tenantId: (string) $tenant->id,
            id: null,
            code: self::HorizonCode,
            name: 'Demo master production schedule',
            isActive: true,
            horizonStart: $anchor->toDateString(),
            horizonEnd: $anchor->addWeeks(18)->subDay()->toDateString(),
            anchorDate: $anchor->toDateString(),
            granularity: BucketGranularity::Weekly,
            frozenDays: 7,
            slushyDays: 14,
            liquidDays: 105,
            rule: NetDemandConsumptionRule::BackwardForwardForecastConsumption,
            backwardBuckets: 1,
            forwardBuckets: 1,
            workingCalendarId: null,
        ));

        $policies = [LotSizingPolicy::LotForLot, LotSizingPolicy::FixedOrderQty, LotSizingPolicy::EconomicOrderQty, LotSizingPolicy::PeriodOrderQty];
        foreach ($items->values() as $index => $item) {
            $policy = $policies[$index % count($policies)];
            app(SaveMpsItemScheduleHandler::class)->handle(new SaveMpsItemScheduleCommand(
                tenantId: (string) $tenant->id,
                horizonId: (string) $horizon->id,
                id: null,
                mfgItemId: (string) $item->id,
                warehouseId: $item->default_warehouse_id,
                policy: $policy,
                fixedOrderQty: 50.0,
                eoqQty: 80.0,
                periodOrderBuckets: 3,
                minimumOrderQty: 10.0,
                orderMultipleQty: 5.0,
                leadTimeDays: max(1, (int) $item->lead_time_days),
                safetyStockQty: (float) $item->safety_stock,
                initialOnHandQty: null,
                rule: null,
                salesQuotaSharePct: 0.0,
            ));
        }

        app(ImportDemandForecastIntoMpsHandler::class)->handle(new ImportDemandForecastIntoMpsCommand((string) $tenant->id, (string) $horizon->id, ForecastSource::Auto));
    }
}
