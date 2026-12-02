<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;

/**
 * History of a plant asset: the array built by PlantAssetService::history().
 */
final class AssetHistoryResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var array<string, mixed> $history */
        $history = $this->resource;

        return [
            'asset' => new PlantAssetResource($history['asset']),
            'plans' => MaintenancePlanResource::collection($history['plans']),
            'work_orders' => WorkOrderResource::collection($history['work_orders']),
            'meter_readings' => MeterReadingResource::collection($history['meter_readings']),
            'condition_readings' => ConditionReadingResource::collection($history['condition_readings']),
            'summary' => $history['summary'],
        ];
    }
}
