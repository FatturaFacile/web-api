<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\MultiBranch\Application\Handlers\ResolveGeographicPriceHandler;
use Modules\MultiBranch\Application\Queries\ResolveGeographicPriceQuery;
use Modules\MultiBranch\Application\Services\GeoPriceListService;
use Modules\MultiBranch\Http\Controllers\Concerns\InteractsWithMultiBranch;
use Modules\MultiBranch\Http\Requests\ListFilterRequest;
use Modules\MultiBranch\Http\Requests\ResolvePriceRequest;
use Modules\MultiBranch\Http\Requests\SaveGeoPriceListRequest;
use Modules\MultiBranch\Http\Requests\SyncOverridesRequest;
use Modules\MultiBranch\Http\Resources\GeoPriceListResource;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;
use OpenApi\Attributes as OA;

/**
 * Geographic / regional price lists, their item overrides and the price simulator.
 */
final class GeoPriceListController extends Controller
{
    use ApiResponse;
    use InteractsWithMultiBranch;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/multi-branch/geo-price-lists', operationId: 'multiBranchGeoPriceListsIndex', summary: 'Geographic price lists', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Price lists')])]
    public function index(ListFilterRequest $request, GeoPriceListService $service): JsonResponse
    {
        Gate::authorize('viewAny', GeographicRegionalPriceList::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), GeoPriceListResource::class);
    }

    #[OA\Post(path: '/api/v1/multi-branch/geo-price-lists', operationId: 'multiBranchGeoPriceListsStore', summary: 'Create a geographic price list', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 201, description: 'Price list')])]
    public function store(SaveGeoPriceListRequest $request, GeoPriceListService $service): JsonResponse
    {
        Gate::authorize('create', GeographicRegionalPriceList::class);

        return $this->createdResponse(new GeoPriceListResource($service->create($request->validated(), $this->userId())), $this->message('price_list_saved'));
    }

    #[OA\Post(path: '/api/v1/multi-branch/geo-price-lists/resolve-price', operationId: 'multiBranchGeoPriceListsResolve', summary: 'Resolve the price of a product for a destination and a branch', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Resolved price')])]
    public function resolve(ResolvePriceRequest $request, ResolveGeographicPriceHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', GeographicRegionalPriceList::class);
        $data = $request->validated();

        $price = $handler->handle(new ResolveGeographicPriceQuery(
            productId: $data['product_id'],
            quantity: (float) $data['quantity'],
            date: $data['date'] ?? now()->toDateString(),
            country: $data['country'] ?? null,
            canton: $data['canton'] ?? null,
            region: $data['region'] ?? null,
            province: $data['province'] ?? null,
            branchId: $data['branch_id'] ?? null,
            currency: $data['currency'] ?? null,
            weightKg: isset($data['weight_kg']) ? (float) $data['weight_kg'] : null,
            priceListId: $data['price_list_id'] ?? null,
        ));

        return $this->successResponse($price->toArray(), $this->message('price_resolved'));
    }

    #[OA\Get(path: '/api/v1/multi-branch/geo-price-lists/{id}', operationId: 'multiBranchGeoPriceListsShow', summary: 'A geographic price list with its item overrides', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function show(string $id, GeoPriceListService $service): JsonResponse
    {
        $list = $service->find($id);
        Gate::authorize('view', $list);

        return $this->successResponse(new GeoPriceListResource($list), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/geo-price-lists/{id}', operationId: 'multiBranchGeoPriceListsUpdate', summary: 'Change a geographic price list', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function update(SaveGeoPriceListRequest $request, string $id, GeoPriceListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GeoPriceListResource($service->update($id, $request->validated())), $this->message('price_list_saved'));
    }

    #[OA\Delete(path: '/api/v1/multi-branch/geo-price-lists/{id}', operationId: 'multiBranchGeoPriceListsDestroy', summary: 'Delete a geographic price list', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, GeoPriceListService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('price_list_deleted'));
    }

    #[OA\Put(path: '/api/v1/multi-branch/geo-price-lists/{id}/overrides', operationId: 'multiBranchGeoPriceListsOverrides', summary: 'Replace the item overrides of a price list', security: self::SECURITY, tags: ['Multi-branch'], responses: [new OA\Response(response: 200, description: 'Price list')])]
    public function overrides(SyncOverridesRequest $request, string $id, GeoPriceListService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new GeoPriceListResource($service->syncOverrides($id, $request->validated('overrides'))), $this->message('price_list_saved'));
    }
}
