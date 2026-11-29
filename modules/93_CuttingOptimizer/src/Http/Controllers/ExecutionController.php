<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Application\Commands\ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand;
use Modules\CuttingOptimizer\Application\Commands\ConfirmSingleCutStepCommand;
use Modules\CuttingOptimizer\Application\Commands\SolveCuttingStockOptimizationCommand;
use Modules\CuttingOptimizer\Application\Handlers\ConfirmCuttingPatternExecutionAndRegisterRemnantsHandler;
use Modules\CuttingOptimizer\Application\Handlers\ConfirmSingleCutStepHandler;
use Modules\CuttingOptimizer\Application\Handlers\SolveCuttingStockOptimizationHandler;
use Modules\CuttingOptimizer\Application\Queries\CuttingQueries;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Http\Requests\ActionRequest;
use Modules\CuttingOptimizer\Http\Requests\ConfirmPatternRequest;
use Modules\CuttingOptimizer\Http\Requests\SolveJobRequest;
use Modules\CuttingOptimizer\Http\Resources\JobResource;
use Modules\CuttingOptimizer\Http\Resources\PatternResource;
use Modules\CuttingOptimizer\Http\Resources\RemnantResource;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use OpenApi\Attributes as OA;

/**
 * Solve a job, list its patterns and execute them: whole pattern with remnant registration, or cut by cut with the thermal labels.
 */
final class ExecutionController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/solve', operationId: 'cuttingJobsSolve', summary: 'Run the 1D / 2D solver (remnant-first), reserve the remnants and persist patterns and metrics; simulate=true locks nothing', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Solved job')])]
    public function solve(SolveJobRequest $request, string $id, SolveCuttingStockOptimizationHandler $handler): JsonResponse
    {
        Gate::authorize('update', OptimizationJob::query()->findOrFail($id));
        $job = $handler->handle(new SolveCuttingStockOptimizationCommand($id, $request->has('simulate') ? $request->boolean('simulate') : null, (int) $request->integer('seed', 1)));

        return $this->successResponse(new JobResource($job), $this->message('job_solved'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}/patterns', operationId: 'cuttingPatternsIndex', summary: 'Patterns of a job with their placements', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Patterns')])]
    public function patterns(string $id, CuttingQueries $queries): JsonResponse
    {
        $job = $queries->job($id);
        Gate::authorize('view', $job);

        return $this->successResponse(PatternResource::collection($job->patterns), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/confirm', operationId: 'cuttingPatternsConfirm', summary: 'Execute a pattern: deduct the stock, register the reusable remnants with barcodes, mark the labels ready', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Executed pattern')])]
    public function confirmPattern(ConfirmPatternRequest $request, string $id, string $patternId, ConfirmCuttingPatternExecutionAndRegisterRemnantsHandler $handler): JsonResponse
    {
        Gate::authorize('update', Pattern::query()->findOrFail($patternId));
        $result = $handler->handle(new ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand($id, $patternId, $request->validated('location'), $request->validated('warehouse_id')));

        return $this->successResponse([
            'pattern' => new PatternResource($result['pattern']->load('placements')),
            'created_remnants' => RemnantResource::collection($result['created_remnants']),
            'piece_labels' => $result['piece_labels'],
            'remnant_labels' => $result['remnant_labels'],
        ], $this->message('pattern_executed'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/patterns/{patternId}/steps/{stepNumber}/confirm', operationId: 'cuttingPatternsStepConfirm', summary: 'Confirm one cut of the program and get the thermal labels of the pieces it releases', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Step labels')])]
    public function confirmStep(ActionRequest $request, string $id, string $patternId, int $stepNumber, ConfirmSingleCutStepHandler $handler): JsonResponse
    {
        Gate::authorize('update', Pattern::query()->findOrFail($patternId));
        $result = $handler->handle(new ConfirmSingleCutStepCommand($id, $patternId, $stepNumber));

        return $this->successResponse([
            'step_number' => $result['step_number'],
            'labels' => $result['labels'],
            'remaining_pieces' => $result['remaining_steps'],
            'execution_status' => $result['pattern']->execution_status->value,
        ], $this->message('step_confirmed'));
    }
}
