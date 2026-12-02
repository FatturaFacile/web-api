<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Exceptions\BusinessRuleException;
use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest;
use Modules\Wms\Http\Requests\Scanning\ScannerProfileRequest;
use Modules\Wms\Http\Resources\Scanning\ScannerProfileResource;
use Modules\Wms\Scanning\Models\WmsScannerProfile;
use Modules\Wms\Scanning\Services\ScannerProfileService;
use OpenApi\Attributes as OA;

/**
 * Scanner hardware profiles: Zebra DataWedge, Honeywell, Datalogic, UHF RFID, camera and keyboard wedge settings that devices share.
 */
final class ScannerProfileController extends Controller
{
    use InteractsWithScanning;

    public function __construct(private readonly ScannerProfileService $profiles) {}

    #[OA\Get(path: '/api/v1/wms/scanner-profiles', operationId: 'listWmsScannerProfiles', description: 'Scanner hardware profiles. Filters: vendor_driver, search.', summary: 'List scanner profiles', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Profiles'),
    ])]
    public function index(ScanEventFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsScannerProfile::class);
        $filters = $request->validated();

        return ScannerProfileResource::collection(
            WmsScannerProfile::query()
                ->withCount('devices')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['vendor_driver']), static fn ($query) => $query->where('vendor_driver', $filters['vendor_driver']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$needle])->orWhereRaw('LOWER(name) LIKE ?', [$needle]));
                })
                ->orderBy('code')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/scanner-profiles', operationId: 'storeWmsScannerProfile', description: 'Creates a scanner hardware profile. A default profile is the one a new device of the same driver is given.', summary: 'Create a scanner profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 201, description: 'Profile created'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function store(ScannerProfileRequest $request): JsonResponse
    {
        $this->authorize('create', WmsScannerProfile::class);
        $profile = $this->profiles->create($this->tenantId(), $request->validated());

        return (new ScannerProfileResource($profile))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/wms/scanner-profiles/{id}', operationId: 'showWmsScannerProfile', description: 'A scanner profile with its settings.', summary: 'Show a scanner profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Profile'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function show(string $id): ScannerProfileResource
    {
        $profile = WmsScannerProfile::query()->withCount('devices')->findOrFail($id);
        $this->authorize('view', $profile);

        return new ScannerProfileResource($profile);
    }

    #[OA\Put(path: '/api/v1/wms/scanner-profiles/{id}', operationId: 'updateWmsScannerProfile', description: 'Changes a scanner profile.', summary: 'Update a scanner profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Profile updated'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(ScannerProfileRequest $request, string $id): ScannerProfileResource
    {
        $profile = WmsScannerProfile::query()->findOrFail($id);
        $this->authorize('update', $profile);

        return new ScannerProfileResource($this->profiles->update($profile, $request->validated()));
    }

    #[OA\Delete(path: '/api/v1/wms/scanner-profiles/{id}', operationId: 'deleteWmsScannerProfile', description: 'Deletes a scanner profile that no device uses.', summary: 'Delete a scanner profile', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 204, description: 'Profile deleted'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function destroy(string $id): Response
    {
        $profile = WmsScannerProfile::query()->findOrFail($id);
        $this->authorize('delete', $profile);

        if ($profile->devices()->exists()) {
            throw new BusinessRuleException(__('wms_scanning.errors.profile_in_use'));
        }

        $profile->delete();

        return response()->noContent();
    }
}
