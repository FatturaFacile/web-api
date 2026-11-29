<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\TechnicalRoomAsset;

/**
 * @mixin TechnicalRoomAsset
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
            'installation_id' => $this->installation_id,
            'asset_type' => $this->asset_type->value,
            'name' => $this->name,
            'manufacturer' => $this->manufacturer,
            'model' => $this->model,
            'serial_number' => $this->serial_number,
            'installed_on' => $this->installed_on?->toDateString(),
            'warranty_expires_on' => $this->warranty_expires_on?->toDateString(),
            'maintenance_interval_months' => $this->maintenance_interval_months,
            'next_maintenance_due' => $this->next_maintenance_due?->toDateString(),
            'replacement_interval_months' => $this->replacement_interval_months,
            'replacement_due_on' => $this->replacement_due_on?->toDateString(),
            'notes' => $this->notes,
            'warranty_active' => $this->warranty_expires_on !== null && $this->warranty_expires_on->copy()->endOfDay()->isFuture(),
            'maintenance_overdue' => $this->next_maintenance_due !== null && $this->next_maintenance_due->copy()->endOfDay()->isPast(),
        ];
    }
}
