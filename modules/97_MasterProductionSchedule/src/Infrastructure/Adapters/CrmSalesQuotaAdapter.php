<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\MasterProductionSchedule\Domain\Contracts\SalesQuotaPort;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Turns the sales quotas of the CRM (Mod 035, `crm_sales_quotas`, a value per salesperson and period) into units of one item:
 * the quotas of the tenant overlapping a bucket are spread by calendar days, multiplied by the share of the item and divided
 * by its unit value (export price, else standard cost). An item without share or unit value gets no quota demand.
 */
final class CrmSalesQuotaAdapter implements SalesQuotaPort
{
    public function demandByBucket(string $tenantId, ItemRef $item, float $sharePct, array $periods): array
    {
        if ($periods === [] || $sharePct <= 0.0 || ! Schema::hasTable('crm_sales_quotas')) {
            return [];
        }

        $unitValue = $this->unitValue($tenantId, $item->mfgItemId);
        if ($unitValue <= 0.0) {
            return [];
        }

        $from = $periods[0]->start;
        $to = $periods[array_key_last($periods)]->end;
        $quotas = DB::table('crm_sales_quotas')
            ->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->whereDate('period_end', '>=', $from->toDateString())
            ->whereDate('period_start', '<=', $to->toDateString())
            ->get(['period_start', 'period_end', 'target_amount']);

        $result = [];
        foreach ($quotas as $quota) {
            $start = CarbonImmutable::parse((string) $quota->period_start)->startOfDay();
            $end = CarbonImmutable::parse((string) $quota->period_end)->startOfDay();
            $length = max(1, (int) $start->diffInDays($end) + 1);
            foreach ($periods as $period) {
                $overlap = $period->overlapDays($start, $end);
                if ($overlap > 0) {
                    $value = (float) $quota->target_amount * $overlap / $length * $sharePct / 100;
                    $result[$period->index] = ($result[$period->index] ?? 0.0) + $value / $unitValue;
                }
            }
        }

        return array_map(static fn (float $value): float => round($value, 4), $result);
    }

    private function unitValue(string $tenantId, string $mfgItemId): float
    {
        $item = DB::table('mfg_items')->where('tenant_id', $tenantId)->where('id', $mfgItemId)->first(['exw_price', 'standard_cost']);
        if ($item === null) {
            return 0.0;
        }

        return (float) $item->exw_price > 0 ? (float) $item->exw_price : (float) $item->standard_cost;
    }
}
