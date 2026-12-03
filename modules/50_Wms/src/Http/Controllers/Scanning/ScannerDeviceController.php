<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest;
use Modules\Wms\Http\Requests\Scanning\ScannerDeviceRequest;
use Modules\Wms\Http\Requests\Scanning\ScannerHeartbeatRequest;
use Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Services\ScannerDeviceService;
use Modules\Wms\Scanning\Services\ScannerProvisioningBuilder;
use OpenApi\Attributes as OA;

/**
 * The registry of scanning devices: registration, heartbeat telemetry, assignment and the provisioning profile each terminal
 * loads to configure itself.
 */
final class ScannerDeviceController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    public function __construct(private readonly ScannerDeviceService $devices) {}

    #[OA\Get(path: '/api/v1/wms/devices', operationId: 'listWmsScannerDevices', description: 'Registered scanning devices. Filters: warehouse_id, vendor_driver, status (active, inactive, retired), search.', summary: 'List scanning devices', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Devices'),
    ])]
    public function index(ScanEventFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsScannerDevice::class);
        $filters = $request->validated();

        return ScannerDeviceResource::collection(
            WmsScannerDevice::query()
                ->with(['profile:id,code,name', 'warehouse:id,name'])
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['vendor_driver']), static fn ($query) => $query->where('vendor_driver', $filters['vendor_driver']))
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$needle])->orWhereRaw('LOWER(device_uid) LIKE ?', [$needle]));
                })
                ->orderBy('name')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/devices/register', operationId: 'registerWmsScannerDevice', description: 'Registers a terminal by its unique device id, or refreshes the record of one already known (assignments are kept). A device without a profile gets the default profile of its driver.', summary: 'Register a scanning device', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The registered device'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function register(ScannerDeviceRequest $request): JsonResponse
    {
        $this->authorize('create', WmsScannerDevice::class);
        $device = $this->devices->register($this->tenantId(), $request->validated(), $request->ip());

        return $this->successResponse(new ScannerDeviceResource($device->load(['profile:id,code,name', 'warehouse:id,name'])));
    }

    #[OA\Get(path: '/api/v1/wms/devices/{id}', operationId: 'showWmsScannerDevice', description: 'A scanning device with its profile and last telemetry.', summary: 'Show a scanning device', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Device'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): ScannerDeviceResource
    {
        $device = WmsScannerDevice::query()->with(['profile:id,code,name', 'warehouse:id,name'])->findOrFail($id);
        $this->authorize('view', $device);

        return new ScannerDeviceResource($device);
    }

    #[OA\Put(path: '/api/v1/wms/devices/{id}', operationId: 'updateWmsScannerDevice', description: 'Changes the name, warehouse, zone, profile, operator assignment or status of a device.', summary: 'Update a scanning device', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Device updated'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(ScannerDeviceRequest $request, string $id): ScannerDeviceResource
    {
        $device = WmsScannerDevice::query()->findOrFail($id);
        $this->authorize('update', $device);
        $device->update($request->validated());

        return new ScannerDeviceResource($device->refresh()->load(['profile:id,code,name', 'warehouse:id,name']));
    }

    #[OA\Delete(path: '/api/v1/wms/devices/{id}', operationId: 'deleteWmsScannerDevice', description: 'Removes a device from the registry; its scan history stays.', summary: 'Delete a scanning device', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Device deleted'),
    ])]
    public function destroy(string $id): Response
    {
        $device = WmsScannerDevice::query()->findOrFail($id);
        $this->authorize('delete', $device);
        $device->delete();

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/wms/devices/{id}/heartbeat', operationId: 'heartbeatWmsScannerDevice', description: 'Telemetry of a device: battery, charging state, connectivity, app version and free-form details.', summary: 'Device heartbeat', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'The device after the heartbeat'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function heartbeat(ScannerHeartbeatRequest $request, string $id): JsonResponse
    {
        $device = WmsScannerDevice::query()->findOrFail($id);
        $this->authorize('update', $device);

        return $this->successResponse(new ScannerDeviceResource($this->devices->heartbeat($device, $request->validated(), $request->ip())));
    }

    #[OA\Get(path: '/api/v1/wms/devices/{id}/provisioning', operationId: 'provisionWmsScannerDevice', description: 'The configuration payload that sets the terminal up: Zebra DataWedge SET_CONFIG profile, Honeywell data collection claim, Datalogic DecodeWedge settings, UHF RFID reader settings, camera settings or keyboard wedge settings. With download=1 the payload is sent as a JSON file.', summary: 'Provisioning profile of a device', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'download', in: 'query', required: false, schema: new OA\Schema(type: 'boolean'))], responses: [
        new OA\Response(response: 200, description: 'Provisioning payload'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function provisioning(Request $request, string $id, ScannerProvisioningBuilder $builder): JsonResponse|\Symfony\Component\HttpFoundation\Response
    {
        $device = WmsScannerDevice::query()->with('profile')->findOrFail($id);
        $this->authorize('view', $device);
        $profile = $builder->build($device, $device->profile);

        if ($request->boolean('download')) {
            return response(json_encode($profile['payload'], JSON_PRETTY_PRINT | JSON_THROW_ON_ERROR), 200, [
                'Content-Type' => 'application/json',
                'Content-Disposition' => 'attachment; filename="'.$profile['filename'].'"',
            ]);
        }

        return $this->successResponse($profile);
    }
}
