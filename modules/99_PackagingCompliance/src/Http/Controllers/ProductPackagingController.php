<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Services\ProductPackagingService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\EstimatePackagingRequest;
use Modules\PackagingCompliance\Http\Requests\SaveProductPackagingRequest;
use Modules\PackagingCompliance\Http\Resources\ProductSpecResource;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;
use OpenApi\Attributes as OA;

/**
 * Multi level packaging and environmental profile of a product.
 */
final class ProductPackagingController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/products/{id}/packaging-spec', operationId: 'productPackagingSpecShow', summary: 'Packaging levels of a product', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Levels')])]
    public function show(string $id, ProductPackagingService $service): JsonResponse
    {
        Gate::authorize('viewAny', ProductPackagingSpec::class);

        return $this->successResponse(['product_id' => $id, 'levels' => ProductSpecResource::collection($service->levels($id))], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/products/{id}/packaging-spec', operationId: 'productPackagingSpecUpdate', summary: 'Replace the packaging levels of a product', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Levels')])]
    public function update(SaveProductPackagingRequest $request, string $id, ProductPackagingService $service): JsonResponse
    {
        Gate::authorize('create', ProductPackagingSpec::class);

        return $this->successResponse(['product_id' => $id, 'levels' => ProductSpecResource::collection($service->save($id, $request->validated('levels'), $this->userId()))], $this->message('spec_saved'));
    }

    #[OA\Post(path: '/api/v1/packaging/estimate', operationId: 'packagingEstimate', summary: 'Estimate the packaging weight and the contribution of a quantity of a product', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Estimate')])]
    public function estimate(EstimatePackagingRequest $request, ProductPackagingService $service): JsonResponse
    {
        Gate::authorize('viewAny', ProductPackagingSpec::class);
        $data = $request->validated();

        return $this->successResponse(
            $service->estimate((string) $data['product_id'], (string) $data['quantity'], $data['contact_id'] ?? null, $data['date'] ?? null, $data['levels'] ?? null),
            $this->message('estimated'),
        );
    }
}
