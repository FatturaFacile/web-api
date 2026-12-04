<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PackingCartonizeRequest;
use Modules\Wms\Http\Requests\Picking\PackingCloseRequest;
use Modules\Wms\Http\Requests\Picking\PackingParcelRequest;
use Modules\Wms\Http\Requests\Picking\PackingScanRequest;
use Modules\Wms\Http\Requests\Picking\PackingVentilationRequest;
use Modules\Wms\Http\Requests\Picking\PackingWeightRequest;
use Modules\Wms\Http\Requests\Picking\PickingActionRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Resources\Picking\PackingSessionResource;
use Modules\Wms\Http\Resources\Picking\ShipmentParcelResource;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Picking\Services\PackingWorkbenchService;
use Modules\Wms\Picking\Services\PickingDocumentRenderer;
use OpenApi\Attributes as OA;

/**
 * The packing workbench: universal scan, ventilation, parcels and their weight, parcel closure with the carrier label,
 * one-click order closure (delivery note, packing list) and the printable documents.
 */
final class PackingWorkbenchController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PackingWorkbenchService $packing, private readonly PickingDocumentRenderer $documents) {}

    #[OA\Post(path: '/api/v1/wms/packing/scan', operationId: 'scanPackingWorkbench', description: 'Resolves a cart compartment, tote, wave number or sales order number to an order of a picked wave and opens (or resumes) its packing session at the station.', summary: 'Universal workbench scan', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Packing session'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function scan(PackingScanRequest $request): JsonResponse
    {
        $this->authorize('create', PackingSession::class);
        $station = PackingStation::query()->findOrFail($request->validated('station_id'));
        $result = $this->packing->scan($station, (string) $request->validated('barcode'), (string) $request->user()?->id);

        return $this->session($result['session'])->additional(['resolved_via' => $result['resolved_via']])->response()->setStatusCode(200);
    }

    #[OA\Get(path: '/api/v1/wms/packing/sessions', operationId: 'listPackingSessions', description: 'Packing sessions. Filters: status, wave_id.', summary: 'List packing sessions', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Packing sessions'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PackingSession::class);
        $filters = $request->validated();

        return PackingSessionResource::collection(
            PackingSession::query()
                ->with(['parcels'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['wave_id']), static fn ($query) => $query->where('picking_wave_id', $filters['wave_id']))
                ->orderByDesc('started_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/wms/packing/sessions/{id}', operationId: 'showPackingSession', description: 'A packing session with the order, what is left to pack by line, the parcels and the next order of the wave.', summary: 'Show a packing session', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Packing session'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PackingSessionResource
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('view', $session);

        return $this->session($session);
    }

    #[OA\Post(path: '/api/v1/wms/packing/ventilation', operationId: 'ventilatePackingProduct', description: 'Which orders of a wave a scanned product belongs to, with the units each still needs and its tote or compartment (batch put-wall).', summary: 'Batch ventilation lookup', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], responses: [
        new OA\Response(response: 200, description: 'Ventilation targets'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function ventilation(PackingVentilationRequest $request): JsonResponse
    {
        $this->authorize('viewAny', PackingSession::class);
        $data = $request->validated();

        return response()->json(['data' => $this->packing->ventilation($this->tenantId(), (string) $data['wave_id'], (string) $data['barcode'])]);
    }

    #[OA\Post(path: '/api/v1/wms/packing/sessions/{id}/parcels', operationId: 'addPackingParcel', description: 'Adds the next parcel ("collo n") to the session, optionally with a packaging type.', summary: 'Add a parcel', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 201, description: 'Parcel added'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function addParcel(PackingParcelRequest $request, string $id): JsonResponse
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('update', $session);
        $parcel = $this->packing->addParcel($session, $request->validated('packaging_type_code'));

        return (new ShipmentParcelResource($parcel->load('items')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/wms/packing/sessions/{id}/cartonize', operationId: 'cartonizePackingSession', description: 'Automatic cartonization of what is left to pack (best fit decreasing over the carton types, from item dimensions and weights). By default a preview of the proposed parcels with their fill and weight; with apply=true the parcels are opened with that content (replace_open=true packs the content of the open parcels again). Items that fit no carton are listed as unpackable.', summary: 'Auto-cartonize a packing session', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Proposed or created parcels'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function cartonize(PackingCartonizeRequest $request, string $id): JsonResponse
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('update', $session);
        $data = $request->validated();
        $result = $this->packing->cartonize($session, (bool) ($data['apply'] ?? false), (bool) ($data['replace_open'] ?? false), $data['carton_codes'] ?? null);

        return response()->json(['data' => [
            'applied' => $result['applied'],
            'plan' => $result['plan'],
            'parcels' => array_map(static fn (ShipmentParcel $parcel): array => (new ShipmentParcelResource($parcel->load('items')))->toArray($request), $result['parcels']),
        ]]);
    }

    #[OA\Put(path: '/api/v1/wms/packing/parcels/{id}', operationId: 'updatePackingParcel', description: 'Sets the packaging, dimensions and content of an open parcel; the theoretical weight follows the content.', summary: 'Update a parcel', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Parcel updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function updateParcel(PackingParcelRequest $request, string $id): ShipmentParcelResource
    {
        $parcel = ShipmentParcel::query()->findOrFail($id);
        $this->authorize('update', $parcel);

        return new ShipmentParcelResource($this->packing->updateParcel($parcel, $request->validated()));
    }

    #[OA\Post(path: '/api/v1/wms/packing/parcels/{id}/weight', operationId: 'recordPackingParcelWeight', description: 'Records the weight of an open parcel from the scale, a manual entry or the theoretical weight.', summary: 'Record a parcel weight', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Weight recorded'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function recordWeight(PackingWeightRequest $request, string $id): ShipmentParcelResource
    {
        $parcel = ShipmentParcel::query()->findOrFail($id);
        $this->authorize('update', $parcel);
        $data = $request->validated();

        return new ShipmentParcelResource($this->packing->recordWeight($parcel, isset($data['weight_kg']) ? (string) $data['weight_kg'] : null, (string) $data['source'])->load('items'));
    }

    #[OA\Delete(path: '/api/v1/wms/packing/parcels/{id}', operationId: 'deletePackingParcel', description: 'Removes an open parcel and its content.', summary: 'Delete a parcel', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Parcel deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function deleteParcel(string $id): Response
    {
        $parcel = ShipmentParcel::query()->findOrFail($id);
        $this->authorize('delete', $parcel);
        $this->packing->deleteParcel($parcel);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/wms/packing/parcels/{id}/close', operationId: 'closePackingParcel', description: 'Closes a parcel: it gets its SSCC and its carrier label (ZPL or PDF).', summary: 'Close a parcel', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Parcel closed'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function closeParcel(PackingCloseRequest $request, string $id): ShipmentParcelResource
    {
        $parcel = ShipmentParcel::query()->findOrFail($id);
        $this->authorize('update', $parcel);

        return new ShipmentParcelResource($this->packing->closeParcel($parcel, (string) ($request->validated('label_format') ?? 'ZPL'))->load('items'));
    }

    #[OA\Get(path: '/api/v1/wms/packing/parcels/{id}/label', operationId: 'downloadPackingParcelLabel', description: 'The carrier label of a closed parcel: raw ZPL (format=zpl, default) or a 100 x 150 mm PDF (format=pdf).', summary: 'Parcel carrier label', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['zpl', 'pdf']))], responses: [
        new OA\Response(response: 200, description: 'Label'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function label(PickingFilterRequest $request, string $id): Response
    {
        $parcel = ShipmentParcel::query()->findOrFail($id);
        $this->authorize('view', $parcel);
        $format = strtolower((string) $request->query('format', 'zpl'));
        $body = $this->packing->label($parcel, $format);

        return $format === 'pdf'
            ? response($body, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$parcel->sscc_code.'.pdf"'])
            : response($body, 200, ['Content-Type' => 'application/x-zpl; charset=UTF-8', 'Content-Disposition' => 'inline; filename="'.$parcel->sscc_code.'.zpl"']);
    }

    #[OA\Post(path: '/api/v1/wms/packing/sessions/{id}/close', operationId: 'closePackingSession', description: 'One-click closure of the order: closes the open parcels, issues the delivery note (DDT) for the packed quantities, builds the packing list, and moves the order and the wave on. Returns the next order of the wave.', summary: 'Close the packed order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Order closed'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function close(PackingCloseRequest $request, string $id): JsonResponse
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('update', $session);
        $result = $this->packing->closeOrder($session, (string) $request->user()?->id, (string) ($request->validated('label_format') ?? 'ZPL'));

        return response()->json(['data' => [
            'session' => (new PackingSessionResource($result['session']->load('parcels.items')))->toArray($request),
            'delivery_note' => $result['delivery_note'],
            'packing_list' => $result['packing_list'],
            'next_order' => $result['next_order'],
        ]]);
    }

    #[OA\Post(path: '/api/v1/wms/packing/sessions/{id}/cancel', operationId: 'cancelPackingSession', description: 'Cancels an open packing session and discards its parcels.', summary: 'Cancel a packing session', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Session cancelled'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function cancel(PickingActionRequest $request, string $id): PackingSessionResource
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('update', $session);

        return new PackingSessionResource($this->packing->cancelSession($session));
    }

    #[OA\Get(path: '/api/v1/wms/packing/sessions/{id}/packing-list', operationId: 'packingSessionPackingList', description: 'The packing list of the order: as data (default), printable HTML (format=html) or PDF (format=pdf).', summary: 'Packing list', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Packing'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['json', 'html', 'pdf']))], responses: [
        new OA\Response(response: 200, description: 'Packing list'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function packingList(PickingFilterRequest $request, string $id): JsonResponse|Response
    {
        $session = PackingSession::query()->findOrFail($id);
        $this->authorize('view', $session);
        $data = $this->packing->packingListData($session);

        return match ((string) $request->query('format', 'json')) {
            'html' => response($this->documents->packingListHtml($data), 200, ['Content-Type' => 'text/html; charset=UTF-8']),
            'pdf' => response($this->documents->pdf($this->documents->packingListHtml($data)), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="packing-list-'.$data['order_number'].'.pdf"']),
            default => response()->json(['data' => $data]),
        };
    }

    private function session(PackingSession $session): PackingSessionResource
    {
        $context = $this->packing->snapshot($session);
        $session->load('parcels.items');

        return new PackingSessionResource($session, $context);
    }
}
