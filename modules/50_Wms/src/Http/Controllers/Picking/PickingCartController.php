<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PickingCartRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Resources\Picking\PickingCartResource;
use Modules\Wms\Models\PickingCart;
use Modules\Wms\Picking\Services\PickingCartService;
use OpenApi\Attributes as OA;

/**
 * Multi-compartment picking carts of the active company.
 */
final class PickingCartController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PickingCartService $service) {}

    #[OA\Get(path: '/api/v1/wms/picking/carts', operationId: 'listPickingCarts', description: 'Picking carts with their compartments. Filters: warehouse_id, status, search.', summary: 'List picking carts', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Picking carts'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PickingCart::class);
        $filters = $request->validated();

        return PickingCartResource::collection(
            PickingCart::query()
                ->with(['warehouse:id,code,name', 'slots'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("(LOWER(COALESCE(code, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(barcode, '')) LIKE ? ESCAPE '!')", [$term, $term]);
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/picking/carts', operationId: 'storePickingCart', description: 'Creates a cart and one scannable compartment per slot.', summary: 'Create a picking cart', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 201, description: 'Cart created'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(PickingCartRequest $request): JsonResponse
    {
        $this->authorize('create', PickingCart::class);

        return (new PickingCartResource($this->service->create($this->tenantId(), $request->validated())->load('warehouse:id,code,name')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/picking/carts/{id}', operationId: 'showPickingCart', description: 'Return a picking cart with its compartments.', summary: 'Show a picking cart', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Cart'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PickingCartResource
    {
        $cart = PickingCart::query()->with(['warehouse:id,code,name', 'slots'])->findOrFail($id);
        $this->authorize('view', $cart);

        return new PickingCartResource($cart);
    }

    #[OA\Put(path: '/api/v1/wms/picking/carts/{id}', operationId: 'updatePickingCart', description: 'Changes a cart that is not in use; the compartments follow the slot count, code and barcode.', summary: 'Update a picking cart', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Cart updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(PickingCartRequest $request, string $id): PickingCartResource
    {
        $cart = PickingCart::query()->findOrFail($id);
        $this->authorize('update', $cart);

        return new PickingCartResource($this->service->update($cart, $request->validated())->load('warehouse:id,code,name'));
    }

    #[OA\Delete(path: '/api/v1/wms/picking/carts/{id}', operationId: 'deletePickingCart', description: 'Deletes a cart that is not in use, with its compartments.', summary: 'Delete a picking cart', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Cart deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $cart = PickingCart::query()->findOrFail($id);
        $this->authorize('delete', $cart);
        $this->service->delete($cart);

        return response()->noContent();
    }
}
