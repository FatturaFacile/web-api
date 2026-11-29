<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CuttingOptimizer\Application\Commands\ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand;
use Modules\CuttingOptimizer\Application\Services\LabelPayloadBuilder;
use Modules\CuttingOptimizer\Application\Services\RemnantBarcodeGenerator;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Events\CuttingPatternExecuted;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * Executes a pattern: consumes the virgin bar / sheet (the available quantity of the stock profile) or the reserved remnant, confirms every cut,
 * registers the reusable remnants as new WMS lots with their barcodes and lineage, marks the piece labels ready and announces the pieces cut for
 * each production order. The job becomes PartiallyExecuted, or Executed when every pattern is done.
 */
final class ConfirmCuttingPatternExecutionAndRegisterRemnantsHandler
{
    public function __construct(private readonly LabelPayloadBuilder $labels, private readonly RemnantBarcodeGenerator $barcodes) {}

    /**
     * @return array{pattern: Pattern, created_remnants: list<RemnantLot>, piece_labels: list<array<string, mixed>>, remnant_labels: list<array<string, mixed>>}
     *
     * @throws CuttingException job_not_found, pattern_not_found, job_not_executable, job_is_simulation, pattern_already_executed, stock_unavailable
     */
    public function handle(ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $job = OptimizationJob::query()->find($command->jobId) ?? throw CuttingException::because('job_not_found', [], 404);
            $pattern = Pattern::query()->where('job_id', $job->id)->find($command->patternId) ?? throw CuttingException::because('pattern_not_found', [], 404);

            if (! in_array($job->status, [JobStatus::SOLVED, JobStatus::PARTIALLY_EXECUTED], true)) {
                throw CuttingException::because('job_not_executable', ['status' => $job->status->value]);
            }

            if ($job->simulation) {
                throw CuttingException::because('job_is_simulation');
            }

            if ($pattern->execution_status === ExecutionStatus::EXECUTED) {
                throw CuttingException::because('pattern_already_executed');
            }

            $this->consumeStock($pattern);

            $now = now();
            $placements = Placement::query()->where('pattern_id', $pattern->id)->with('demandItem')->orderBy('step_sequence')->get();
            $byOrder = [];

            foreach ($placements as $placement) {
                $placement->update(['cut_confirmed' => true, 'cut_confirmed_at' => $placement->cut_confirmed_at ?? $now, 'label_ready_at' => $placement->label_ready_at ?? $now]);
                $item = $placement->demandItem;

                if ($item !== null && $item->source_type === SourceType::PRODUCTION_ORDER && $item->source_id !== null) {
                    $byOrder[$item->source_id] = ($byOrder[$item->source_id] ?? 0) + 1;
                }
            }

            $created = $this->registerRemnants($job, $pattern, $command);
            $pattern->update(['execution_status' => ExecutionStatus::EXECUTED->value, 'executed_at' => $now]);

            $pending = Pattern::query()->where('job_id', $job->id)->where('execution_status', '!=', ExecutionStatus::EXECUTED->value)->exists();
            $job->update($pending ? ['status' => JobStatus::PARTIALLY_EXECUTED->value] : ['status' => JobStatus::EXECUTED->value, 'executed_at' => $now]);

            CuttingPatternExecuted::dispatch($job->id, $pattern->id, $byOrder, array_map(static fn (RemnantLot $lot): string => $lot->id, $created));

            $pattern->refresh();

            return [
                'pattern' => $pattern,
                'created_remnants' => $created,
                'piece_labels' => $placements->map(fn (Placement $pl): array => $this->labels->forPlacement($job, $pattern, $pl))->all(),
                'remnant_labels' => array_map(fn (array $spec): array => $this->labels->forRemnant($job, $pattern, $spec), $pattern->created_remnant_specs ?? []),
            ];
        });
    }

    private function consumeStock(Pattern $pattern): void
    {
        if ($pattern->remnant_lot_id !== null) {
            $lot = RemnantLot::query()->find($pattern->remnant_lot_id);

            if ($lot === null || ! in_array($lot->status, [RemnantStatus::RESERVED, RemnantStatus::AVAILABLE], true)) {
                throw CuttingException::because('stock_unavailable');
            }

            $lot->update(['status' => RemnantStatus::CONSUMED->value]);

            return;
        }

        $profile = $pattern->stock_profile_id === null ? null : StockProfile::query()->find($pattern->stock_profile_id);

        if ($profile === null) {
            return;
        }

        if ($profile->available_quantity !== null) {
            if ($profile->available_quantity < 1) {
                throw CuttingException::because('stock_unavailable');
            }

            $profile->update(['available_quantity' => $profile->available_quantity - 1]);
        }
    }

    /**
     * @return list<RemnantLot>
     */
    private function registerRemnants(OptimizationJob $job, Pattern $pattern, ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand $command): array
    {
        $created = [];
        $specs = $pattern->created_remnant_specs ?? [];

        foreach ($specs as $i => $spec) {
            $barcode = (string) ($spec['barcode'] ?? '');

            if ($barcode === '' || RemnantLot::withTrashed()->where('barcode', $barcode)->exists()) {
                $barcode = $this->barcodes->next();
            }

            $lot = RemnantLot::query()->create([
                'barcode' => $barcode, 'kind' => (string) ($spec['kind'] ?? StockKind::LINEAR->value), 'stock_profile_id' => $pattern->stock_profile_id,
                'material' => $job->material, 'alloy' => $job->alloy, 'finish' => $job->finish, 'color' => $job->color,
                'length_mm' => $spec['length_mm'], 'width_mm' => $spec['width_mm'] ?? 0, 'thickness_mm' => $spec['thickness_mm'] ?? 0,
                'defect_zones' => $spec['defect_zones'] ?? [], 'location' => $command->location, 'warehouse_id' => $command->warehouseId,
                'unit_cost' => $spec['unit_cost'] ?? 0, 'status' => RemnantStatus::AVAILABLE->value, 'parent_pattern_id' => $pattern->id,
            ]);
            $specs[$i]['barcode'] = $lot->barcode;
            $specs[$i]['remnant_lot_id'] = $lot->id;
            $specs[$i]['location'] = $command->location;
            $created[] = $lot;
        }

        $pattern->update(['created_remnant_specs' => $specs]);

        return $created;
    }
}
