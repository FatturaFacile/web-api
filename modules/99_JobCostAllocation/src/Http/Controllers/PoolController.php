<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\JobCostAllocation\Application\Commands\ConfigureDriverWeightsCommand;
use Modules\JobCostAllocation\Application\Commands\CreateCostAllocationPoolCommand;
use Modules\JobCostAllocation\Application\Commands\UpdateCostAllocationPoolCommand;
use Modules\JobCostAllocation\Application\Handlers\DriverWeightsHandler;
use Modules\JobCostAllocation\Application\Handlers\PoolHandler;
use Modules\JobCostAllocation\Application\Queries\JobCostReadModel;
use Modules\JobCostAllocation\Http\Requests\ConfigureDriverWeightsRequest;
use Modules\JobCostAllocation\Http\Requests\SavePoolRequest;
use Modules\JobCostAllocation\Http\Resources\PoolResource;
use Modules\JobCostAllocation\Models\CostAllocationPool;
use OpenApi\Attributes as OA;

/**
 * Overhead cost pools, their allocation keys and the manual driver bases of a period.
 */
final class PoolController extends Controller
{
    use ApiResponse;
    use InteractsWithJobCostAllocation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/job-cost-allocation/pools', operationId: 'jobCostPoolsIndex', summary: 'Overhead cost pools', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Pools')])]
    public function index(Request $request, JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('viewAny', CostAllocationPool::class);

        $filters = [
            'cost_tier' => $request->query('cost_tier'),
            'is_active' => $request->has('is_active') ? $request->boolean('is_active') : null,
        ];

        return $this->paged($read->pools($filters, $this->perPage(100)), PoolResource::class);
    }

    #[OA\Post(path: '/api/v1/job-cost-allocation/pools', operationId: 'jobCostPoolsStore', summary: 'Create an overhead cost pool', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 201, description: 'Pool')])]
    public function store(SavePoolRequest $request, PoolHandler $handler): JsonResponse
    {
        Gate::authorize('create', CostAllocationPool::class);

        $pool = $handler->create(new CreateCostAllocationPoolCommand($request->validated(), $this->userId()));

        return $this->createdResponse(new PoolResource($pool), $this->message('pool_saved'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/pools/{id}', operationId: 'jobCostPoolsShow', summary: 'An overhead cost pool', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function show(string $id, PoolHandler $handler): JsonResponse
    {
        $pool = $handler->find($id);
        Gate::authorize('view', $pool);

        return $this->successResponse(new PoolResource($pool), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/job-cost-allocation/pools/{id}', operationId: 'jobCostPoolsUpdate', summary: 'Change an overhead cost pool', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Pool')])]
    public function update(SavePoolRequest $request, string $id, PoolHandler $handler): JsonResponse
    {
        Gate::authorize('update', $handler->find($id));

        $pool = $handler->update(new UpdateCostAllocationPoolCommand($id, $request->validated(), $this->userId()));

        return $this->successResponse(new PoolResource($pool), $this->message('pool_saved'));
    }

    #[OA\Delete(path: '/api/v1/job-cost-allocation/pools/{id}', operationId: 'jobCostPoolsDestroy', summary: 'Delete a pool that has no postings', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PoolHandler $handler): JsonResponse
    {
        Gate::authorize('delete', $handler->find($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('pool_deleted'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/pools/{id}/driver-weights', operationId: 'jobCostDriverWeightsShow', summary: 'Manual driver bases of a pool for a period', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Bases')])]
    public function weights(Request $request, string $id, PoolHandler $handler, JobCostReadModel $read): JsonResponse
    {
        $pool = $handler->find($id);
        Gate::authorize('view', $pool);

        return $this->successResponse(
            $read->manualWeights($pool->id, (int) $request->query('year', (string) now()->year), (int) $request->query('month', (string) now()->month)),
            $this->message('loaded'),
        );
    }

    #[OA\Put(path: '/api/v1/job-cost-allocation/pools/{id}/driver-weights', operationId: 'jobCostDriverWeightsUpdate', summary: 'Set the manual driver bases of a pool for a period', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Normalised weights')])]
    public function configureWeights(ConfigureDriverWeightsRequest $request, string $id, PoolHandler $pools, DriverWeightsHandler $handler): JsonResponse
    {
        Gate::authorize('update', $pools->find($id));

        $data = $request->validated();
        $result = $handler->handle(new ConfigureDriverWeightsCommand($id, (int) $data['year'], (int) $data['month'], $data['bases'], $this->userId()));

        return $this->successResponse($result, $this->message('weights_saved'));
    }
}
