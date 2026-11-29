<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Enterprise\Services\ShipmentService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use Modules\Wms\Http\Requests\Enterprise\ShipmentRequest;
use Modules\Wms\Http\Resources\Enterprise\ShipmentResource;
use OpenApi\Attributes as OA;

/**
 * Outbound shipments assembled from staged load units.
 */
final class ShipmentController extends Controller
{
    use InteractsWithWms;

    private const array WITH = ['service.carrier', 'dockDoor:id,code', 'packages.loadUnit:id,lpn,sscc'];

    public function __construct(private readonly ShipmentService $service) {}

    #[OA\Get(path: '/api/v1/wms/shipments', operationId: 'listWmsShipments', description: 'Outbound shipments. Filters: warehouse_id, status, search (number or tracking).', summary: 'List shipments', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 200, description: 'Shipments'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(EnterpriseFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsShipment::class);
        $filters = $request->validated();

        return ShipmentResource::collection(
            WmsShipment::query()
                ->with(self::WITH)
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(shipment_number) LIKE ?', [$needle])->orWhereRaw('LOWER(tracking_number) LIKE ?', [$needle]));
                })
                ->latest('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/shipments', operationId: 'storeWmsShipment', description: 'Assembles a shipment from staged load units: parcels, pallets, gross, volumetric and chargeable weight, estimated cost from the rate card and the customs waybill data.', summary: 'Create a shipment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 201, description: 'Shipment created'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(ShipmentRequest $request): JsonResponse
    {
        $this->authorize('create', WmsShipment::class);

        return (new ShipmentResource($this->service->create($this->tenantId(), $request->validated())->load(self::WITH)))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/shipments/{id}', operationId: 'showWmsShipment', description: 'A shipment with its packages and waybill data.', summary: 'Show a shipment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Shipment'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): ShipmentResource
    {
        $shipment = WmsShipment::query()->with(self::WITH)->findOrFail($id);
        $this->authorize('view', $shipment);

        return new ShipmentResource($shipment);
    }

    #[OA\Get(path: '/api/v1/wms/shipments/{id}/label', operationId: 'labelWmsShipment', description: 'Allocates the tracking number on first use and returns the carrier label as ZPL (default) or PDF (query: format).', summary: 'Carrier label of a shipment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['zpl', 'pdf']))], responses: [
        new OA\Response(response: 200, description: 'Label'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function label(EnterpriseFilterRequest $request, string $id): Response
    {
        $shipment = WmsShipment::query()->findOrFail($id);
        $this->authorize('update', $shipment);
        $format = strtolower((string) ($request->validated('format') ?? 'zpl'));
        $body = $this->service->label($shipment, $format);
        $name = $shipment->shipment_number;

        return $format === 'pdf'
            ? response($body, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$name.'.pdf"'])
            : response($body, 200, ['Content-Type' => 'application/x-zpl; charset=UTF-8', 'Content-Disposition' => 'inline; filename="'.$name.'.zpl"']);
    }

    #[OA\Post(path: '/api/v1/wms/shipments/{id}/dispatch', operationId: 'dispatchWmsShipment', description: 'Confirms the departure: the stock of the staged units leaves the warehouse and the units become shipped.', summary: 'Dispatch a shipment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Shipment dispatched'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function dispatch(EnterpriseFilterRequest $request, string $id): ShipmentResource
    {
        $shipment = WmsShipment::query()->findOrFail($id);
        $this->authorize('update', $shipment);

        return new ShipmentResource($this->service->dispatch($shipment, $request->user()?->id !== null ? (string) $request->user()->id : null)->load(self::WITH));
    }

    #[OA\Post(path: '/api/v1/wms/shipments/{id}/cancel', operationId: 'cancelWmsShipment', description: 'Cancels a shipment that is not on a manifest and not dispatched; its units can go on another shipment.', summary: 'Cancel a shipment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Shipment cancelled'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function cancel(string $id): ShipmentResource
    {
        $shipment = WmsShipment::query()->findOrFail($id);
        $this->authorize('update', $shipment);

        return new ShipmentResource($this->service->cancel($shipment)->load(self::WITH));
    }
}
