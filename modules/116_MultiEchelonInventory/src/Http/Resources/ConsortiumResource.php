<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\ConsortiumPriceBreak;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;

/**
 * @mixin PurchasingConsortium
 */
final class ConsortiumResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'supplier_id' => $this->supplier_id,
            'currency' => $this->currency,
            'allocation_method' => $this->allocation_method,
            'status' => $this->status,
            'notes' => $this->notes,
            'members' => $this->whenLoaded('members', fn (): array => ConsortiumMemberResource::collection($this->members)->resolve($request)),
            'price_breaks' => $this->whenLoaded('priceBreaks', fn (): array => $this->priceBreaks->map(static fn (ConsortiumPriceBreak $break): array => [
                'id' => $break->id,
                'item_sku' => $break->item_sku,
                'min_quantity' => $break->min_quantity,
                'unit_price' => $break->unit_price,
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
