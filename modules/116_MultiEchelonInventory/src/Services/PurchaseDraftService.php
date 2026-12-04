<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Contracts\PurchaseDraftGatewayInterface;
use Modules\MultiEchelonInventory\Exceptions\OptimizationException;
use Modules\MultiEchelonInventory\Models\PurchaseDraftExecution;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

/**
 * The "buy" side of transfer vs. buy: the planner approves the suggested purchase quantities of some items and one purchase requisition draft is created
 * for them (through the purchasing gateway). A calculation is executed once.
 */
final readonly class PurchaseDraftService
{
    public function __construct(private PurchaseDraftGatewayInterface $purchases) {}

    /**
     * @param  list<string>  $calculationIds
     * @return array{requisition_id: string, requisition_number: string, lines: int, quantity: float, estimated_amount: float}
     */
    public function createFromCalculations(array $calculationIds, ?string $userId): array
    {
        $ids = array_values(array_unique($calculationIds));

        return DB::transaction(function () use ($ids, $userId): array {
            $calculations = SafetyStockCalculation::query()->whereIn('id', $ids)->with('item:id,sku,name')->lockForUpdate()->get();

            $unknown = array_values(array_diff($ids, $calculations->pluck('id')->map(static fn ($id): string => (string) $id)->all()));
            if ($unknown !== []) {
                throw OptimizationException::refuse('purchase_draft_calculation_unknown', ['ids' => implode(', ', $unknown)], 404);
            }

            $done = PurchaseDraftExecution::query()->whereIn('safety_stock_calculation_id', $ids)->pluck('safety_stock_calculation_id')->all();
            $invalid = $calculations->filter(static fn (SafetyStockCalculation $calculation): bool => $calculation->suggested_po_qty <= 0.0 || in_array($calculation->id, $done, true));
            if ($invalid->isNotEmpty()) {
                throw OptimizationException::refuse('purchase_draft_not_available', ['ids' => $invalid->pluck('id')->implode(', ')], 409);
            }

            $lines = $calculations->map(static fn (SafetyStockCalculation $calculation): array => [
                'description' => trim((string) data_get($calculation, 'item.sku', '').' - '.(string) data_get($calculation, 'item.name', '')),
                'quantity' => $calculation->suggested_po_qty,
                'estimated_unit_price' => $calculation->unit_cost,
            ])->values()->all();

            $requisition = $this->purchases->createRequisitionDraft('Mod 235 inventory optimization', $lines, $userId, 'Suggested purchase quantities of the inventory optimization');

            foreach ($calculations as $calculation) {
                PurchaseDraftExecution::query()->create([
                    'safety_stock_calculation_id' => $calculation->id,
                    'stock_item_id' => $calculation->stock_item_id,
                    'warehouse_id' => $calculation->warehouse_id,
                    'quantity' => $calculation->suggested_po_qty,
                    'estimated_unit_price' => $calculation->unit_cost,
                    'purchase_requisition_id' => $requisition['id'],
                    'purchase_requisition_number' => $requisition['number'],
                    'executed_by' => $userId,
                    'created_by' => $userId,
                ]);
            }

            return [
                'requisition_id' => $requisition['id'],
                'requisition_number' => $requisition['number'],
                'lines' => $calculations->count(),
                'quantity' => round((float) $calculations->sum('suggested_po_qty'), 4),
                'estimated_amount' => round((float) $calculations->sum(static fn (SafetyStockCalculation $calculation): float => $calculation->suggested_po_qty * $calculation->unit_cost), 2),
            ];
        });
    }
}
