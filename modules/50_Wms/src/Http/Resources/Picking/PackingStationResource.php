<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\PackingStation;

/**
 * A packing station.
 *
 * @mixin PackingStation
 */
final class PackingStationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'code' => $this->code,
            'name' => $this->name,
            'scale_mode' => $this->scale_mode,
            'scale_endpoint' => $this->scale_endpoint,
            'last_scale_weight_kg' => $this->last_scale_weight_kg,
            'last_scale_at' => $this->last_scale_at?->toIso8601String(),
            'label_printer_name' => $this->label_printer_name,
            'doc_printer_name' => $this->doc_printer_name,
            'is_active' => $this->is_active,
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
