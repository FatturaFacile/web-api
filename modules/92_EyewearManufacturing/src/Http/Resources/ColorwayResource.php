<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\Colorway;

/**
 * @mixin Colorway
 */
final class ColorwayResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'model_id' => $this->model_id,
            'code' => $this->code,
            'name' => $this->name,
            'front_color' => $this->front_color,
            'temple_color' => $this->temple_color,
            'front_image_url' => $this->front_image_url,
            'three_quarter_image_url' => $this->three_quarter_image_url,
            'is_active' => $this->is_active,
        ];
    }
}
