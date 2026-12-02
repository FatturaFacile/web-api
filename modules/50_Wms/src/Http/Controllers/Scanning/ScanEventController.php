<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest;
use Modules\Wms\Http\Resources\Scanning\ScanEventResource;
use Modules\Wms\Scanning\Models\WmsScanEvent;
use Modules\Wms\Scanning\Services\ScanOverviewService;
use OpenApi\Attributes as OA;

/**
 * The scan activity log and the figures of the supervisor console.
 */
final class ScanEventController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    #[OA\Get(path: '/api/v1/wms/scanning/events', operationId: 'listWmsScanEvents', description: 'Live scan activity: every scan with its device, operator, flow, decoded attributes, feedback and latency. Filters: device_id, warehouse_id, user_id, workflow, signal, from, to, search (raw code or message).', summary: 'List scan activity', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Scan events, newest first'),
    ])]
    public function index(ScanEventFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsScanEvent::class);
        $filters = $request->validated();

        return ScanEventResource::collection(
            WmsScanEvent::query()
                ->with('device:id,name,device_uid')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['device_id']), static fn ($query) => $query->where('device_id', $filters['device_id']))
                ->when(isset($filters['warehouse_id']), static fn ($query) => $query->where('warehouse_id', $filters['warehouse_id']))
                ->when(isset($filters['user_id']), static fn ($query) => $query->where('user_id', $filters['user_id']))
                ->when(isset($filters['workflow']), static fn ($query) => $query->where('workflow', $filters['workflow']))
                ->when(isset($filters['signal']), static fn ($query) => $query->where('signal', $filters['signal']))
                ->when(isset($filters['from']), static fn ($query) => $query->where('scanned_at', '>=', $filters['from']))
                ->when(isset($filters['to']), static fn ($query) => $query->where('scanned_at', '<=', $filters['to']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(raw_scan) LIKE ?', [$needle])->orWhereRaw('LOWER(message) LIKE ?', [$needle]));
                })
                ->orderByDesc('scanned_at')
                ->orderByDesc('id')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/wms/scanning/overview', operationId: 'wmsScanningOverview', description: 'Figures of the last 24 hours: scans by signal and flow, average latency, devices online and open sync conflicts.', summary: 'Scanning overview', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Overview'),
    ])]
    public function overview(ScanEventFilterRequest $request, ScanOverviewService $overview): JsonResponse
    {
        $this->authorize('viewAny', WmsScanEvent::class);

        return $this->successResponse($overview->overview($this->tenantId(), $request->validated('warehouse_id')));
    }
}
