<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\TacModel;

/**
 * A TAC of the model catalogue.
 *
 * @mixin TacModel
 */
final class TacResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'tac' => $this->tac,
            'brand' => $this->brand,
            'model' => $this->model,
            'device_type' => $this->device_type->value,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
