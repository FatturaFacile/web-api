<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Vlm;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Vlm\VlmSubmitRequest;
use Modules\Wms\Http\Resources\Vlm\VlmRequestResource;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Enums\VlmRequestType;
use Modules\Wms\Vlm\Services\VlmPickDispatcher;
use Modules\Wms\Vlm\Services\VlmRequestService;
use OpenApi\Attributes as OA;

/**
 * Pick, put-away and inventory requests to the vertical lift modules of the active company.
 */
final class VlmRequestController extends Controller
{
    use InteractsWithWms;

    public function __construct(
        private readonly VlmRequestService $service,
        private readonly VlmPickDispatcher $dispatcher,
    ) {}

    #[OA\Get(path: '/api/v1/wms/vlm/requests', operationId: 'listWmsVlmRequests', description: 'Requests sent to the lifts, newest first. Filters: vlm_device_id, status, request_type, picking_task_id.', summary: 'List lift requests', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(name: 'page', in: 'query', schema: new OA\Schema(type: 'integer')), new OA\Parameter(name: 'per_page', in: 'query', schema: new OA\Schema(type: 'integer')), new OA\Parameter(name: 'vlm_device_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'status', in: 'query', schema: new OA\Schema(type: 'string', enum: ['queued', 'dispatched', 'in_progress', 'completed', 'failed', 'cancelled'])), new OA\Parameter(name: 'request_type', in: 'query', schema: new OA\Schema(type: 'string', enum: ['pick', 'put_away', 'inventory'])), new OA\Parameter(name: 'picking_task_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Lift requests', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsVlmRequest::class);
        $filters = $request->validate([
            'vlm_device_id' => ['nullable', 'uuid'],
            'status' => ['nullable', Rule::in(VlmRequestStatus::values())],
            'request_type' => ['nullable', Rule::in(VlmRequestType::values())],
            'picking_task_id' => ['nullable', 'uuid'],
        ]);

        return VlmRequestResource::collection(
            WmsVlmRequest::query()
                ->with(['device:id,code,name,vendor', 'stockItem:id,sku'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['vlm_device_id']), static fn ($query) => $query->where('vlm_device_id', $filters['vlm_device_id']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['request_type']), static fn ($query) => $query->where('request_type', $filters['request_type']))
                ->when(isset($filters['picking_task_id']), static fn ($query) => $query->where('picking_task_id', $filters['picking_task_id']))
                ->orderByDesc('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/vlm/devices/{id}/requests', operationId: 'storeWmsVlmRequest', description: 'Ask a lift to bring a tray to its bay for a pick, a put-away or an inventory count. The request is sent to the gateway at once; a gateway failure is kept on the request (status failed) and can be retried.', summary: 'Send a request to a lift', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), responses: [
        new OA\Response(response: 201, description: 'Request stored and sent', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(VlmSubmitRequest $request, string $id): JsonResponse
    {
        $device = WmsVlmDevice::query()->findOrFail($id);
        $this->authorize('update', $device);

        $record = $this->service->submit($device, $request->validated(), $request->user()?->getKey() === null ? null : (string) $request->user()->getKey());

        return (new VlmRequestResource($record->load(['device:id,code,name,vendor', 'stockItem:id,sku'])))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/vlm/requests/{id}', operationId: 'showWmsVlmRequest', description: 'Return a lift request.', summary: 'Show a lift request', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Lift request', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): VlmRequestResource
    {
        $record = WmsVlmRequest::query()->with(['device:id,code,name,vendor', 'stockItem:id,sku'])->findOrFail($id);
        $this->authorize('view', $record);

        return new VlmRequestResource($record);
    }

    #[OA\Post(path: '/api/v1/wms/vlm/requests/{id}/poll', operationId: 'pollWmsVlmRequest', description: 'Read the state of the request from the gateway and apply it. A closed request is returned unchanged.', summary: 'Poll the status of a lift request', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Lift request', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function poll(string $id): VlmRequestResource
    {
        $record = WmsVlmRequest::query()->with('device')->findOrFail($id);
        $this->authorize('update', $record);

        return new VlmRequestResource($this->service->poll($record)->load(['device:id,code,name,vendor', 'stockItem:id,sku']));
    }

    #[OA\Post(path: '/api/v1/wms/vlm/requests/{id}/cancel', operationId: 'cancelWmsVlmRequest', description: 'Withdraw an open request at the gateway and close it here.', summary: 'Cancel a lift request', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Lift request', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function cancel(string $id): VlmRequestResource
    {
        $record = WmsVlmRequest::query()->with('device')->findOrFail($id);
        $this->authorize('update', $record);

        return new VlmRequestResource($this->service->cancel($record)->load(['device:id,code,name,vendor', 'stockItem:id,sku']));
    }

    #[OA\Post(path: '/api/v1/wms/vlm/requests/{id}/retry', operationId: 'retryWmsVlmRequest', description: 'Send a failed request to the gateway again.', summary: 'Retry a failed lift request', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Lift request', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function retry(string $id): VlmRequestResource
    {
        $record = WmsVlmRequest::query()->with('device')->findOrFail($id);
        $this->authorize('update', $record);

        return new VlmRequestResource($this->service->retry($record)->load(['device:id,code,name,vendor', 'stockItem:id,sku']));
    }

    #[OA\Post(path: '/api/v1/wms/vlm/picking-tasks/{taskId}/dispatch', operationId: 'dispatchWmsPickingTaskToVlm', description: 'Send the open stops of a pick task that sit in a zone served by a lift to that lift, one tray request per stop. Stops that already have an open or completed request are skipped. The same happens automatically when the task is started.', summary: 'Dispatch a pick task to the lifts', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(name: 'taskId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Requests made', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function dispatchTask(Request $request, string $taskId): AnonymousResourceCollection
    {
        $task = PickingTask::query()->findOrFail($taskId);
        $this->authorize('update', $task);
        $userId = $request->user()?->getKey() === null ? null : (string) $request->user()->getKey();

        return VlmRequestResource::collection(collect($this->dispatcher->dispatchTask($task, $userId))->each->load(['device:id,code,name,vendor', 'stockItem:id,sku']));
    }
}
