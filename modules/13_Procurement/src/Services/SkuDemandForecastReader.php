<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Procurement\Contracts\DemandForecastReaderInterface;
use Modules\Procurement\Support\Decimal;

/**
 * Adapter on the SKU demand forecasts (Mod 094): the forecast rows of the product behind the stock item. Returns null
 * when the forecasting tables or the item's forecast do not exist.
 */
final class SkuDemandForecastReader implements DemandForecastReaderInterface
{
    public function demandBetween(string $tenantId, string $stockItemId, ?string $warehouseId, CarbonInterface $from, CarbonInterface $to): ?string
    {
        if (! Schema::hasTable('sku_demand_forecasts')) {
            return null;
        }

        $productId = DB::table('stock_items')->where('id', $stockItemId)->where('tenant_id', $tenantId)->value('product_id');

        if ($productId === null) {
            return null;
        }

        $rows = DB::table('sku_demand_forecasts')
            ->where('tenant_id', $tenantId)
            ->where('product_id', $productId)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->whereNull('deleted_at')
            ->where('forecast_period_end', '>=', $from->toDateString())
            ->where('forecast_period_start', '<=', $to->toDateString())
            ->get(['forecast_period_start', 'forecast_period_end', 'predicted_demand_qty']);

        if ($rows->isEmpty()) {
            return null;
        }

        $total = '0';

        foreach ($rows as $row) {
            $start = max(strtotime(substr((string) $row->forecast_period_start, 0, 10)), strtotime($from->toDateString()));
            $end = min(strtotime(substr((string) $row->forecast_period_end, 0, 10)), strtotime($to->toDateString()));
            $periodDays = (int) round((strtotime(substr((string) $row->forecast_period_end, 0, 10)) - strtotime(substr((string) $row->forecast_period_start, 0, 10))) / 86400) + 1;
            $overlapDays = (int) round(($end - $start) / 86400) + 1;

            if ($overlapDays <= 0 || $periodDays <= 0) {
                continue;
            }

            $share = bcdiv((string) $overlapDays, (string) $periodDays, 8);
            $total = bcadd($total, bcmul(Decimal::of((string) $row->predicted_demand_qty, 4), $share, 8), 8);
        }

        return Decimal::of($total, 4);
    }
}
