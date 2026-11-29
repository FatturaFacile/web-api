<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Exact position of one demand piece on a pattern.
 *
 * @property string $pattern_id
 * @property string $demand_item_id
 * @property int $piece_index
 * @property float $x_mm
 * @property float $y_mm
 * @property float $width_mm
 * @property float $height_mm
 * @property float $length_mm
 * @property float $rotation_deg
 * @property float $left_angle_deg
 * @property float $right_angle_deg
 * @property int $step_sequence
 * @property int $guillotine_stage
 * @property list<array{0: float, 1: float}>|null $outline_json
 * @property bool $cut_confirmed
 * @property Carbon|null $cut_confirmed_at
 * @property Carbon|null $label_ready_at
 * @property Carbon|null $label_printed_at
 */
final class Placement extends BaseEnterpriseModel
{
    protected $table = 'mrp_cutting_pattern_placements';

    protected function casts(): array
    {
        return [
            'piece_index' => 'integer',
            'x_mm' => 'float',
            'y_mm' => 'float',
            'width_mm' => 'float',
            'height_mm' => 'float',
            'length_mm' => 'float',
            'rotation_deg' => 'float',
            'left_angle_deg' => 'float',
            'right_angle_deg' => 'float',
            'step_sequence' => 'integer',
            'guillotine_stage' => 'integer',
            'outline_json' => 'array',
            'cut_confirmed' => 'boolean',
            'cut_confirmed_at' => 'datetime',
            'label_ready_at' => 'datetime',
            'label_printed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Pattern, $this>
     */
    public function pattern(): BelongsTo
    {
        return $this->belongsTo(Pattern::class, 'pattern_id');
    }

    /**
     * @return BelongsTo<DemandItem, $this>
     */
    public function demandItem(): BelongsTo
    {
        return $this->belongsTo(DemandItem::class, 'demand_item_id');
    }
}
