<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\CryoStraw;

/**
 * @mixin CryoStraw
 */
final class StrawResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'tank_code' => $this->tank_code,
            'canister_number' => $this->canister_number,
            'goblet_color_code' => $this->goblet_color_code,
            'stallion_name' => $this->stallion_name,
            'stallion_ueln' => $this->stallion_ueln,
            'batch_code' => $this->batch_code,
            'straws_available' => $this->straws_available,
            'straws_reserved' => $this->straws_reserved,
        ];
    }
}
