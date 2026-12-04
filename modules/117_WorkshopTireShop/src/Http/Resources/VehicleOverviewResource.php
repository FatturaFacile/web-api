<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The vehicle 360 payload built by VehicleOverviewHandler.
 */
final class VehicleOverviewResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var array<string, mixed> $data */
        $data = $this->resource;

        return [
            'vehicle' => new VehicleResource($data['vehicle']),
            'inspection' => $data['inspection'],
            'active_deposits' => TireDepositResource::collection($data['active_deposits']),
            'open_work_orders' => WorkOrderResource::collection($data['open_work_orders']),
            'service_history' => ServiceHistoryResource::collection($data['service_history']),
        ];
    }
}
