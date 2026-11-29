<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Services\LoadUnitLabelRenderer;
use Modules\Wms\Enterprise\Services\LoadUnitMetrics;
use Modules\Wms\Enterprise\Services\LoadUnitPutawayService;
use Modules\Wms\Enterprise\Services\LoadUnitService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitRequest;
use Modules\Wms\Http\Resources\Enterprise\LoadUnitResource;
use OpenApi\Attributes as OA;

/**
 * Load units (LPN / SSCC-18) of the active company.
 */
final class LoadUnitController extends Controller
{
    use InteractsWithWms;

    public function __construct(
        private readonly LoadUnitService $service,
        private readonly LoadUnitMetrics $metrics,
        private readonly LoadUnitLabelRenderer $labels,
        private readonly LoadUnitPutawayService $putaway,
    ) {}

    #[OA\Get(path: '/api/v1/wms/load-units', operationId: 'listWmsLoadUnits', description: 'Load units with their rolled-up weights. Filters: warehouse_id, bin_id, status, container_type, search (LPN or SSCC, exact scan or partial).', summary: 'List load units', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 200, description: 'Load units'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(EnterpriseFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsLoadUnit::class);
        $filters = $request->validated();
        $page = WmsLoadUnit::query()
            ->with(['bin:id,code,barcode', 'warehouse:id,code,name'])
            ->where('tenant_id', $this->tenantId())
            ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
            ->when(isset($filters['bin_id']), static fn ($query) => $query->where('bin_id', $filters['bin_id']))
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
            ->when(isset($filters['container_type']), static fn ($query) => $query->where('container_type', $filters['container_type']))
            ->when(isset($filters['search']), static function ($query) use ($filters): void {
                $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(lpn) LIKE ?', [$needle])->orWhereRaw('LOWER(sscc) LIKE ?', [$needle]));
            })
            ->latest('created_at')
            ->paginate($this->perPage());
        $page->getCollection()->each(fn (WmsLoadUnit $unit) => $unit->setAttribute('metrics', $this->metrics->rollup($unit)));

        return LoadUnitResource::collection($page);
    }

    #[OA\Post(path: '/api/v1/wms/load-units', operationId: 'storeWmsLoadUnit', description: 'Registers a load unit; the SSCC-18 (with its mod-10 check digit) and, when not given, the LPN are allocated by the API.', summary: 'Create a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 201, description: 'Load unit created'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(LoadUnitRequest $request): JsonResponse
    {
        $this->authorize('create', WmsLoadUnit::class);
        $unit = $this->service->create($this->tenantId(), $request->validated())->load(['bin:id,code,barcode', 'warehouse:id,code,name']);
        $unit->setAttribute('metrics', $this->metrics->rollup($unit));

        return (new LoadUnitResource($unit))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/load-units/{id}', operationId: 'showWmsLoadUnit', description: 'A load unit with its rolled-up weights.', summary: 'Show a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): LoadUnitResource
    {
        $unit = WmsLoadUnit::query()->with(['bin:id,code,barcode', 'warehouse:id,code,name'])->findOrFail($id);
        $this->authorize('view', $unit);
        $unit->setAttribute('metrics', $this->metrics->rollup($unit));

        return new LoadUnitResource($unit);
    }

    #[OA\Delete(path: '/api/v1/wms/load-units/{id}', operationId: 'deleteWmsLoadUnit', description: 'Deletes an empty load unit that holds no nested unit.', summary: 'Delete a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Load unit deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $unit = WmsLoadUnit::query()->findOrFail($id);
        $this->authorize('delete', $unit);
        $this->service->delete($unit);

        return response()->noContent();
    }

    #[OA\Get(path: '/api/v1/wms/load-units/{id}/tree', operationId: 'treeWmsLoadUnit', description: 'The unit with its content and every unit nested in it (pallet > carton > items), with rolled-up weights.', summary: 'Nested content tree of a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Tree'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function tree(string $id): JsonResponse
    {
        $unit = WmsLoadUnit::query()->findOrFail($id);
        $this->authorize('view', $unit);

        return response()->json(['data' => $this->service->tree($unit)]);
    }

    #[OA\Get(path: '/api/v1/wms/load-units/{id}/label', operationId: 'labelWmsLoadUnit', description: 'GS1-128 pallet label of the SSCC as ZPL (default), HTML or PDF (query: format).', summary: 'Pallet label of a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['zpl', 'html', 'pdf']))], responses: [
        new OA\Response(response: 200, description: 'Label'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function label(EnterpriseFilterRequest $request, string $id): Response|JsonResponse
    {
        $unit = WmsLoadUnit::query()->findOrFail($id);
        $this->authorize('view', $unit);
        $format = strtolower((string) ($request->validated('format') ?? 'zpl'));
        $name = (string) $unit->sscc;

        return match ($format) {
            'pdf' => response($this->labels->pdf($unit), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$name.'.pdf"']),
            'html' => response()->json(['data' => ['payload' => $this->labels->payload($unit), 'html' => $this->labels->html($unit), 'zpl' => $this->labels->zpl($unit)]]),
            default => response($this->labels->zpl($unit), 200, ['Content-Type' => 'application/x-zpl; charset=UTF-8', 'Content-Disposition' => 'inline; filename="'.$name.'.zpl"']),
        };
    }

    #[OA\Get(path: '/api/v1/wms/load-units/{id}/putaway-suggestions', operationId: 'putawaySuggestionsWmsLoadUnit', description: 'Directed putaway of the whole unit: the bins that can physically take it, ranked on velocity class, remaining capacity, consolidation and distance from the receiving dock, each with its score breakdown.', summary: 'Putaway suggestions for a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'limit', in: 'query', schema: new OA\Schema(type: 'integer'))], responses: [
        new OA\Response(response: 200, description: 'Suggestions'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function putawaySuggestions(EnterpriseFilterRequest $request, string $id): JsonResponse
    {
        $unit = WmsLoadUnit::query()->findOrFail($id);
        $this->authorize('view', $unit);

        return response()->json(['data' => $this->putaway->suggest($unit, (int) ($request->validated('limit') ?? 5)), 'meta' => ['weights' => LoadUnitPutawayService::WEIGHTS]]);
    }
}
