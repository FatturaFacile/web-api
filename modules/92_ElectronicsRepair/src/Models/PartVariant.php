<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\ElectronicsRepair\Domain\Enums\QualityTier;

/**
 * A spare part of a device model in one quality tier, with the stock of its drawer / bin, the retail and the B2B price and the warranty the
 * supplier gives.
 *
 * @property string|null $product_id
 * @property string $sku
 * @property string|null $barcode
 * @property string $part_name
 * @property string|null $brand
 * @property string $device_model
 * @property QualityTier $quality_tier
 * @property string|null $drawer_bin
 * @property int $stock_quantity
 * @property int $reorder_level
 * @property string $retail_price
 * @property string $b2b_price
 * @property string $unit_cost
 * @property int $supplier_warranty_months
 * @property string|null $supplier_name
 * @property bool $is_active
 */
final class PartVariant extends BaseEnterpriseModel
{
    protected $table = 'erepair_part_quality_variants';

    protected function casts(): array
    {
        return [
            'quality_tier' => QualityTier::class,
            'stock_quantity' => 'integer',
            'reorder_level' => 'integer',
            'retail_price' => 'decimal:2',
            'b2b_price' => 'decimal:2',
            'unit_cost' => 'decimal:2',
            'supplier_warranty_months' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    public function isLowStock(): bool
    {
        return $this->stock_quantity <= $this->reorder_level;
    }
}
