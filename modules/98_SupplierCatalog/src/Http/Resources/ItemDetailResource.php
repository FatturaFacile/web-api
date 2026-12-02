<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;

/**
 * Full record of a catalogue article: descriptions, ETIM features, media and the offers of the other suppliers for the same article.
 *
 * @mixin ExternalCatalogItem
 */
final class ItemDetailResource extends JsonResource
{
    /**
     * @param  list<array<string, mixed>>  $offers
     */
    public function __construct($resource, private readonly array $offers = [], private readonly ?string $supplierName = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->supplierName,
            'import_id' => $this->import_id,
            'supplier_sku' => $this->supplier_sku,
            'manufacturer_code' => $this->manufacturer_code,
            'manufacturer_name' => $this->manufacturer_name,
            'ean_gtin' => $this->ean_gtin,
            'etim_class_code' => $this->etim_class_code,
            'etim_version' => $this->etim_version,
            'etim_features' => $this->etim_features ?? [],
            'merchandise_group_code' => $this->merchandise_group_code,
            'short_description' => $this->short_description,
            'long_description' => $this->long_description,
            'unit_of_measure' => $this->unit_of_measure,
            'price_unit_multiplier' => $this->price_unit_multiplier,
            'list_price' => $this->list_price,
            'unit_list_price' => round($this->unitListPrice(), 4),
            'net_price' => $this->net_price_cached,
            'is_net_price' => $this->is_net_price,
            'currency' => $this->currency,
            'vat_rate' => $this->vat_rate,
            'discounts' => [$this->applied_discount_1, $this->applied_discount_2, $this->applied_discount_3],
            'discount_family_code' => $this->discount_family_code,
            'moq' => $this->moq,
            'order_multiple' => $this->order_multiple,
            'lead_time_days' => $this->lead_time_days,
            'availability_status' => $this->availability_status,
            'stock_quantity_supplier' => $this->stock_quantity_supplier,
            'image_urls' => $this->image_urls ?? [],
            'datasheet_urls' => $this->datasheet_urls ?? [],
            'valid_from' => $this->valid_from?->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'last_imported_at' => $this->last_imported_at?->toIso8601String(),
            'promoted_product_id' => $this->promoted_product_id,
            'is_promoted' => $this->promoted_product_id !== null,
            'competing_offers' => $this->offers,
        ];
    }
}
