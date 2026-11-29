<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CuttingOptimizer\Application\Commands\ConfirmSingleCutStepCommand;
use Modules\CuttingOptimizer\Application\Services\LabelPayloadBuilder;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\Placement;

/**
 * Step by step machine execution: one cut of the program is confirmed (in order) and the thermal labels of the pieces it releases are returned.
 */
final class ConfirmSingleCutStepHandler
{
    public function __construct(private readonly LabelPayloadBuilder $labels) {}

    /**
     * @return array{pattern: Pattern, step_number: int, labels: list<array<string, mixed>>, remaining_steps: int}
     *
     * @throws CuttingException job_not_found, pattern_not_found, step_not_found, job_not_executable, job_is_simulation, pattern_already_executed, previous_step_pending, step_already_confirmed
     */
    public function handle(ConfirmSingleCutStepCommand $command): array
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

            $steps = array_column($pattern->cut_sequence ?? [], 'sequence');

            if (! in_array($command->stepNumber, $steps, true)) {
                throw CuttingException::because('step_not_found', ['step' => $command->stepNumber], 404);
            }

            $placements = Placement::query()->where('pattern_id', $pattern->id)->with('demandItem')->get();

            if ($placements->contains(fn (Placement $pl): bool => $pl->step_sequence < $command->stepNumber && ! $pl->cut_confirmed)) {
                throw CuttingException::because('previous_step_pending', ['step' => $command->stepNumber]);
            }

            $released = $placements->filter(fn (Placement $pl): bool => $pl->step_sequence === $command->stepNumber);

            if ($released->isNotEmpty() && $released->every(fn (Placement $pl): bool => $pl->cut_confirmed)) {
                throw CuttingException::because('step_already_confirmed', ['step' => $command->stepNumber]);
            }

            $now = now();

            foreach ($released as $placement) {
                $placement->update(['cut_confirmed' => true, 'cut_confirmed_at' => $now, 'label_ready_at' => $now]);
            }

            if ($pattern->execution_status === ExecutionStatus::PENDING) {
                $pattern->update(['execution_status' => ExecutionStatus::IN_PROGRESS->value]);
            }

            $remaining = Placement::query()->where('pattern_id', $pattern->id)->where('cut_confirmed', false)->count();

            return [
                'pattern' => $pattern->refresh(),
                'step_number' => $command->stepNumber,
                'labels' => $released->map(fn (Placement $pl): array => $this->labels->forPlacement($job, $pattern, $pl))->values()->all(),
                'remaining_steps' => $remaining,
            ];
        });
    }
}
