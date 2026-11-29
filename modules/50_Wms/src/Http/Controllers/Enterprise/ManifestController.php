<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Enterprise\Models\WmsCarrierManifest;
use Modules\Wms\Enterprise\Services\DispatchDocumentRenderer;
use Modules\Wms\Enterprise\Services\ShipmentService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use Modules\Wms\Http\Requests\Enterprise\ManifestCloseRequest;
use Modules\Wms\Http\Resources\Enterprise\ManifestResource;
use OpenApi\Attributes as OA;

/**
 * End-of-day carrier manifests (bordero).
 */
final class ManifestController extends Controller
{
    use InteractsWithWms;

    private const array WITH = ['carrier:id,code,name', 'shipments.service.carrier', 'shipments.packages.loadUnit:id,lpn,sscc'];

    public function __construct(
        private readonly ShipmentService $service,
        private readonly DispatchDocumentRenderer $documents,
    ) {}

    #[OA\Get(path: '/api/v1/wms/manifests', operationId: 'listWmsManifests', description: 'Carrier manifests. Filters: warehouse_id, shipping_carrier_id, status.', summary: 'List carrier manifests', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 200, description: 'Manifests'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(EnterpriseFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsCarrierManifest::class);
        $filters = $request->validated();

        return ManifestResource::collection(
            WmsCarrierManifest::query()
                ->with('carrier:id,code,name')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['shipping_carrier_id']), static fn ($query) => $query->where('shipping_carrier_id', $filters['shipping_carrier_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->latest('manifest_date')
                ->latest('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/manifests/close', operationId: 'closeWmsManifest', description: 'Closes the end-of-day manifest of a carrier: every labelled shipment of that carrier goes on it.', summary: 'Close a carrier manifest', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 201, description: 'Manifest closed'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function close(ManifestCloseRequest $request): JsonResponse
    {
        $this->authorize('create', WmsCarrierManifest::class);
        $data = $request->validated();
        $manifest = $this->service->closeManifest($this->tenantId(), $data['warehouse_id'], $data['shipping_carrier_id'], $data['manifest_date'] ?? null, $request->user()?->id !== null ? (string) $request->user()->id : null);

        return (new ManifestResource($manifest->load(self::WITH)))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/manifests/{id}', operationId: 'showWmsManifest', description: 'A manifest with its shipments.', summary: 'Show a carrier manifest', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Manifest'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): ManifestResource
    {
        $manifest = WmsCarrierManifest::query()->with(self::WITH)->findOrFail($id);
        $this->authorize('view', $manifest);

        return new ManifestResource($manifest);
    }

    #[OA\Get(path: '/api/v1/wms/manifests/{id}/document', operationId: 'documentWmsManifest', description: 'The printable manifest (bordero) as PDF (default) or HTML (query: format).', summary: 'Printable carrier manifest', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['pdf', 'html']))], responses: [
        new OA\Response(response: 200, description: 'Manifest document'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function document(EnterpriseFilterRequest $request, string $id): Response|JsonResponse
    {
        $manifest = WmsCarrierManifest::query()->findOrFail($id);
        $this->authorize('view', $manifest);
        $html = $this->documents->manifestHtml($manifest);

        return $request->validated('format') === 'html'
            ? response()->json(['data' => ['html' => $html]])
            : response($this->documents->pdf($html), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$manifest->manifest_number.'.pdf"']);
    }

    #[OA\Post(path: '/api/v1/wms/manifests/{id}/dispatch', operationId: 'dispatchWmsManifest', description: 'Dispatches every shipment of the manifest: the staged stock leaves the warehouse.', summary: 'Dispatch a carrier manifest', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Manifest dispatched'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function dispatch(EnterpriseFilterRequest $request, string $id): ManifestResource
    {
        $manifest = WmsCarrierManifest::query()->findOrFail($id);
        $this->authorize('update', $manifest);

        return new ManifestResource($this->service->dispatchManifest($manifest, $request->user()?->id !== null ? (string) $request->user()->id : null)->load(self::WITH));
    }
}
