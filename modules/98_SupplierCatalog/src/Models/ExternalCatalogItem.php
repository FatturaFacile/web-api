<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Virtual catalogue article of a supplier price list, decoupled from the operational products until it is promoted just in time.
 * Prices: `list_price` refers to `price_unit_multiplier` articles; `net_price_cached` is the net price per single article after the
 * discount chain and in the currency of the supplier file.
 *
 * @property string $supplier_id
 * @property string|null $import_id
 * @property string $supplier_sku
 * @property string|null $manufacturer_code
 * @property string|null $mpn_key
 * @property string|null $manufacturer_name
 * @property string|null $ean_gtin
 * @property string|null $etim_class_code
 * @property string|null $etim_version
 * @property array<string, mixed>|null $etim_features
 * @property string|null $merchandise_group_code
 * @property string|null $short_description
 * @property string|null $long_description
 * @property string|null $unit_of_measure
 * @property int $price_unit_multiplier
 * @property float $list_price
 * @property float $net_price_cached
 * @property bool $is_net_price
 * @property string $currency
 * @property float|null $vat_rate
 * @property string|null $discount_family_code
 * @property float $applied_discount_1
 * @property float $applied_discount_2
 * @property float $applied_discount_3
 * @property float $moq
 * @property float $order_multiple
 * @property int|null $lead_time_days
 * @property string|null $availability_status
 * @property float|null $stock_quantity_supplier
 * @property list<string>|null $image_urls
 * @property list<string>|null $datasheet_urls
 * @property array<string, mixed>|null $raw_attributes
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_until
 * @property CarbonInterface|null $last_imported_at
 * @property string|null $promoted_product_id
 */
final class ExternalCatalogItem extends BaseEnterpriseModel
{
    protected $table = 'external_catalog_items';

    protected function casts(): array
    {
        return [
            'etim_features' => 'array',
            'image_urls' => 'array',
            'datasheet_urls' => 'array',
            'raw_attributes' => 'array',
            'price_unit_multiplier' => 'integer',
            'list_price' => 'float',
            'net_price_cached' => 'float',
            'is_net_price' => 'boolean',
            'vat_rate' => 'float',
            'applied_discount_1' => 'float',
            'applied_discount_2' => 'float',
            'applied_discount_3' => 'float',
            'moq' => 'float',
            'order_multiple' => 'float',
            'lead_time_days' => 'integer',
            'stock_quantity_supplier' => 'float',
            'valid_from' => 'date',
            'valid_until' => 'date',
            'last_imported_at' => 'datetime',
        ];
    }

    /**
     * Price of one article before discounts.
     */
    public function unitListPrice(): float
    {
        return $this->price_unit_multiplier > 1 ? $this->list_price / $this->price_unit_multiplier : $this->list_price;
    }
}
