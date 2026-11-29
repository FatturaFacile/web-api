<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\CuttingOptimizer\Application\Commands\SolveCuttingStockOptimizationCommand;
use Modules\CuttingOptimizer\Application\Services\CuttingPlanner;
use Modules\CuttingOptimizer\Application\Services\JobResetter;
use Modules\CuttingOptimizer\Application\Services\RemnantBarcodeGenerator;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Domain\Values\Piece;
use Modules\CuttingOptimizer\Domain\Values\SolveResult;
use Modules\CuttingOptimizer\Domain\Values\StockUnit;
use Modules\CuttingOptimizer\Models\DemandItem;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;
use Modules\CuttingOptimizer\Models\RemnantLot;

/**
 * Runs the solver of a job and persists patterns, placements, remnant reservations (never in a simulation) and the aggregate metrics: virgin stock
 * used, remnants reused, weighted yield / scrap / reusable remnant percentages and the estimated material cost (virgin stock + value of the
 * remnants consumed - value of the remnants created), next to the cost of cutting every piece from its own stock (the "before" figure).
 */
final class SolveCuttingStockOptimizationHandler
{
    public function __construct(private readonly CuttingPlanner $planner, private readonly RemnantBarcodeGenerator $barcodes, private readonly JobResetter $resetter) {}

    /**
     * @throws CuttingException job_not_found, job_not_open, no_demand, no_stock, too_many_pieces, thickness_mismatch
     */
    public function handle(SolveCuttingStockOptimizationCommand $command): OptimizationJob
    {
        $job = OptimizationJob::query()->find($command->jobId) ?? throw CuttingException::because('job_not_found', [], 404);

        if (! $job->status->isOpen()) {
            throw CuttingException::because('job_not_open', ['status' => $job->status->value]);
        }

        $items = $job->demandItems()->get();
        $plan = $this->planner->plan($job, $items, $command->seed);
        $simulate = $command->simulate ?? $job->simulation;

        return DB::transaction(function () use ($job, $items, $plan, $simulate): OptimizationJob {
            $this->resetter->clear($job);
            $this->persist($job, $items, $plan['result'], $plan['pieces'], $plan['stocks'], $simulate);

            return $job->refresh()->load(['patterns.placements', 'demandItems']);
        });
    }

    /**
     * @param  Collection<int, DemandItem>  $items
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    private function persist(OptimizationJob $job, Collection $items, SolveResult $result, array $pieces, array $stocks, bool $simulate): void
    {
        $linear = $job->optimization_type === OptimizationType::LINEAR_1D;
        $sequence = 1;
        $handed = [];
        $measureTotal = 0.0;
        $yield = 0.0;
        $scrap = 0.0;
        $reusable = 0.0;
        $cost = 0.0;
        $virgin = 0;
        $reused = 0;
        $allocated = [];

        foreach ($result->patterns as $solved) {
            /** @var StockUnit $stock */
            $stock = $solved['stock'];
            $measure = $linear ? $stock->length : $stock->area();
            $perMeasure = $stock->unitValuePerMeasure($linear);
            $specs = [];

            foreach ($solved['remnants'] as $remnant) {
                if (! $remnant['reusable']) {
                    continue;
                }

                $remMeasure = $linear ? $remnant['length'] : $remnant['length'] * $remnant['width'];
                $barcode = $this->barcodes->next($handed);
                $handed[] = $barcode;
                $specs[] = [
                    'barcode' => $barcode, 'kind' => $linear ? 'LINEAR' : 'SHEET', 'length_mm' => $remnant['length'], 'width_mm' => $remnant['width'] ?: $stock->width,
                    'thickness_mm' => $stock->thickness, 'x_mm' => $remnant['x'], 'y_mm' => $remnant['y'], 'defect_zones' => $remnant['defects'],
                    'unit_cost' => round($perMeasure * $remMeasure, 4),
                ];
            }

