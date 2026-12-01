<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;

/**
 * @mixin AdrUnCatalogEntry
 */
final class UnCatalogEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'catalog_key' => $this->catalog_key,
            'un_number' => $this->un_number,
            'proper_shipping_name_it' => $this->proper_shipping_name_it,
            'proper_shipping_name_de' => $this->proper_shipping_name_de,
            'proper_shipping_name_fr' => $this->proper_shipping_name_fr,
            'proper_shipping_name_en' => $this->proper_shipping_name_en,
            'hazard_class' => $this->hazard_class,
            'classification_code' => $this->classification_code,
            'packing_group' => $this->packing_group,
            'labels' => $this->labels,
            'tunnel_restriction_code' => $this->tunnel_restriction_code,
            'transport_category' => $this->transport_category,
            'quantity_basis' => $this->quantity_basis,
            'lq_max_quantity' => $this->lq_max_quantity !== null ? (float) $this->lq_max_quantity : null,
            'lq_unit' => $this->lq_unit,
            'eq_code' => $this->eq_code,
            'special_provisions' => $this->special_provisions ?? [],
            'environmental_hazard' => $this->environmental_hazard,
            'requires_technical_name' => $this->requires_technical_name,
            'is_global' => $this->tenant_id === null,
        ];
    }
}
