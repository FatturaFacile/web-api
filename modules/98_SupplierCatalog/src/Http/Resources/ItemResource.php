<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * A row of the catalogue search (a database row, not a model: the list reads millions of rows through a join and builds no models).
 *
 * @property-read object $resource
 */
final class ItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $row = $this->resource;
        $multiplier = max(1, (int) $row->price_unit_multiplier);

        return [
            'id' => (string) $row->id,
            'supplier_id' => (string) $row->supplier_id,
            'supplier_name' => $row->supplier_name,
            'supplier_sku' => $row->supplier_sku,
            'manufacturer_code' => $row->manufacturer_code,
            'manufacturer_name' => $row->manufacturer_name,
            'ean_gtin' => $row->ean_gtin,
            'etim_class_code' => $row->etim_class_code,
            'merchandise_group_code' => $row->merchandise_group_code,
            'short_description' => $row->short_description,
            'unit_of_measure' => $row->unit_of_measure,
            'price_unit_multiplier' => $multiplier,
            'list_price' => (float) $row->list_price,
            'unit_list_price' => round((float) $row->list_price / $multiplier, 4),
            'net_price' => (float) $row->net_price_cached,
            'currency' => $row->currency,
            'discounts' => [(float) $row->applied_discount_1, (float) $row->applied_discount_2, (float) $row->applied_discount_3],
            'discount_family_code' => $row->discount_family_code,
            'moq' => (float) $row->moq,
            'order_multiple' => (float) $row->order_multiple,
            'lead_time_days' => $row->lead_time_days === null ? null : (int) $row->lead_time_days,
            'availability_status' => $row->availability_status,
            'promoted_product_id' => $row->promoted_product_id,
            'is_promoted' => $row->promoted_product_id !== null,
            'valid_until' => $row->valid_until === null ? null : substr((string) $row->valid_until, 0, 10),
            'last_imported_at' => $row->last_imported_at,
        ];
    }
}
