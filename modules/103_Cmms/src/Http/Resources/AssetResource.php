<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Models\CmmsAsset;

/**
 * @mixin CmmsAsset
 */
final class AssetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'parent_id' => $this->parent_id,
            'path' => $this->path,
            'depth' => $this->depth,
            'asset_level' => $this->asset_level->value,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'serial_number' => $this->serial_number,
            'manufacturer' => $this->manufacturer,
            'model' => $this->model,
            'manufacture_year' => $this->manufacture_year,
            'installation_date' => $this->installation_date?->toDateString(),
            'warranty_expires_at' => $this->warranty_expires_at?->toDateString(),
            'criticality' => $this->criticality->value,
            'operational_status' => $this->operational_status->value,
            'location' => $this->location,
            'department' => $this->department,
            'specs' => $this->specs ?? (object) [],
            'barcode' => $this->barcode,
            'meter_type' => $this->meter_type?->value,
            'meter_unit' => $this->meter_unit,
            'current_reading' => $this->current_reading,
            'last_reading_at' => $this->last_reading_at?->toIso8601String(),
            'operating_hours_per_day' => $this->operating_hours_per_day,
            'children_count' => $this->whenCounted('children'),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
