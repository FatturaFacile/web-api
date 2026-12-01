<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\MasterProductionSchedule\Domain\Contracts\ForecastPort;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Reads the SKU demand forecasts of the AI forecasting module (Mod 094, `sku_demand_forecasts`). A forecast period is spread
 * over the buckets it overlaps by calendar days; the forecasts of every warehouse count when the plan names none.
 */
final class AiForecastAdapter implements ForecastPort
{
    public function forecastByBucket(string $tenantId, ItemRef $item, array $periods): array
    {
        if ($periods === [] || $item->productId === null || ! Schema::hasTable('sku_demand_forecasts')) {
            return [];
        }

        $from = $periods[0]->start;
        $to = $periods[array_key_last($periods)]->end;
        $query = DB::table('sku_demand_forecasts')
            ->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->where('product_id', $item->productId)
            ->whereDate('forecast_period_end', '>=', $from->toDateString())
            ->whereDate('forecast_period_start', '<=', $to->toDateString());
        if ($item->warehouseId !== null) {
            $query->where('warehouse_id', $item->warehouseId);
        }

        $result = [];
        foreach ($query->get(['forecast_period_start', 'forecast_period_end', 'predicted_demand_qty']) as $row) {
            $start = CarbonImmutable::parse((string) $row->forecast_period_start)->startOfDay();
            $end = CarbonImmutable::parse((string) $row->forecast_period_end)->startOfDay();
            $length = max(1, (int) $start->diffInDays($end) + 1);
            foreach ($periods as $period) {
                $overlap = $period->overlapDays($start, $end);
                if ($overlap > 0) {
                    $result[$period->index] = ($result[$period->index] ?? 0.0) + (float) $row->predicted_demand_qty * $overlap / $length;
                }
            }
        }

        return array_map(static fn (float $value): float => round($value, 4), $result);
    }
}
