<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Enterprise;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;

/**
 * A load unit with its identifiers, location and (when computed by the controller) the rolled-up weights and volume.
 *
 * @mixin WmsLoadUnit
 */
final class LoadUnitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'bin_id' => $this->bin_id,
            'parent_load_unit_id' => $this->parent_load_unit_id,
            'lpn' => $this->lpn,
            'sscc' => $this->sscc,
            'container_type' => $this->container_type,
            'status' => $this->status,
            'tare_weight_kg' => $this->tare_weight_kg,
            'max_weight_kg' => $this->max_weight_kg,
            'length_cm' => $this->length_cm,
            'width_cm' => $this->width_cm,
            'height_cm' => $this->height_cm,
            'seal_number' => $this->seal_number,
            'is_hazmat' => $this->is_hazmat,
            'notes' => $this->notes,
            'sealed_at' => $this->sealed_at?->toIso8601String(),
            'shipped_at' => $this->shipped_at?->toIso8601String(),
            'bin' => $this->whenLoaded('bin', fn (): ?array => $this->bin !== null ? ['id' => $this->bin->id, 'code' => $this->bin->code, 'barcode' => $this->bin->barcode] : null),
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'metrics' => $this->when($this->resource->getAttribute('metrics') !== null, fn (): mixed => $this->resource->getAttribute('metrics')),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
