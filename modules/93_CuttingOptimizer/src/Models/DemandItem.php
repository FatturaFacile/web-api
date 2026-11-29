<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CuttingOptimizer\Domain\Enums\GrainDirection;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;

/**
 * Required pieces: one line of a production order, a quote or a manual entry.
 *
 * @property string $job_id
 * @property SourceType $source_type
 * @property string|null $source_id
 * @property string|null $source_reference
 * @property string|null $label
 * @property int $quantity
 * @property int $allocated_quantity
 * @property float $length_mm
 * @property float $width_mm
 * @property float $thickness_mm
 * @property list<array{0: float, 1: float}>|null $contour_json
 * @property float $left_angle_deg
 * @property float $right_angle_deg
 * @property GrainDirection $grain_direction
 * @property string|null $assembly_position
 * @property string|null $customer_reference
 */
final class DemandItem extends BaseEnterpriseModel
{
    protected $table = 'mrp_cutting_demand_items';

    protected function casts(): array
    {
        return [
            'source_type' => SourceType::class,
            'quantity' => 'integer',
            'allocated_quantity' => 'integer',
            'length_mm' => 'float',
            'width_mm' => 'float',
            'thickness_mm' => 'float',
            'contour_json' => 'array',
            'left_angle_deg' => 'float',
            'right_angle_deg' => 'float',
            'grain_direction' => GrainDirection::class,
        ];
    }

    /**
     * @return BelongsTo<OptimizationJob, $this>
     */
    public function job(): BelongsTo
    {
        return $this->belongsTo(OptimizationJob::class, 'job_id');
    }
}
