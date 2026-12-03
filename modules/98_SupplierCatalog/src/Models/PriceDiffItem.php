<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * One article whose price moved in an import. For a promoted product the product cost and sale price at analysis time are kept so the
 * current and the projected margin can be shown, and the quotes and bills of materials that use the product are counted.
 *
 * @property string $report_id
 * @property string $external_item_id
 * @property string $supplier_id
 * @property string $supplier_sku
 * @property string|null $manufacturer_code
 * @property string|null $ean_gtin
 * @property string|null $description
 * @property string $currency
 * @property float $old_list_price
 * @property float $new_list_price
 * @property float $old_net_price
 * @property float $new_net_price
 * @property float $delta_percent
 * @property bool $exceeds_threshold
 * @property bool $is_promoted_product
 * @property string|null $promoted_product_id
 * @property float|null $product_cost_price
 * @property float|null $product_sale_price
 * @property int $impacted_quotes_count
 * @property int $impacted_boms_count
 * @property CarbonInterface|null $recalculated_at
 */
final class PriceDiffItem extends BaseEnterpriseModel
{
    protected $table = 'catalog_price_diff_items';

    protected function casts(): array
    {
        return [
            'old_list_price' => 'float',
            'new_list_price' => 'float',
            'old_net_price' => 'float',
            'new_net_price' => 'float',
            'delta_percent' => 'float',
            'exceeds_threshold' => 'boolean',
            'is_promoted_product' => 'boolean',
            'product_cost_price' => 'float',
            'product_sale_price' => 'float',
            'impacted_quotes_count' => 'integer',
            'impacted_boms_count' => 'integer',
            'recalculated_at' => 'datetime',
        ];
    }

    /**
     * Margin on sales (profit / sale price, percent) with the cost at import time, before the supplier price change.
     */
    public function currentMarginPercent(): ?float
    {
        $sale = (float) $this->product_sale_price;

        return $sale > 0 ? round(($sale - (float) $this->product_cost_price) / $sale * 100, 2) : null;
    }

    /**
     * Margin on sales if the sale price stays and the cost becomes the new net price.
     */
    public function projectedMarginPercent(): ?float
    {
        $sale = (float) $this->product_sale_price;

        return $sale > 0 ? round(($sale - $this->new_net_price) / $sale * 100, 2) : null;
    }
}
