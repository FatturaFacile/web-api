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
use Modules\Wms\Http\Requests\Vlm\VlmDeviceRequest;
use Modules\Wms\Http\Resources\Vlm\VlmDeviceResource;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Vlm\Enums\VlmDeviceStatus;
use Modules\Wms\Vlm\Enums\VlmVendor;
use Modules\Wms\Vlm\Services\VlmDeviceService;
use OpenApi\Attributes as OA;

/**
 * Vertical lift modules (Modula, Kardex, Haenel) of the active company.
 */
final class VlmDeviceController extends Controller
{
    use InteractsWithWms;

    public function __construct(private readonly VlmDeviceService $service) {}

    #[OA\Get(path: '/api/v1/wms/vlm/devices', operationId: 'listWmsVlmDevices', description: 'Vertical lift modules of the active company. Filters: warehouse_id, vendor, status, is_active, search.', summary: 'List vertical lift modules', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(name: 'page', in: 'query', schema: new OA\Schema(type: 'integer')), new OA\Parameter(name: 'per_page', in: 'query', schema: new OA\Schema(type: 'integer')), new OA\Parameter(name: 'warehouse_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'vendor', in: 'query', schema: new OA\Schema(type: 'string', enum: ['modula', 'kardex', 'haenel'])), new OA\Parameter(name: 'status', in: 'query', schema: new OA\Schema(type: 'string', enum: ['offline', 'idle', 'busy', 'error'])), new OA\Parameter(name: 'is_active', in: 'query', schema: new OA\Schema(type: 'boolean')), new OA\Parameter(name: 'search', in: 'query', schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Vertical lift modules', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsVlmDevice::class);
        $filters = $request->validate([
            'warehouse_id' => ['nullable', 'uuid'],
            'vendor' => ['nullable', Rule::in(VlmVendor::values())],
            'status' => ['nullable', Rule::in(VlmDeviceStatus::values())],
            'is_active' => ['nullable', 'boolean'],
            'search' => ['nullable', 'string', 'max:100'],
        ]);

        return VlmDeviceResource::collection(
            WmsVlmDevice::query()
                ->with(['warehouse:id,code,name', 'zone:id,code,name'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['vendor']), static fn ($query) => $query->where('vendor', $filters['vendor']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->where(static fn ($inner) => $inner
                        ->whereRaw("LOWER(COALESCE(code, '')) LIKE ? ESCAPE '!'", [$term])
                        ->orWhereRaw("LOWER(COALESCE(name, '')) LIKE ? ESCAPE '!'", [$term]));
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/vlm/devices', operationId: 'storeWmsVlmDevice', description: 'Register a vertical lift module with its gateway endpoint. The callback secret is generated and returned once in meta.callback_secret.', summary: 'Register a vertical lift module', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), responses: [
        new OA\Response(response: 201, description: 'Device registered', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(VlmDeviceRequest $request): JsonResponse
    {
        $this->authorize('create', WmsVlmDevice::class);

        /** @var WmsVlmDevice $device */
        $device = $this->service->create($this->tenantId(), $request->validated());
        $secret = (string) $device->callback_secret;

        return (new VlmDeviceResource($device->load(['warehouse:id,code,name', 'zone:id,code,name'])))
            ->additional(['meta' => ['callback_secret' => $secret]])
            ->response()
            ->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/vlm/devices/{id}', operationId: 'showWmsVlmDevice', description: 'Return a vertical lift module.', summary: 'Show a vertical lift module', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Device', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): VlmDeviceResource
    {
        $record = WmsVlmDevice::query()->with(['warehouse:id,code,name', 'zone:id,code,name'])->findOrFail($id);
        $this->authorize('view', $record);

        return new VlmDeviceResource($record);
    }

    #[OA\Put(path: '/api/v1/wms/vlm/devices/{id}', operationId: 'updateWmsVlmDevice', description: 'Change a vertical lift module; only the fields sent are validated and changed.', summary: 'Update a vertical lift module', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), responses: [
        new OA\Response(response: 200, description: 'Device updated', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(VlmDeviceRequest $request, string $id): VlmDeviceResource
    {
        $record = WmsVlmDevice::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new VlmDeviceResource($this->service->update($record, $request->validated())->load(['warehouse:id,code,name', 'zone:id,code,name']));
    }

    #[OA\Delete(path: '/api/v1/wms/vlm/devices/{id}', operationId: 'deleteWmsVlmDevice', description: 'Delete a vertical lift module (soft delete). A lift with open requests cannot be deleted.', summary: 'Delete a vertical lift module', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Device deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $record = WmsVlmDevice::query()->findOrFail($id);
        $this->authorize('delete', $record);
        $this->service->delete($record);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/wms/vlm/devices/{id}/rotate-secret', operationId: 'rotateWmsVlmDeviceSecret', description: 'Issue a new callback secret for the lift; the previous one stops working. The secret is returned once.', summary: 'Rotate the callback secret of a lift', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'New secret', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function rotateSecret(string $id): JsonResponse
    {
        $record = WmsVlmDevice::query()->findOrFail($id);
        $this->authorize('update', $record);
        $secret = $this->service->rotateSecret($record);

        return response()->json(['data' => ['callback_secret' => $secret, 'callback_url' => route('api.v1.wms.vlm.callback', ['deviceId' => $record->id])]]);
    }

    #[OA\Post(path: '/api/v1/wms/vlm/devices/{id}/ping', operationId: 'pingWmsVlmDevice', description: 'Ask the gateway of the lift whether it answers and record the result on the device.', summary: 'Check the gateway of a lift', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Device with the result of the check', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function ping(string $id): VlmDeviceResource
    {
        $record = WmsVlmDevice::query()->findOrFail($id);
        $this->authorize('update', $record);

        return new VlmDeviceResource($this->service->ping($record));
    }
}
