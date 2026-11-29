<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Exceptions\BusinessRuleException;
use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Enterprise\Models\WmsCarrierService;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\CarrierServiceRequest;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use Modules\Wms\Http\Resources\Enterprise\CarrierServiceResource;
use OpenApi\Attributes as OA;

/**
 * Carrier service levels (cut-off, volumetric divisor, tracking URL, rate card) of the active company.
 */
final class CarrierServiceController extends Controller
{
    use InteractsWithWms;

    #[OA\Get(path: '/api/v1/wms/carrier-services', operationId: 'listWmsCarrierServices', description: 'Carrier service levels. Filters: shipping_carrier_id, search.', summary: 'List carrier services', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 200, description: 'Carrier services'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(EnterpriseFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsCarrierService::class);
        $filters = $request->validated();

        return CarrierServiceResource::collection(
            WmsCarrierService::query()
                ->with('carrier:id,code,name')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['shipping_carrier_id']), static fn ($query) => $query->where('shipping_carrier_id', $filters['shipping_carrier_id']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(name) LIKE ?', [$needle]));
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/carrier-services', operationId: 'storeWmsCarrierService', description: 'Creates a service level of a carrier.', summary: 'Create a carrier service', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 201, description: 'Carrier service created'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(CarrierServiceRequest $request): JsonResponse
    {
        $this->authorize('create', WmsCarrierService::class);
        $service = WmsCarrierService::query()->create([...$request->validated(), 'tenant_id' => $this->tenantId()]);

        return (new CarrierServiceResource($service->load('carrier:id,code,name')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/carrier-services/{id}', operationId: 'showWmsCarrierService', description: 'A carrier service with its rate card.', summary: 'Show a carrier service', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Carrier service'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): CarrierServiceResource
    {
        $service = WmsCarrierService::query()->with('carrier:id,code,name')->findOrFail($id);
        $this->authorize('view', $service);

        return new CarrierServiceResource($service);
    }

    #[OA\Put(path: '/api/v1/wms/carrier-services/{id}', operationId: 'updateWmsCarrierService', description: 'Changes a carrier service.', summary: 'Update a carrier service', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Carrier service updated'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(CarrierServiceRequest $request, string $id): CarrierServiceResource
    {
        $service = WmsCarrierService::query()->findOrFail($id);
        $this->authorize('update', $service);
        $service->update($request->validated());

        return new CarrierServiceResource($service->refresh()->load('carrier:id,code,name'));
    }

    #[OA\Delete(path: '/api/v1/wms/carrier-services/{id}', operationId: 'deleteWmsCarrierService', description: 'Deletes a carrier service that has no shipment.', summary: 'Delete a carrier service', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Carrier service deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $service = WmsCarrierService::query()->findOrFail($id);
        $this->authorize('delete', $service);

        if (WmsShipment::query()->where('carrier_service_id', $service->id)->exists()) {
            throw new BusinessRuleException(__('wms_enterprise.errors.service_in_use'));
        }

        $service->delete();

        return response()->noContent();
    }
}
