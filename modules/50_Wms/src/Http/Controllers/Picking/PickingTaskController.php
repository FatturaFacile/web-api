<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Picking\PickingConfirmBatchRequest;
use Modules\Wms\Http\Requests\Picking\PickingConfirmRequest;
use Modules\Wms\Http\Requests\Picking\PickingFilterRequest;
use Modules\Wms\Http\Requests\Picking\PickingScanRequest;
use Modules\Wms\Http\Requests\Picking\PickingShortRequest;
use Modules\Wms\Http\Resources\Picking\PickingTaskLineResource;
use Modules\Wms\Http\Resources\Picking\PickingTaskResource;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Picking\Services\PickExecutionService;
use Modules\Wms\Picking\Services\PickingWaveService;
use OpenApi\Attributes as OA;

/**
 * Pick tasks of the waves and their execution on the floor: start, guided scans, confirmation and short picks.
 */
final class PickingTaskController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly PickExecutionService $execution, private readonly PickingWaveService $waves) {}

    #[OA\Get(path: '/api/v1/wms/picking/tasks', operationId: 'listPickingTasks', description: 'Pick tasks. Filters: wave_id, status, mine (assigned to the caller), assigned_user_id.', summary: 'List pick tasks', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Pick tasks'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(PickingFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PickingTask::class);
        $filters = $request->validated();
        $userId = $request->user()?->id;

        return PickingTaskResource::collection(
            PickingTask::query()
                ->with(['wave:id,wave_number,strategy,status'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['wave_id']), static fn ($query) => $query->where('picking_wave_id', $filters['wave_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['assigned_user_id']), static fn ($query) => $query->where('assigned_user_id', $filters['assigned_user_id']))
                ->when(! empty($filters['mine']) && $userId !== null, static fn ($query) => $query->where('assigned_user_id', $userId))
                ->whereHas('wave', static fn ($wave) => $wave->whereIn('status', ['released', 'in_progress', 'partially_picked', 'picked', 'packing', 'completed']))
                ->orderBy('picking_wave_id')
                ->orderBy('handoff_sequence')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/wms/picking/tasks/{id}', operationId: 'showPickingTask', description: 'A pick task with its routed lines (bin position, item, requested, picked and short quantities, cart compartment).', summary: 'Show a pick task', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Pick task'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): PickingTaskResource
    {
        $task = PickingTask::query()->findOrFail($id);
        $this->authorize('view', $task);

        return $this->present($task);
    }

    #[OA\Post(path: '/api/v1/wms/picking/tasks/{id}/start', operationId: 'startPickingTask', description: 'Takes the task for the caller (refused when it is assigned to someone else) and starts the wave on its first pick.', summary: 'Start a pick task', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Task started'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function start(PickingConfirmRequest $request, string $id): PickingTaskResource
    {
        $task = PickingTask::query()->findOrFail($id);
        $this->authorize('update', $task);

        return $this->present($this->execution->start($task, $this->userId($request)));
    }

    #[OA\Post(path: '/api/v1/wms/picking/tasks/{id}/confirm-batch', operationId: 'confirmPickingTaskBatch', description: 'Confirms several stops of the task at their requested quantity in one transaction.', summary: 'Confirm several pick lines', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Lines confirmed'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function confirmBatch(PickingConfirmBatchRequest $request, string $id): PickingTaskResource
    {
        $task = PickingTask::query()->findOrFail($id);
        $this->authorize('update', $task);
        $this->execution->confirmBatch($task, $request->validated('line_ids'), $this->userId($request));

        return $this->present($task->refresh());
    }

    #[OA\Post(path: '/api/v1/wms/picking/task-lines/{id}/scan', operationId: 'scanPickingTaskLine', description: 'Checks one scan of the guided sequence (bin, then item or lot, then cart compartment). A wrong scan is answered with valid=false.', summary: 'Validate a scan', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Scan result'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function scan(PickingScanRequest $request, string $id): JsonResponse
    {
        $line = PickingTaskLine::query()->findOrFail($id);
        $this->authorize('view', $line);
        $data = $request->validated();

        return response()->json(['data' => $this->execution->scan($line, (string) $data['step'], (string) $data['barcode'])]);
    }

    #[OA\Post(path: '/api/v1/wms/picking/task-lines/{id}/confirm', operationId: 'confirmPickingTaskLine', description: 'Confirms a stop: frees the stock hold and moves the goods to the staging bin of the wave.', summary: 'Confirm a pick line', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Line confirmed'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function confirm(PickingConfirmRequest $request, string $id): PickingTaskLineResource
    {
        $line = PickingTaskLine::query()->findOrFail($id);
        $this->authorize('update', $line);
        $quantity = $request->validated('quantity');

        return new PickingTaskLineResource($this->execution->confirm($line, $this->userId($request), $quantity !== null ? (string) $quantity : null));
    }

    #[OA\Post(path: '/api/v1/wms/picking/task-lines/{id}/short/preview', operationId: 'previewPickingTaskLineShort', description: 'What a short pick would post: the book stock of the bin, the correction and the stock left after it.', summary: 'Preview a short pick', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Reconciliation preview'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function shortPreview(PickingShortRequest $request, string $id): JsonResponse
    {
        $line = PickingTaskLine::query()->findOrFail($id);
        $this->authorize('view', $line);

        return response()->json(['data' => $this->execution->previewShort($line, (string) $request->validated('quantity'))]);
    }

    #[OA\Post(path: '/api/v1/wms/picking/task-lines/{id}/short', operationId: 'shortPickingTaskLine', description: 'Closes a stop with less than requested: moves what was found, corrects the book stock of the bin with an inventory adjustment in the same transaction, flags the order lines short and reports what other bins could cover.', summary: 'Short pick a line', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Line closed short'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function short(PickingShortRequest $request, string $id): JsonResponse
    {
        $line = PickingTaskLine::query()->findOrFail($id);
        $this->authorize('update', $line);
        $data = $request->validated();
        $result = $this->execution->short($line, (string) $data['quantity'], (string) $data['reason'], $this->userId($request));

        return response()->json(['data' => (new PickingTaskLineResource($result['line']))->toArray($request), 'reconciliation' => $result['reconciliation']]);
    }

    #[OA\Post(path: '/api/v1/wms/picking/task-lines/{id}/skip', operationId: 'skipPickingTaskLine', description: 'Puts a stop aside; it stays open until it is picked or closed short.', summary: 'Skip a pick line', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Line skipped'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function skip(PickingConfirmRequest $request, string $id): PickingTaskLineResource
    {
        $line = PickingTaskLine::query()->findOrFail($id);
        $this->authorize('update', $line);

        return new PickingTaskLineResource($this->execution->skip($line, $this->userId($request)));
    }

    private function present(PickingTask $task): PickingTaskResource
    {
        $task->load(['wave:id,wave_number,strategy,status,tenant_id', 'lines.sourceLocation', 'lines.stockItem', 'lines.targetSlot', 'lines.allocations']);
        $wave = PickingWave::query()->findOrFail($task->picking_wave_id);

        return new PickingTaskResource($task, $this->waves->locations($wave));
    }

    private function userId(Request $request): string
    {
        return (string) $request->user()?->id;
    }
}
