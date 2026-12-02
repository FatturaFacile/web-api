<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Services\SparePartService;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\ListFilterRequest;
use Modules\Cmms\Http\Requests\SaveSparePartRequest;
use Modules\Cmms\Http\Resources\SparePartResource;
use Modules\Cmms\Models\CmmsSparePart;
use OpenApi\Attributes as OA;

/**
 * Critical spare parts of the assets with their stock health.
 */
final class SparePartController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/spare-parts', operationId: 'cmmsSparePartsIndex', summary: 'Spare parts with on hand stock and health (ok, low, critical)', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Spare parts')])]
    public function index(ListFilterRequest $request, SparePartService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsSparePart::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage(), max(1, (int) $request->query('page', 1))), SparePartResource::class);
    }

    #[OA\Post(path: '/api/v1/cmms/spare-parts', operationId: 'cmmsSparePartsStore', summary: 'Add a spare part to the bill of materials of an asset', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Spare part')])]
    public function store(SaveSparePartRequest $request, SparePartService $service): JsonResponse
    {
        Gate::authorize('create', CmmsSparePart::class);
        $data = $request->validated();
        $assetId = (string) $data['asset_id'];
        unset($data['asset_id']);

        return $this->createdResponse(new SparePartResource($service->create($assetId, $data, $this->userId())), $this->message('spare_part_saved'));
    }

    #[OA\Put(path: '/api/v1/cmms/spare-parts/{id}', operationId: 'cmmsSparePartsUpdate', summary: 'Change the thresholds of a spare part', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Spare part')])]
    public function update(SaveSparePartRequest $request, string $id, SparePartService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new SparePartResource($service->update($id, $request->validated())), $this->message('spare_part_saved'));
    }

    #[OA\Delete(path: '/api/v1/cmms/spare-parts/{id}', operationId: 'cmmsSparePartsDestroy', summary: 'Remove a spare part from the bill of materials', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, SparePartService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('spare_part_deleted'));
    }
}
