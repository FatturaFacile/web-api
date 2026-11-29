<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;

/**
 * Commercial stock: a bar / profile / coil length or a standard sheet format with its unit cost and availability.
 *
 * @property string $code
 * @property string $name
 * @property StockKind $kind
 * @property string $material
 * @property string|null $alloy
 * @property float $thickness_mm
 * @property string|null $finish
 * @property string|null $color
 * @property float $length_mm
 * @property float $width_mm
 * @property float $unit_cost
 * @property int|null $available_quantity null = unlimited
 * @property string|null $product_id
 * @property bool $is_active
 */
final class StockProfile extends BaseEnterpriseModel
{
    protected $table = 'mrp_cutting_stock_profiles';

    protected function casts(): array
    {
        return [
            'kind' => StockKind::class,
            'thickness_mm' => 'float',
            'length_mm' => 'float',
            'width_mm' => 'float',
            'unit_cost' => 'float',
            'available_quantity' => 'integer',
            'is_active' => 'boolean',
        ];
    }
}
