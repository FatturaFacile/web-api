<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;

/**
 * A cutting layout of one stock item (commercial bar / sheet or a reusable remnant).
 *
 * @property string $job_id
 * @property int $sequence
 * @property string $stock_source PROFILE|REMNANT
 * @property string|null $stock_profile_id
 * @property string|null $remnant_lot_id
 * @property float $stock_length_mm
 * @property float $stock_width_mm
 * @property float $stock_thickness_mm
 * @property float $stock_unit_cost
 * @property list<array<string, mixed>>|null $cut_sequence
 * @property list<array<string, mixed>>|null $leftover_zones
 * @property list<array<string, mixed>>|null $created_remnant_specs
 * @property list<array<string, mixed>>|null $defect_zones
 * @property float $yield_percent
 * @property float $scrap_percent
 * @property float $reusable_remnant_percent
 * @property ExecutionStatus $execution_status
 * @property Carbon|null $executed_at
 */
final class Pattern extends BaseEnterpriseModel
{
    protected $table = 'mrp_cutting_patterns';

    protected function casts(): array
    {
        return [
            'sequence' => 'integer',
            'stock_length_mm' => 'float',
            'stock_width_mm' => 'float',
            'stock_thickness_mm' => 'float',
            'stock_unit_cost' => 'float',
            'cut_sequence' => 'array',
            'leftover_zones' => 'array',
            'created_remnant_specs' => 'array',
            'defect_zones' => 'array',
            'yield_percent' => 'float',
            'scrap_percent' => 'float',
            'reusable_remnant_percent' => 'float',
            'execution_status' => ExecutionStatus::class,
            'executed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<OptimizationJob, $this>
     */
    public function job(): BelongsTo
    {
        return $this->belongsTo(OptimizationJob::class, 'job_id');
    }

    /**
     * @return HasMany<Placement, $this>
     */
    public function placements(): HasMany
    {
        return $this->hasMany(Placement::class, 'pattern_id')->orderBy('step_sequence')->orderBy('piece_index');
    }
}
