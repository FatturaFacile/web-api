<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\ProductionLot;

/**
 * @mixin ProductionLot
 */
final class ProductionLotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reference' => $this->reference,
            'model_id' => $this->model_id,
            'colorway_id' => $this->colorway_id,
            'caliber_id' => $this->caliber_id,
            'model_name' => $this->relationLoaded('model') ? $this->model?->name : null,
            'colorway_code' => $this->relationLoaded('colorway') ? $this->colorway?->code : null,
            'caliber_label' => $this->relationLoaded('caliber') ? $this->caliber?->label : null,
            'lens_type' => $this->lens_type,
            'quantity_planned' => $this->quantity_planned,
            'quantity_start' => $this->quantity_start,
            'quantity_good' => $this->quantity_good,
            'quantity_scrap' => $this->quantity_scrap,
            'status' => $this->status->value,
            'current_stage' => $this->current_stage,
            'planned_start' => $this->planned_start?->toDateString(),
            'eta' => $this->eta?->toDateString(),
            'requirements' => $this->requirements ?? [],
            'shortfalls' => $this->shortfalls ?? [],
            'stages' => $this->relationLoaded('stages') ? LotStageResource::collection($this->stages->sortBy('sequence')->values()) : [],
            'transfers' => $this->relationLoaded('transfers') ? StageTransferResource::collection($this->transfers->sortBy('created_at')->values()) : [],
        ];
    }
}
