<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use Modules\Manufacturing\Models\MfgProductionOrder;

/**
 * Posts what the machine reports onto the production order it runs (Mod 061): produced and scrapped quantities declared automatically, and the
 * energy cost allocated to the actual overhead of the order (Mod 148 full costing picks it up from there).
 */
final class WorkOrderTelemetryPosting
{
    /**
     * @return MfgProductionOrder|null the order, or null when it is not open any more (nothing is posted)
     */
    public function post(string $workOrderId, float $goodParts, float $scrapParts, float $energyCost): ?MfgProductionOrder
    {
        $order = MfgProductionOrder::query()->lockForUpdate()->find($workOrderId);

        if ($order === null || ! in_array($order->status, MfgProductionOrder::OpenStatuses, true)) {
            return null;
        }

        if ($goodParts <= 0 && $scrapParts <= 0 && $energyCost <= 0) {
            return $order;
        }

        $attributes = [
            'completed_quantity' => $this->add((string) $order->completed_quantity, $goodParts, 4),
            'scrapped_quantity' => $this->add((string) $order->scrapped_quantity, $scrapParts, 4),
        ];

        if ($energyCost > 0) {
            $attributes['actual_overhead_cost'] = $this->add((string) $order->actual_overhead_cost, $energyCost, 4);
            $attributes['actual_cost_total'] = $this->add((string) $order->actual_cost_total, $energyCost, 4);
        }

        if ($order->status === 'released') {
            $attributes['status'] = 'in_progress';
            $attributes['actual_start_date'] = $order->actual_start_date ?? now();
        }

        $order->forceFill($attributes)->save();

        return $order;
    }

    private function add(string $current, float $delta, int $scale): string
    {
        return number_format(round((float) $current + $delta, $scale), $scale, '.', '');
    }
}
