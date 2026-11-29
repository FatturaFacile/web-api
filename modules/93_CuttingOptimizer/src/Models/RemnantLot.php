<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;

/**
 * Trackable offcut (Reststück) of the WMS: barcode, exact dimensions, defect zones, rack location, valuation and the pattern it came from.
 *
 * @property string $barcode
 * @property StockKind $kind
 * @property string|null $stock_profile_id
 * @property string|null $sku
 * @property string $material
 * @property string|null $alloy
 * @property float $length_mm
 * @property float $width_mm
 * @property float $thickness_mm
 * @property string|null $finish
 * @property string|null $color
 * @property list<array{x: float, y: float, width: float, height: float, type?: string}>|null $defect_zones
 * @property string|null $location
 * @property string|null $warehouse_id
 * @property float $unit_cost
 * @property RemnantStatus $status
 * @property string|null $parent_pattern_id
 * @property string|null $reserved_job_id
 */
final class RemnantLot extends BaseEnterpriseModel
{
    protected $table = 'wms_reusable_remnant_lots';

    protected function casts(): array
    {
        return [
            'kind' => StockKind::class,
            'length_mm' => 'float',
            'width_mm' => 'float',
            'thickness_mm' => 'float',
            'defect_zones' => 'array',
            'unit_cost' => 'float',
            'status' => RemnantStatus::class,
        ];
    }
}
