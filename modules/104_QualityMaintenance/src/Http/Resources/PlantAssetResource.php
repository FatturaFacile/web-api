<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Services\Views\PlantAssetView;

/**
 * @mixin PlantAssetView
 */
final class PlantAssetResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $asset = $this->asset;
        $profile = $this->profile;

        return [
            'asset_id' => $asset->id,
            'code' => $asset->asset_number,
            'name' => $asset->name,
            'serial_number' => $asset->serial_number,
            'parent_asset_id' => $asset->parent_asset_id,
            'asset_status' => $asset->status,
            'has_profile' => $profile !== null,
            'criticality' => $profile->criticality ?? 'medium',
            'operational_status' => $profile->operational_status ?? 'operational',
            'node_type' => $profile->node_type ?? 'machine',
            'manufacturer' => $profile?->manufacturer,
            'model' => $profile?->model,
            'operating_hours' => $this->dec($profile->operating_hours ?? 0),
            'cycle_count' => (int) ($profile->cycle_count ?? 0),
            'hours_meter_code' => $profile->hours_meter_code ?? 'hours',
            'cycles_meter_code' => PlantAssetProfile::CyclesMeterCode,
            'spare_parts' => $profile->spare_parts ?? [],
            'technical_specs' => $profile->technical_specs ?? [],
            'open_work_orders' => $this->openWorkOrders,
            'children' => $this->when($this->children !== [], fn () => self::collection($this->children)),
        ];
    }
}
