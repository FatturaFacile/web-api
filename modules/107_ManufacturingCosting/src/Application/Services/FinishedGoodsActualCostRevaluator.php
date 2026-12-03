<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Services;

use Modules\Inventory\Contracts\InventoryCostingServiceInterface;
use Modules\Inventory\Enums\ValuationMethod;
use Modules\Inventory\Models\InventoryCostLayer;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgMaterialMovement;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Services\ManufacturingStockService;
use Modules\Manufacturing\Support\Money;

/**
 * Moves the finished goods an order received at standard cost to the actual cost of the order: the difference left in WIP is added to the cost layers
 * (FIFO) the receipts created and to the weighted average cost (WAC) of the item, in proportion to what is still on hand. The share of the units
 * already issued from stock is returned as the remainder, which the settlement posts to the variance accounts.
 */
final readonly class FinishedGoodsActualCostRevaluator
{
    public function __construct(
        private ManufacturingStockService $stock,
        private InventoryCostingServiceInterface $costing,
    ) {}

    /**
     * @param  string  $residual  actual cost of the main product not yet capitalised (WIP left after the receipts)
     * @return array{capitalized: string, remainder: string, layers: int, method: string}
     */
    public function revalue(MfgProductionOrder $order, string $residual): array
    {
        $item = MfgItem::query()->findOrFail($order->mfg_item_id);
        $stockItem = $this->stock->stockItemFor($item);
        $method = $this->costing->resolveEffectiveMethod($stockItem);

        $movements = MfgMaterialMovement::query()->where('production_order_id', $order->id)->where('movement_type', MfgMaterialMovement::Receipt)->get();
        $received = $movements->reduce(static fn (string $sum, MfgMaterialMovement $movement): string => Money::add($sum, $movement->quantity), '0');
        if (! Money::isPositive($received) || Money::isZero($residual)) {
            return ['capitalized' => '0.0000', 'remainder' => Money::round($residual, 4), 'layers' => 0, 'method' => $method->value];
        }

        $layers = InventoryCostLayer::query()
            ->whereIn('source_movement_id', $movements->pluck('stock_movement_id')->filter()->all())
            ->lockForUpdate()
            ->get();
        $onHand = Money::of(StockQuant::query()->where('stock_item_id', $stockItem->id)->sum('quantity_on_hand'));
        $remaining = $layers->reduce(static fn (string $sum, InventoryCostLayer $layer): string => Money::add($sum, $layer->remaining_quantity), '0');

        $stillHeld = $layers->isNotEmpty() ? $remaining : Money::min($onHand, $received);
        $share = Money::min('1', Money::div($stillHeld, $received));
        $capitalized = Money::round(Money::mul($residual, $share), 4);

        $touched = 0;
        if ($layers->isNotEmpty() && Money::isPositive($remaining) && ! Money::isZero($capitalized)) {
            $uplift = Money::round(Money::div($capitalized, $remaining), 6);
            foreach ($layers as $layer) {
                if (! Money::isPositive($layer->remaining_quantity)) {
                    continue;
                }
                $layer->forceFill(['landed_cost_unit' => Money::round(Money::add($layer->landed_cost_unit, $uplift), 6)])->save();
                $touched++;
            }
        }

        if ($method === ValuationMethod::WeightedAverage && Money::isPositive($onHand) && ! Money::isZero($capitalized)) {
            $average = Money::of($stockItem->current_moving_average_cost);
            $newAverage = Money::div(Money::add(Money::mul($onHand, $average), $capitalized), $onHand);
            StockItem::query()->whereKey($stockItem->id)->first()?->forceFill(['current_moving_average_cost' => Money::round($newAverage, 4)])->save();
        }

        return ['capitalized' => $capitalized, 'remainder' => Money::round(Money::sub($residual, $capitalized), 4), 'layers' => $touched, 'method' => $method->value];
    }
}
