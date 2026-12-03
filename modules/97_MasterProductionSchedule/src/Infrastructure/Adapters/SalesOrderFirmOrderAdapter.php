<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\MasterProductionSchedule\Domain\Contracts\FirmOrderPort;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Open lines of the confirmed customer sales orders (Mod 037: `confirmed` and `in_production`), bucketed by the delivery date
 * of the order (due date, else order date). A line due before the first bucket is past due and counts in the first bucket.
 */
final class SalesOrderFirmOrderAdapter implements FirmOrderPort
{
    private const array OpenStatuses = ['confirmed', 'in_production'];

    public function firmOrdersByBucket(string $tenantId, ItemRef $item, array $periods): array
    {
        if ($periods === [] || $item->productId === null) {
            return [];
        }

        $first = $periods[0]->start;
        $last = $periods[array_key_last($periods)]->end;
        $lines = DB::table('sales_order_items as l')
            ->join('sales_orders as o', 'o.id', '=', 'l.sales_order_id')
            ->where('o.tenant_id', $tenantId)->whereNull('o.deleted_at')->whereNull('l.deleted_at')
            ->whereIn('o.status', self::OpenStatuses)
            ->where('l.product_id', $item->productId)
            ->get(['l.quantity', 'l.quantity_delivered', 'o.due_date', 'o.date']);

        $result = [];
        foreach ($lines as $line) {
            $open = (float) $line->quantity - (float) ($line->quantity_delivered ?? 0);
            if ($open <= 0.0) {
                continue;
            }
            $date = CarbonImmutable::parse((string) ($line->due_date ?? $line->date))->startOfDay();
            if ($date > $last) {
                continue;
            }
            $date = $date->max($first);
            foreach ($periods as $period) {
                if ($date >= $period->start && $date <= $period->end) {
                    $result[$period->index] = ($result[$period->index] ?? 0.0) + $open;
                    break;
                }
            }
        }

        return array_map(static fn (float $value): float => round($value, 4), $result);
    }
}