            $pattern = Pattern::query()->create([
                'job_id' => $job->id, 'sequence' => $sequence++, 'stock_source' => $stock->source,
                'stock_profile_id' => $stock->isRemnant() ? null : $stock->refId, 'remnant_lot_id' => $stock->isRemnant() ? $stock->refId : null,
                'stock_length_mm' => $stock->length, 'stock_width_mm' => $stock->width, 'stock_thickness_mm' => $stock->thickness, 'stock_unit_cost' => $stock->unitCost,
                'cut_sequence' => $solved['cuts'], 'leftover_zones' => $solved['remnants'], 'created_remnant_specs' => $specs, 'defect_zones' => $stock->defects,
                'yield_percent' => $solved['yield'], 'scrap_percent' => $solved['scrap'], 'reusable_remnant_percent' => $solved['reusable'],
                'execution_status' => ExecutionStatus::PENDING->value,
            ]);

            $rows = [];

            foreach ($solved['placements'] as $placement) {
                /** @var Piece $piece */
                $piece = $placement['piece'];
                $allocated[$piece->itemId] = ($allocated[$piece->itemId] ?? 0) + 1;
                $rows[] = [
                    'pattern_id' => $pattern->id, 'demand_item_id' => $piece->itemId, 'piece_index' => $piece->index, 'x_mm' => $placement['x'], 'y_mm' => $placement['y'],
                    'width_mm' => $placement['width'], 'height_mm' => $placement['height'], 'length_mm' => $placement['length'], 'rotation_deg' => $placement['rotation'],
                    'left_angle_deg' => $placement['left_angle'], 'right_angle_deg' => $placement['right_angle'], 'step_sequence' => $placement['step'],
                    'guillotine_stage' => $placement['stage'], 'outline_json' => $placement['outline'],
                ];
            }

            foreach ($rows as $row) {
                Placement::query()->create($row);
            }

            if ($stock->isRemnant()) {
                $reused++;
                $cost += $stock->unitCost;

                if (! $simulate) {
                    RemnantLot::query()->whereKey($stock->refId)->update(['status' => RemnantStatus::RESERVED->value, 'reserved_job_id' => $job->id]);
                }
            } else {
                $virgin++;
                $cost += $stock->unitCost;
            }

            $cost -= array_sum(array_column($specs, 'unit_cost'));
            $measureTotal += $measure;
            $yield += $solved['yield'] * $measure;
            $scrap += $solved['scrap'] * $measure;
            $reusable += $solved['reusable'] * $measure;
        }

        foreach ($items as $item) {
            $item->update(['allocated_quantity' => min($item->quantity, $allocated[$item->id] ?? 0)]);
        }

        $job->update([
            'status' => JobStatus::SOLVED->value, 'solved_at' => now(), 'simulation' => $simulate,
            'total_stock_used' => $virgin, 'existing_remnants_used' => $reused,
            'yield_percent' => $measureTotal > 0 ? round($yield / $measureTotal, 3) : 0, 'scrap_percent' => $measureTotal > 0 ? round($scrap / $measureTotal, 3) : 0,
            'reusable_remnant_percent' => $measureTotal > 0 ? round($reusable / $measureTotal, 3) : 0,
            'estimated_material_cost' => round(max(0.0, $cost), 4), 'baseline_material_cost' => round($this->baseline($job, $pieces, $stocks), 4),
            'unplaced_pieces' => count($result->unplaced),
        ]);
    }

    /**
     * Cost of cutting every piece from the cheapest virgin stock that holds it, one piece per stock item (no optimization).
     *
     * @param  list<Piece>  $pieces
     * @param  list<StockUnit>  $stocks
     */
    private function baseline(OptimizationJob $job, array $pieces, array $stocks): float
    {
        $virgin = array_values(array_filter($stocks, static fn (StockUnit $s): bool => ! $s->isRemnant()));
        $linear = $job->optimization_type === OptimizationType::LINEAR_1D;
        $total = 0.0;

        foreach ($pieces as $piece) {
            $best = null;

            foreach ($virgin as $stock) {
                $fits = $linear
                    ? $piece->length <= $stock->length - $job->head_trim_mm - $job->tail_trim_mm - $job->clamp_grip_mm
                    : ($piece->length <= $stock->length && $piece->width <= $stock->width) || ($piece->width <= $stock->length && $piece->length <= $stock->width);

                if ($fits && ($best === null || $stock->unitCost < $best)) {
                    $best = $stock->unitCost;
                }
            }

            $total += $best ?? 0.0;
        }

        return $total;
    }
}
