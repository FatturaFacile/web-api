<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\ConsortiumRun;
use Modules\MultiEchelonInventory\Models\ConsortiumRunLine;

/**
 * @mixin ConsortiumRun
 */
final class ConsortiumRunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'consortium_id' => $this->consortium_id,
            'run_date' => $this->run_date->toDateString(),
            'status' => $this->status,
            'allocation_method' => $this->allocation_method,
            'currency' => $this->currency,
            'items_count' => $this->items_count,
            'members_count' => $this->members_count,
            'total_quantity' => $this->total_quantity,
            'base_amount' => $this->base_amount,
            'total_amount' => $this->total_amount,
            'savings_amount' => $this->savings_amount,
            'purchase_requisition_id' => $this->purchase_requisition_id,
            'purchase_requisition_number' => $this->purchase_requisition_number,
            'approved_at' => $this->approved_at?->toIso8601String(),
            'ordered_at' => $this->ordered_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (ConsortiumRunLine $line): array => [
                'id' => $line->id,
                'item_sku' => $line->item_sku,
                'item_name' => $line->item_name,
                'total_quantity' => $line->total_quantity,
                'base_unit_price' => $line->base_unit_price,
                'unit_price' => $line->unit_price,
                'price_break_min_quantity' => $line->price_break_min_quantity,
                'base_amount' => $line->base_amount,
                'total_amount' => $line->total_amount,
            ])->values()->all()),
        ];
    }
}
