<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Requests\Picking\PickingWaveGenerateRequest;
use Modules\Wms\Http\Requests\Picking\PickingWaveRuleRequest;
use Modules\Wms\Http\Resources\Picking\PickingWaveRuleResource;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveRule;
use Modules\Wms\Picking\Services\PickingWavePlanningService;
use Modules\Wms\Picking\Services\PickingWaveRuleService;
use OpenApi\Attributes as OA;

/**
 * Wave consolidation rules of the active company, and the simulation of what a rule would take.
 */
final class PickingWaveRuleController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PickingWaveRuleService $service, private readonly PickingWavePlanningService $planning) {}

    #[OA\Get(path: '/api/v1/wms/picking/wave-rules', operationId: 'listPickingWaveRules', description: 'Wave consolidation rules. Filters: warehouse_id, is_active, search.', summary: 'List picking wave rules', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Picking wave rules'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PickingWaveRule::class);
        $filters = $request->validated();

        return PickingWaveRuleResource::collection(
            PickingWaveRule::query()
                ->with(['warehouse:id,code,name'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->whereRaw("(LOWER(COALESCE(name, '')) LIKE ? ESCAPE '!' OR LOWER(COALESCE(code, '')) LIKE ? ESCAPE '!')", [$term, $term]);
                })
                ->orderBy('priority')
                ->orderBy('name')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/picking/wave-rules', operationId: 'storePickingWaveRule', description: 'Create a wave consolidation rule.', summary: 'Create a picking wave rule', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 201, description: 'Rule created'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(PickingWaveRuleRequest $request): JsonResponse
    {
        $this->authorize('create', PickingWaveRule::class);

        return (new PickingWaveRuleResource($this->service->create($this->tenantId(), $request->validated())->load(['warehouse:id,code,name'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/picking/wave-rules/{id}', operationId: 'showPickingWaveRule', description: 'Return a wave consolidation rule.', summary: 'Show a picking wave rule', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Rule'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PickingWaveRuleResource
    {
        $record = PickingWaveRule::query()->with(['warehouse:id,code,name'])->findOrFail($id);
        $this->authorize('view', $record);

        return new PickingWaveRuleResource($record);
    }

    #[OA\Put(path: '/api/v1/wms/picking/wave-rules/{id}', operationId: 'updatePickingWaveRule', description: 'Change a wave rule; only the fields sent are validated and changed.', summary: 'Update a picking wave rule', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Rule updated'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(PickingWaveRuleRequest $request, string $id): PickingWaveRuleResource
    {
        $record = PickingWaveRule::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new PickingWaveRuleResource($this->service->update($record, $request->validated())->load(['warehouse:id,code,name']));
    }

    #[OA\Delete(path: '/api/v1/wms/picking/wave-rules/{id}', operationId: 'deletePickingWaveRule', description: 'Delete a wave rule (soft delete).', summary: 'Delete a picking wave rule', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Rule deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $record = PickingWaveRule::query()->findOrFail($id);
        $this->authorize('delete', $record);
        $this->service->delete($record);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/wms/picking/wave-rules/{id}/preview', operationId: 'previewPickingWaveRule', description: 'Simulates the wave the rule would build now: matched open orders, lines, units, weight, required cart compartments and the serpentine walk against order-by-order picking. Filters sent in the body override the rule. Holds no stock.', summary: 'Preview the orders of a picking wave rule', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Preview'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function preview(PickingWaveGenerateRequest $request, string $id): JsonResponse
    {
        $this->authorize('viewAny', PickingWave::class);

        return response()->json(['data' => $this->planning->preview($this->tenantId(), $request->validated())]);
    }
}
