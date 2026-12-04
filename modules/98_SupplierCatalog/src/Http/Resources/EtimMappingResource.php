<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\EtimCategoryMapping;

/**
 * @mixin EtimCategoryMapping
 */
final class EtimMappingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'etim_class_code' => $this->etim_class_code,
            'etim_version' => $this->etim_version,
            'product_category_id' => $this->product_category_id,
            'product_category_name' => $this->resource->getAttribute('category_name'),
            'is_active' => $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
