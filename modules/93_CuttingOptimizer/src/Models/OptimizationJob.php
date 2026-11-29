<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;

/**
 * Optimization session: material group, technological parameters, status and aggregate metrics.
 *
 * @property string $job_code
 * @property string $name
 * @property OptimizationType $optimization_type
 * @property SourceType $source_type
 * @property list<string>|null $source_references
 * @property bool $simulation
 * @property string $material
 * @property string|null $alloy
 * @property float $thickness_mm
 * @property string|null $finish
 * @property string|null $color
 * @property float $blade_kerf_mm
 * @property float $head_trim_mm
 * @property float $tail_trim_mm
 * @property float $clamp_grip_mm
 * @property float $part_spacing_mm
 * @property float $min_reusable_remnant_length_mm
 * @property float $min_reusable_remnant_width_mm
 * @property float $min_reusable_remnant_height_mm
 * @property bool $remnant_priority_enabled
 * @property bool $allow_90_deg_rotation
 * @property bool $enforce_grain_direction
 * @property JobStatus $status
 * @property int $total_stock_used
 * @property int $existing_remnants_used
 * @property float $yield_percent
 * @property float $scrap_percent
 * @property float $reusable_remnant_percent
 * @property float $estimated_material_cost
 * @property float $baseline_material_cost
 * @property int $unplaced_pieces
 * @property Carbon|null $solved_at
 * @property Carbon|null $executed_at
 * @property string|null $created_by
 * @property string|null $notes
 */
final class OptimizationJob extends BaseEnterpriseModel
{
    protected $table = 'mrp_cutting_optimization_jobs';

    protected function casts(): array
    {
        return [
            'optimization_type' => OptimizationType::class,
            'source_type' => SourceType::class,
            'source_references' => 'array',
            'simulation' => 'boolean',
            'thickness_mm' => 'float',
            'blade_kerf_mm' => 'float',
            'head_trim_mm' => 'float',
            'tail_trim_mm' => 'float',
            'clamp_grip_mm' => 'float',
            'part_spacing_mm' => 'float',
            'min_reusable_remnant_length_mm' => 'float',
            'min_reusable_remnant_width_mm' => 'float',
            'min_reusable_remnant_height_mm' => 'float',
            'remnant_priority_enabled' => 'boolean',
            'allow_90_deg_rotation' => 'boolean',
            'enforce_grain_direction' => 'boolean',
            'status' => JobStatus::class,
            'total_stock_used' => 'integer',
            'existing_remnants_used' => 'integer',
            'yield_percent' => 'float',
            'scrap_percent' => 'float',
            'reusable_remnant_percent' => 'float',
            'estimated_material_cost' => 'float',
            'baseline_material_cost' => 'float',
            'unplaced_pieces' => 'integer',
            'solved_at' => 'datetime',
            'executed_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<DemandItem, $this>
     */
    public function demandItems(): HasMany
    {
        return $this->hasMany(DemandItem::class, 'job_id');
    }

    /**
     * @return HasMany<Pattern, $this>
     */
    public function patterns(): HasMany
    {
        return $this->hasMany(Pattern::class, 'job_id')->orderBy('sequence');
    }

    /**
     * The parameters as the solvers read them.
     *
     * @return array<string, mixed>
     */
    public function solverParameters(): array
    {
        return [
            'blade_kerf_mm' => $this->blade_kerf_mm, 'head_trim_mm' => $this->head_trim_mm, 'tail_trim_mm' => $this->tail_trim_mm,
            'clamp_grip_mm' => $this->clamp_grip_mm, 'part_spacing_mm' => $this->part_spacing_mm,
            'min_reusable_remnant_length_mm' => $this->min_reusable_remnant_length_mm, 'min_reusable_remnant_width_mm' => $this->min_reusable_remnant_width_mm,
            'min_reusable_remnant_height_mm' => $this->min_reusable_remnant_height_mm, 'remnant_priority_enabled' => $this->remnant_priority_enabled,
            'allow_90_deg_rotation' => $this->allow_90_deg_rotation, 'enforce_grain_direction' => $this->enforce_grain_direction,
        ];
    }
}
