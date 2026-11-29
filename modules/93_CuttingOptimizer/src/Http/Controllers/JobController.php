<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Application\Handlers\JobHandler;
use Modules\CuttingOptimizer\Application\Queries\CuttingQueries;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Http\Requests\ActionRequest;
use Modules\CuttingOptimizer\Http\Requests\SaveJobRequest;
use Modules\CuttingOptimizer\Http\Resources\JobResource;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use OpenApi\Attributes as OA;

/**
 * Optimization jobs: list, create, read with the solution, change, cancel and delete.
 */
final class JobController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs', operationId: 'cuttingJobsIndex', summary: 'Cutting optimization jobs (filters: status, optimization_type, search)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Jobs')])]
    public function index(CuttingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OptimizationJob::class);

        return $this->paged($queries->jobs($this->filters(), $this->perPage()), JobResource::class);
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs', operationId: 'cuttingJobsStore', summary: 'Create a job with its parameters and optional demand items', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 201, description: 'Job')])]
    public function store(SaveJobRequest $request, JobHandler $handler): JsonResponse
    {
        Gate::authorize('create', OptimizationJob::class);

        return $this->createdResponse(new JobResource($handler->create($request->validated(), $this->userId())), $this->message('job_saved'));
    }

    #[OA\Get(path: '/api/v1/manufacturing/cutting-jobs/{id}', operationId: 'cuttingJobsShow', summary: 'A job with its demand items, patterns and placements', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Job')])]
    public function show(string $id, CuttingQueries $queries): JsonResponse
    {
        $job = $queries->job($id);
        Gate::authorize('view', $job);

        return $this->successResponse(new JobResource($job), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/manufacturing/cutting-jobs/{id}', operationId: 'cuttingJobsUpdate', summary: 'Change a job (a solved job goes back to Draft)', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Job')])]
    public function update(SaveJobRequest $request, string $id, JobHandler $handler): JsonResponse
    {
        Gate::authorize('update', OptimizationJob::query()->findOrFail($id));

        return $this->successResponse(new JobResource($handler->update($id, $request->validated())), $this->message('job_saved'));
    }

    #[OA\Post(path: '/api/v1/manufacturing/cutting-jobs/{id}/cancel', operationId: 'cuttingJobsCancel', summary: 'Cancel a job and release its remnant reservations', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Job')])]
    public function cancel(ActionRequest $request, string $id, JobHandler $handler): JsonResponse
    {
        Gate::authorize('update', OptimizationJob::query()->findOrFail($id));

        return $this->successResponse(new JobResource($handler->cancel($id)), $this->message('job_cancelled'));
    }

    #[OA\Delete(path: '/api/v1/manufacturing/cutting-jobs/{id}', operationId: 'cuttingJobsDestroy', summary: 'Delete a job that was not executed', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, JobHandler $handler): JsonResponse
    {
        Gate::authorize('delete', OptimizationJob::query()->findOrFail($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('job_deleted'));
    }
}
