<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Domain\Contracts\FirmOrderPort;
use Modules\MasterProductionSchedule\Domain\Contracts\ForecastPort;
use Modules\MasterProductionSchedule\Domain\Contracts\SalesQuotaPort;
use Modules\MasterProductionSchedule\Domain\Contracts\StockPositionPort;
use Modules\MasterProductionSchedule\Domain\Enums\ForecastSource;
use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;

/**
 * Pulls the demand into the buckets of a horizon: the statistical forecast (Mod 094) or the sales quotas (Mod 035), and the
 * open quantity of the confirmed sales orders (Mod 037). The firm orders are refreshed in every bucket, so the ATP stays true
 * inside the frozen fence; the forecast is refreshed only in buckets that are not frozen and whose forecast the planner did not
 * edit by hand. Receipts are never touched here.
 */
final class MpsDemandImporter
{
    public function __construct(
        private readonly MpsBucketBuilder $builder,
        private readonly ForecastPort $forecasts,
        private readonly SalesQuotaPort $quotas,
        private readonly FirmOrderPort $orders,
        private readonly StockPositionPort $stock,
    ) {}

    /**
     * @return array{schedules: int, forecast_buckets: int, order_buckets: int, skipped_frozen_buckets: int, quota_fallback_buckets: int}
     */
    public function import(MpsPlanningHorizon $horizon, ForecastSource $source, bool $syncOnHand): array
    {
        return DB::transaction(function () use ($horizon, $source, $syncOnHand): array {
            $tenantId = (string) $horizon->tenant_id;
            $periods = $this->builder->periods($horizon);
            $summary = ['schedules' => 0, 'forecast_buckets' => 0, 'order_buckets' => 0, 'skipped_frozen_buckets' => 0, 'quota_fallback_buckets' => 0];

            foreach (MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)->get() as $schedule) {
                $summary['schedules']++;
                $buckets = $this->builder->sync($schedule, $horizon);
                $item = $schedule->itemRef();

                $ai = $source === ForecastSource::SalesQuota ? [] : $this->forecasts->forecastByBucket($tenantId, $item, $periods);
                $quota = $source === ForecastSource::AiForecast ? [] : $this->quotas->demandByBucket($tenantId, $item, (float) $schedule->sales_quota_share_pct, $periods);
                $firm = $this->orders->firmOrdersByBucket($tenantId, $item, $periods);

                foreach ($buckets as $bucket) {
                    $index = $bucket->bucket_index;
                    $changes = ['firm_sales_order_qty' => $firm[$index] ?? 0.0];
                    $summary['order_buckets'] += isset($firm[$index]) ? 1 : 0;

                    $editable = ! $bucket->forecast_is_manual && $bucket->time_fence_zone !== TimeFenceZone::Frozen;
                    if ($editable) {
                        $fromAi = $ai[$index] ?? null;
                        $fromQuota = $quota[$index] ?? null;
                        $changes['forecast_demand_qty'] = $fromAi ?? $fromQuota ?? 0.0;
                        $summary['forecast_buckets'] += ($fromAi ?? $fromQuota) !== null ? 1 : 0;
                        $summary['quota_fallback_buckets'] += ($fromAi === null && $fromQuota !== null) ? 1 : 0;
                    } elseif (! $bucket->forecast_is_manual) {
                        $summary['skipped_frozen_buckets']++;
                    }
                    $bucket->forceFill($changes)->save();
                }

                if ($syncOnHand) {
                    $schedule->forceFill(['initial_on_hand_qty' => $this->stock->onHand($tenantId, $schedule->mfg_item_id, $schedule->warehouse_id)])->save();
                }
            }

            $horizon->forceFill(['last_import_at' => now()])->save();

            return $summary;
        });
    }
}
