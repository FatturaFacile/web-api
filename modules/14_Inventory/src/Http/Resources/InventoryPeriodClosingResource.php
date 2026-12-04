<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Models\InventoryPeriodClosingLine;

/**
 * @mixin InventoryPeriodClosing
 */
final class InventoryPeriodClosingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var InventoryPeriodClosing $closing */
        $closing = $this->resource;

        return [
            'id' => $closing->id,
            'warehouse_id' => $closing->warehouse_id,
            'warehouse' => $closing->relationLoaded('warehouse') && $closing->warehouse !== null ? ['id' => $closing->warehouse->id, 'code' => $closing->warehouse->code, 'name' => $closing->warehouse->name] : null,
            'period' => $closing->period,
            'period_start' => $closing->period_start->toDateString(),
            'period_end' => $closing->period_end->toDateString(),
            'status' => $closing->status,
            'accounting_standard' => $closing->accounting_standard,
            'version' => $closing->version,
            'items_count' => $closing->items_count,
            'total_quantity' => (string) $closing->total_quantity,
            'total_valuation' => (string) $closing->total_valuation,
            'ledger' => [
                'inventory_balance' => $closing->gl_inventory_balance !== null ? (string) $closing->gl_inventory_balance : null,
                'adjustment' => (string) $closing->gl_adjustment,
                'journal_entry_id' => $closing->journal_entry_id,
            ],
            'closed_by' => $closing->closed_by,
            'closed_at' => $closing->closed_at?->toIso8601String(),
            'reopened_by' => $closing->reopened_by,
            'reopened_at' => $closing->reopened_at?->toIso8601String(),
            'reopen_reason' => $closing->reopen_reason,
            'lines' => $closing->relationLoaded('lines')
                ? $closing->lines->map(static fn (InventoryPeriodClosingLine $line): array => [
                    'stock_item_id' => $line->stock_item_id,
                    'sku' => $line->relationLoaded('item') ? $line->item?->sku : null,
                    'name' => $line->relationLoaded('item') ? $line->item?->name : null,
                    'valuation_method' => $line->valuation_method,
                    'quantity_on_hand' => (string) $line->quantity_on_hand,
                    'unit_cost' => (string) $line->unit_cost,
                    'total_valuation' => (string) $line->total_valuation,
                ])->values()->all()
                : null,
        ];
    }
}
