<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\StableBox;

/**
 * @mixin StableBox
 */
final class BoxResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'box_code' => $this->box_code,
            'zone' => $this->zone->value,
            'status' => $this->status->value,
            'capacity_note' => $this->capacity_note,
        ];
    }
}
