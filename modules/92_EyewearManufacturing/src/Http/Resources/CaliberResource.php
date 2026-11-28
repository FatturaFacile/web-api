<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\Caliber;

/**
 * @mixin Caliber
 */
final class CaliberResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'model_id' => $this->model_id,
            'lens_width' => $this->lens_width,
            'bridge' => $this->bridge,
            'temple_length' => $this->temple_length,
            'base_curve' => $this->base_curve,
            'label' => $this->label,
        ];
    }
}
