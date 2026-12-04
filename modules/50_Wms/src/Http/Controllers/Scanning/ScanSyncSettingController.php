<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanSyncSettingRequest;
use Modules\Wms\Http\Resources\Scanning\ScanSyncSettingResource;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Models\WmsScanSyncSetting;
use Modules\Wms\Scanning\Services\ScanConflictPolicyService;
use OpenApi\Attributes as OA;

/**
 * The company-wide conflict policy of the offline sync. A scanner profile can override it for the devices that use it.
 */
final class ScanSyncSettingController extends Controller
{
    use InteractsWithScanning;

    public function __construct(private readonly ScanConflictPolicyService $policies) {}

    #[OA\Get(path: '/api/v1/wms/sync/settings', operationId: 'showWmsScanSyncSettings', description: 'The conflict policy applied to a refused offline event before it reaches the supervisor console: manual, server_wins, last_write_wins (by client timestamp) or merge_quantities (count deltas).', summary: 'Show the offline sync settings', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The settings with the available policies'),
    ])]
    public function show(): ScanSyncSettingResource
    {
        $this->authorize('viewAny', WmsScanSyncSetting::class);

        return new ScanSyncSettingResource($this->policies->setting($this->tenantId()));
    }

    #[OA\Put(path: '/api/v1/wms/sync/settings', operationId: 'updateWmsScanSyncSettings', description: 'Sets the company-wide conflict policy of the offline sync. A scanner profile with its own policy keeps it.', summary: 'Update the offline sync settings', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The settings after the change'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function update(ScanSyncSettingRequest $request): ScanSyncSettingResource
    {
        $this->authorize('create', WmsScanSyncSetting::class);
        $setting = $this->policies->update($this->tenantId(), ConflictPolicy::from((string) $request->validated('conflict_policy')));

        return new ScanSyncSettingResource($setting);
    }
}
