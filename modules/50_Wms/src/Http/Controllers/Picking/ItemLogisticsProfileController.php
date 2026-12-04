<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Inventory\Models\StockItem;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\ItemLogisticsProfileRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Resources\Picking\ItemLogisticsProfileResource;
use Modules\Wms\Models\WmsItemLogisticsProfile;
use Modules\Wms\Picking\Services\ItemLogisticsProfileService;
use OpenApi\Attributes as OA;

/**
 * Dimensions and stackability of the stock items, the input of the cartonization and of the pallet building.
 */
final class ItemLogisticsProfileController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly ItemLogisticsProfileService $service) {}

    #[OA\Get(path: '/api/v1/wms/packing/item-profiles', operationId: 'listWmsItemLogisticsProfiles', description: 'Stock items with their logistic profile (dimensions in centimeters, stackability). Filters: search, missing (only items without complete dimensions).', summary: 'List item logistic profiles', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Items with their profile'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsItemLogisticsProfile::class);
        $filters = $request->validated();

        return ItemLogisticsProfileResource::collection($this->service->paginate($this->tenantId(), $filters['search'] ?? null, $request->boolean('missing') ?: null, $this->perPage()));
    }

    #[OA\Put(path: '/api/v1/wms/packing/item-profiles/{id}', operationId: 'saveWmsItemLogisticsProfile', description: 'Sets the dimensions and stackability of a stock item (the id is the stock item id). Length, width and height are given together.', summary: 'Save an item logistic profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Profile saved'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(ItemLogisticsProfileRequest $request, string $id): ItemLogisticsProfileResource
    {
        $item = StockItem::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('update', new WmsItemLogisticsProfile(['tenant_id' => $item->tenant_id]));
        $profile = $this->service->save($item, $request->validated());

        return new ItemLogisticsProfileResource(['item' => $item, 'profile' => $profile]);
    }

    #[OA\Delete(path: '/api/v1/wms/packing/item-profiles/{id}', operationId: 'resetWmsItemLogisticsProfile', description: 'Removes the logistic profile of a stock item (the id is the stock item id).', summary: 'Reset an item logistic profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Profile removed'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $item = StockItem::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        $this->authorize('delete', new WmsItemLogisticsProfile(['tenant_id' => $item->tenant_id]));
        $this->service->reset($item);

        return response()->noContent();
    }
}
