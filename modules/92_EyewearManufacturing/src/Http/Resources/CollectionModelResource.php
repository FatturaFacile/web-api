<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\CollectionModel;

/**
 * @mixin CollectionModel
 */
final class CollectionModelResource extends JsonResource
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
            'brand' => $this->brand,
            'collection' => $this->collection,
            'regulatory_class' => $this->regulatory_class->value,
            'material' => $this->material->value,
            'basic_udi_di' => $this->basic_udi_di,
            'eudamed_reference' => $this->eudamed_reference,
            'iso_standard' => $this->iso_standard,
            'country_of_origin' => $this->country_of_origin,
            'laser_template_left' => $this->laser_template_left,
            'laser_template_right' => $this->laser_template_right,
            'product_id' => $this->product_id,
            'is_active' => $this->is_active,
            'notes' => $this->notes,
            'calibers_count' => $this->calibers_count ?? null,
            'colorways_count' => $this->colorways_count ?? null,
            'variants_count' => $this->variants_count ?? null,
            'calibers' => $this->relationLoaded('calibers') ? CaliberResource::collection($this->calibers->sortBy('lens_width')->values()) : [],
            'colorways' => $this->relationLoaded('colorways') ? ColorwayResource::collection($this->colorways->sortBy('code')->values()) : [],
        ];
    }
}
