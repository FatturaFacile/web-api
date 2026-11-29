<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PickingActionRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Requests\Picking\PickingWaveAssignRequest;
use Modules\Wms\Http\Requests\Picking\PickingWaveGenerateRequest;
use Modules\Wms\Http\Requests\Picking\PickingWaveUpdateRequest;
use Modules\Wms\Http\Resources\Picking\PickingWaveDetailResource;
use Modules\Wms\Http\Resources\Picking\PickingWaveResource;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Picking\Services\PickingDocumentRenderer;
use Modules\Wms\Picking\Services\PickingWavePlanningService;
use Modules\Wms\Picking\Services\PickingWaveService;
use OpenApi\Attributes as OA;

/**
 * Picking waves: simulate, generate, list, release, assign, re-route, cancel and print.
 */
final class PickingWaveController extends Controller
{
    use InteractsWithWms;

    public function __construct(
        private readonly PickingWavePlanningService $planning,
        private readonly PickingWaveService $waves,
        private readonly PickingDocumentRenderer $documents,
    ) {}

    #[OA\Get(path: '/api/v1/wms/picking/waves', operationId: 'listPickingWaves', description: 'Picking waves with picking progress. Filters: warehouse_id, wave_status, strategy, assigned_user_id, search (wave number).', summary: 'List picking waves', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Picking waves'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PickingWave::class);
        $filters = $request->validated();

        return PickingWaveResource::collection(
            PickingWave::query()
                ->with(['warehouse:id,code,name', 'cart:id,code,barcode'])
                ->withSum('lines as units_picked', 'quantity_picked')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['wave_status']), static fn ($query) => $query->where('status', $filters['wave_status']))
                ->when(isset($filters['strategy']), static fn ($query) => $query->where('strategy', $filters['strategy']))
                ->when(isset($filters['assigned_user_id']), static fn ($query) => $query->where('assigned_user_id', $filters['assigned_user_id']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("LOWER(COALESCE(wave_number, '')) LIKE ? ESCAPE '!'", [$term]);
                })
                ->orderByDesc('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves/preview', operationId: 'previewPickingWave', description: 'Simulates a wave from filters and/or a saved rule: matched orders, lines, units, weight, cart compartments needed and the estimated walking distance with the percentage saved against order-by-order picking. Holds no stock.', summary: 'Simulate a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Preview'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function preview(PickingWaveGenerateRequest $request): JsonResponse
    {
        $this->authorize('viewAny', PickingWave::class);

        return response()->json(['data' => $this->planning->preview($this->tenantId(), $request->validated())]);
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves', operationId: 'storePickingWave', description: 'Generates a draft wave: selects the eligible open orders (not in another active wave), holds their stock, and builds the routed pick tasks of the strategy (wave, batch, cluster or zone). A rule can release it at once.', summary: 'Generate a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 201, description: 'Wave generated'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(PickingWaveGenerateRequest $request): JsonResponse
    {
        $this->authorize('create', PickingWave::class);
        $wave = $this->planning->create($this->tenantId(), $request->validated(), $request->user()?->id !== null ? (string) $request->user()->id : null);

        return $this->detail($wave)->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/picking/waves/{id}', operationId: 'showPickingWave', description: 'A wave in full: orders with their tote or cart compartment, tasks with routed lines and the floor positions of the bins.', summary: 'Show a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Wave'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('view', $wave);

        return $this->detail($wave);
    }

    #[OA\Put(path: '/api/v1/wms/picking/waves/{id}', operationId: 'updatePickingWave', description: 'Changes the notes, the planned start or the operator of a wave that is not finished.', summary: 'Update a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Wave updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(PickingWaveUpdateRequest $request, string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('update', $wave);

        return $this->detail($this->waves->update($wave, $request->validated()));
    }

    #[OA\Delete(path: '/api/v1/wms/picking/waves/{id}', operationId: 'deletePickingWave', description: 'Deletes a draft (or cancelled) wave with its tasks and lines and gives its stock holds back.', summary: 'Delete a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Wave deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('delete', $wave);
        $this->waves->delete($wave);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves/{id}/release', operationId: 'releasePickingWave', description: 'Releases a draft wave to the floor: its tasks can now be started by the operators.', summary: 'Release a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Wave released'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function release(PickingActionRequest $request, string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('update', $wave);

        return $this->detail($this->waves->release($wave));
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves/{id}/assign', operationId: 'assignPickingWave', description: 'Assigns the operator of the wave and its unstarted tasks, and/or the cart of a cluster wave (compartments are re-mapped to the orders).', summary: 'Assign operator or cart', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Wave assigned'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function assign(PickingWaveAssignRequest $request, string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('update', $wave);
        $data = $request->validated();

        return $this->detail($this->waves->assign($wave, $data['user_id'] ?? null, $data['cart_id'] ?? null));
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves/{id}/recalculate-route', operationId: 'recalculatePickingWaveRoute', description: 'Routes the stops of a wave again with the serpentine optimizer, while nothing has been picked.', summary: 'Recalculate the serpentine route', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Route recalculated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function recalculateRoute(PickingActionRequest $request, string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('update', $wave);

        return $this->detail($this->waves->recalculateRoute($wave));
    }

    #[OA\Post(path: '/api/v1/wms/picking/waves/{id}/cancel', operationId: 'cancelPickingWave', description: 'Cancels a wave nothing was picked in and gives back its stock holds and its cart.', summary: 'Cancel a picking wave', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Wave cancelled'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function cancel(PickingActionRequest $request, string $id): PickingWaveDetailResource
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('update', $wave);

        return $this->detail($this->waves->cancel($wave));
    }

    #[OA\Get(path: '/api/v1/wms/picking/waves/{id}/pick-list', operationId: 'pickingWavePickList', description: 'The serpentine pick list of a wave: as data (default), as printable HTML (format=html) or as a PDF (format=pdf).', summary: 'Printable pick list', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'format', in: 'query', schema: new OA\Schema(type: 'string', enum: ['json', 'html', 'pdf']))], responses: [
        new OA\Response(response: 200, description: 'Pick list'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function pickList(PickingFilterRequest $request, string $id): JsonResponse|Response
    {
        $wave = PickingWave::query()->findOrFail($id);
        $this->authorize('view', $wave);
        $data = $this->waves->pickList($wave);
        $format = (string) $request->query('format', 'json');

        return match ($format) {
            'html' => response($this->documents->pickListHtml($data), 200, ['Content-Type' => 'text/html; charset=UTF-8']),
            'pdf' => response($this->documents->pdf($this->documents->pickListHtml($data)), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$wave->wave_number.'.pdf"']),
            default => response()->json(['data' => $data]),
        };
    }

    private function detail(PickingWave $wave): PickingWaveDetailResource
    {
        $wave->load([
            'warehouse:id,code,name',
            'cart:id,code,barcode',
            'orders.salesOrder.contact',
            'tasks.lines.sourceLocation',
            'tasks.lines.stockItem',
            'tasks.lines.targetSlot',
            'tasks.lines.allocations',
        ]);

        return new PickingWaveDetailResource($wave, $this->waves->locations($wave));
    }
}
