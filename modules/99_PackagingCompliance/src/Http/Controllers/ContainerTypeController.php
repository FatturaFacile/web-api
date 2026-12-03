<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Services\ContainerTypeService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\SaveContainerTypeRequest;
use Modules\PackagingCompliance\Http\Resources\ContainerTypeResource;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use OpenApi\Attributes as OA;

/**
 * Master of the returnable containers.
 */
final class ContainerTypeController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/packaging/container-types', operationId: 'packagingContainersIndex', summary: 'Returnable container types', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Container types')])]
    public function index(Request $request, ContainerTypeService $service): JsonResponse
    {
        Gate::authorize('viewAny', ReturnableContainerType::class);

        return $this->paged($service->paginate($request->only(['container_type', 'is_active', 'q']), $this->perPage()), ContainerTypeResource::class);
    }

    #[OA\Post(path: '/api/v1/packaging/container-types', operationId: 'packagingContainersStore', summary: 'Add a returnable container type', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 201, description: 'Container type')])]
    public function store(SaveContainerTypeRequest $request, ContainerTypeService $service): JsonResponse
    {
        Gate::authorize('create', ReturnableContainerType::class);

        return $this->createdResponse(new ContainerTypeResource($service->create($request->validated(), $this->userId())), $this->message('container_saved'));
    }

    #[OA\Put(path: '/api/v1/packaging/container-types/{id}', operationId: 'packagingContainersUpdate', summary: 'Change a returnable container type', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Container type')])]
    public function update(SaveContainerTypeRequest $request, string $id, ContainerTypeService $service): JsonResponse
    {
        Gate::authorize('create', ReturnableContainerType::class);

        return $this->successResponse(new ContainerTypeResource($service->update($id, $request->validated())), $this->message('container_saved'));
    }

    #[OA\Delete(path: '/api/v1/packaging/container-types/{id}', operationId: 'packagingContainersDestroy', summary: 'Delete a returnable container type that was never used', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ContainerTypeService $service): JsonResponse
    {
        Gate::authorize('create', ReturnableContainerType::class);
        $service->delete($id);

        return $this->successResponse(null, $this->message('container_deleted'));
    }
}
