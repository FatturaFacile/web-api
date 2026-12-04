<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\CostAllocationDriver;

/**
 * @mixin CostAllocationDriver
 */
final class DriverResource extends JsonResource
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
            'unit_of_measure' => $this->unit_of_measure,
            'source_module' => $this->source_module->value,
            'driver_type' => $this->driver_type->value,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
