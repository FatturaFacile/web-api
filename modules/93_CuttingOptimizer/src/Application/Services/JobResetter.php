<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Services;

use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;
use Modules\CuttingOptimizer\Models\RemnantLot;

/**
 * Throws away the solution of a job: the reserved remnants are released and the patterns with their placements deleted.
 */
final class JobResetter
{
    public function clear(OptimizationJob $job): void
    {
        RemnantLot::query()->where('reserved_job_id', $job->id)->where('status', RemnantStatus::RESERVED->value)
            ->update(['status' => RemnantStatus::AVAILABLE->value, 'reserved_job_id' => null]);

        $patternIds = Pattern::withTrashed()->where('job_id', $job->id)->pluck('id')->all();

        if ($patternIds !== []) {
            Placement::withTrashed()->whereIn('pattern_id', $patternIds)->forceDelete();
            Pattern::withTrashed()->whereIn('id', $patternIds)->forceDelete();
        }
    }

    /**
     * Back to Draft with zeroed metrics (a solved job whose input changed).
     */
    public function reopen(OptimizationJob $job): void
    {
        if ($job->status !== JobStatus::SOLVED) {
            return;
        }

        $this->clear($job);
        $job->demandItems()->update(['allocated_quantity' => 0]);
        $job->update([
            'status' => JobStatus::DRAFT->value, 'solved_at' => null, 'total_stock_used' => 0, 'existing_remnants_used' => 0, 'yield_percent' => 0,
            'scrap_percent' => 0, 'reusable_remnant_percent' => 0, 'estimated_material_cost' => 0, 'baseline_material_cost' => 0, 'unplaced_pieces' => 0,
        ]);
    }
}
