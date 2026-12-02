<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\ProductProfileService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\SaveProductProfileRequest;
use Modules\DangerousGoods\Http\Resources\ProductProfileResource;
use Modules\DangerousGoods\Models\ProductDangerousProfile;
use OpenApi\Attributes as OA;

/**
 * Dangerous goods, CLP / GHS / REACH and OPChim profile of a product.
 */
final class ProductProfileController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/products/{id}/dangerous-profile', operationId: 'productDangerousProfileShow', summary: 'Dangerous goods profile of a product (null when none is defined yet)', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function show(string $id, ProductProfileService $service): JsonResponse
    {
        Gate::authorize('viewAny', ProductDangerousProfile::class);
        $profile = $service->find($id);

        return $this->successResponse($profile === null ? null : new ProductProfileResource($profile), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/products/{id}/dangerous-profile', operationId: 'productDangerousProfileUpdate', summary: 'Create or change the ADR, UFI, Swiss RPC SZID, GHS and H / P data of a product', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Profile')])]
    public function update(SaveProductProfileRequest $request, string $id, ProductProfileService $service): JsonResponse
    {
        Gate::authorize('create', ProductDangerousProfile::class);

        return $this->successResponse(new ProductProfileResource($service->save($id, $request->validated(), $this->userId())), $this->message('profile_saved'));
    }
}
