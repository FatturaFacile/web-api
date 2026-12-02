<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\TransferPricing\Application\Services\BenchmarkService;
use Modules\TransferPricing\Http\Controllers\Concerns\InteractsWithTransferPricing;
use Modules\TransferPricing\Http\Requests\ActionRequest;
use Modules\TransferPricing\Http\Requests\SaveBenchmarkRequest;
use Modules\TransferPricing\Http\Resources\BenchmarkResource;
use Modules\TransferPricing\Models\BenchmarkCorridor;
use OpenApi\Attributes as OA;

/**
 * OECD benchmark studies (interquartile ranges).
 */
final class BenchmarkController extends Controller
{
    use ApiResponse;
    use InteractsWithTransferPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/transfer-pricing/benchmarks', operationId: 'transferPricingBenchmarksIndex', summary: 'List the benchmark corridors (shared reference studies and own studies)', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Benchmarks')])]
    public function index(BenchmarkService $service): JsonResponse
    {
        Gate::authorize('viewAny', BenchmarkCorridor::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), BenchmarkResource::class);
    }

    #[OA\Post(path: '/api/v1/transfer-pricing/benchmarks', operationId: 'transferPricingBenchmarksStore', summary: 'Register a benchmark study', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 201, description: 'Benchmark')])]
    public function store(SaveBenchmarkRequest $request, BenchmarkService $service): JsonResponse
    {
        Gate::authorize('create', BenchmarkCorridor::class);

        return $this->createdResponse(new BenchmarkResource($service->create($request->validated(), $this->userId())), $this->message('benchmark_saved'));
    }

    #[OA\Put(path: '/api/v1/transfer-pricing/benchmarks/{id}', operationId: 'transferPricingBenchmarksUpdate', summary: 'Change an own benchmark study', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Benchmark')])]
    public function update(SaveBenchmarkRequest $request, string $id, BenchmarkService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new BenchmarkResource($service->update($id, $request->validated(), $this->userId())), $this->message('benchmark_saved'));
    }

    #[OA\Delete(path: '/api/v1/transfer-pricing/benchmarks/{id}', operationId: 'transferPricingBenchmarksDestroy', summary: 'Delete an own benchmark study', security: self::SECURITY, tags: ['Transfer pricing'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(ActionRequest $request, string $id, BenchmarkService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('benchmark_deleted'));
    }
}
