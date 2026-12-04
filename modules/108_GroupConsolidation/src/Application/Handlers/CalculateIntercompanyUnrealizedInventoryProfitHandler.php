<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Handlers;

use Modules\GroupConsolidation\Application\Queries\CalculateIntercompanyUnrealizedInventoryProfitQuery;
use Modules\GroupConsolidation\Application\Services\InputMaintenanceService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Runs the unrealized profit calculation of the lots and joins the result to the lot rows, so that the screen shows margin, profit and deferred tax per lot.
 */
final readonly class CalculateIntercompanyUnrealizedInventoryProfitHandler
{
    public function __construct(private PerimeterGuard $guard, private InputMaintenanceService $inputs) {}

    /**
     * @return array{items: list<array<string, mixed>>, totals: array<string, string>}
     */
    public function handle(CalculateIntercompanyUnrealizedInventoryProfitQuery $query): array
    {
        $perimeter = $this->guard->find($query->perimeterId);
        $result = $this->inputs->calculate($perimeter);

        $lots = ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->get()->keyBy(fn (ConsInventoryProfitElimination $lot): string => (string) $lot->id);
        $names = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->pluck('name', 'id');

        $items = [];

        foreach ($result['items'] as $item) {
            $lot = $lots[$item['id']] ?? null;

            if ($lot === null) {
                continue;
            }

            $items[] = [
                'id' => $item['id'],
                'kind' => $lot->kind->value,
                'source' => $lot->source->value,
                'seller_node_id' => (string) $lot->seller_node_id,
                'buyer_node_id' => (string) $lot->buyer_node_id,
                'seller_name' => $names[(string) $lot->seller_node_id] ?? null,
                'buyer_name' => $names[(string) $lot->buyer_node_id] ?? null,
                'item_reference' => $lot->item_reference,
                'lot_reference' => $lot->lot_reference,
                'remaining_value' => (string) $lot->remaining_value,
                'seller_margin_pct' => $item['margin_pct'],
                'upi_amount' => $item['upi_amount'],
                'depreciation_adjustment' => $item['depreciation_adjustment'],
                'net_unrealized' => $item['net_unrealized'],
                'dta_amount' => $item['dta_amount'],
                'factor' => $item['factor'],
            ];
        }

        return ['items' => $items, 'totals' => $result['totals']];
    }
}
