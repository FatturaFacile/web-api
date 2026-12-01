<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ConflictResolveRequest;
use Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest;
use Modules\Wms\Http\Requests\Scanning\SyncPullRequest;
use Modules\Wms\Http\Requests\Scanning\SyncPushRequest;
use Modules\Wms\Http\Resources\Scanning\ScanSyncLogResource;
use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;
use Modules\Wms\Scanning\Services\ScanSnapshotService;
use Modules\Wms\Scanning\Services\ScanSyncService;
use OpenApi\Attributes as OA;

/**
 * Offline synchronisation of the terminals: the master data snapshot they pull, the idempotent push of their queued scans and the
 * conflicts a supervisor resolves.
 */
final class ScanSyncController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    public function __construct(
        private readonly ScanSyncService $sync,
        private readonly ScanSnapshotService $snapshot,
    ) {}

    #[OA\Post(path: '/api/v1/wms/sync/pull', operationId: 'pullWmsScanSnapshot', description: 'Master data snapshot for offline work: item barcodes, bins, the GS1 rules, the open pick lines and count sessions and the profile of the device. With since, only what changed after the previous cursor.', summary: 'Pull the offline snapshot', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The snapshot with its new cursor'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function pull(SyncPullRequest $request): JsonResponse
    {
        return $this->successResponse($this->snapshot->pull($this->tenantId(), $request->validated()));
    }

    #[OA\Post(path: '/api/v1/wms/sync/push', operationId: 'pushWmsScanEvents', description: 'Posts the queue of a terminal. Events are applied in sequence order; each carries client_event_uuid, device_uid, sequence_number and scanned_at (UTC). A duplicate returns its first result with already_processed true and posts nothing; an event the rules refuse becomes a conflict for a supervisor.', summary: 'Push offline scan events', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'The result of every event, with the counts of processed, duplicate and conflicting ones'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function push(SyncPushRequest $request): JsonResponse
    {
        return $this->successResponse($this->sync->push($this->tenantId(), (string) $this->userId(), $request->events()));
    }

    #[OA\Get(path: '/api/v1/wms/sync/logs', operationId: 'listWmsScanSyncLogs', description: 'The events terminals sent from their offline queue. Filters: device_id, sync_status, workflow, from, to, search (device or client uuid).', summary: 'List the offline sync log', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Sync log entries'),
    ])]
    public function index(ScanEventFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsScanSyncLog::class);
        $filters = $request->validated();

        return ScanSyncLogResource::collection(
            WmsScanSyncLog::query()
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['device_id']), static fn ($query) => $query->where('device_id', $filters['device_id']))
                ->when(isset($filters['sync_status']), static fn ($query) => $query->where('status', $filters['sync_status']))
                ->when(isset($filters['workflow']), static fn ($query) => $query->where('workflow', $filters['workflow']))
                ->when(isset($filters['from']), static fn ($query) => $query->where('scanned_at', '>=', $filters['from']))
                ->when(isset($filters['to']), static fn ($query) => $query->where('scanned_at', '<=', $filters['to']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $needle = '%'.mb_strtolower((string) $filters['search']).'%';
                    $query->where(static fn ($inner) => $inner->whereRaw('LOWER(device_uid) LIKE ?', [$needle])->orWhereRaw('LOWER(client_event_uuid) LIKE ?', [$needle]));
                })
                ->orderByDesc('scanned_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Get(path: '/api/v1/wms/sync/conflicts', operationId: 'listWmsScanConflicts', description: 'The offline events the server could not apply and a supervisor has not yet resolved.', summary: 'List open sync conflicts', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], responses: [
        new OA\Response(response: 200, description: 'Open conflicts'),
    ])]
    public function conflicts(ScanEventFilterRequest $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', WmsScanSyncLog::class);
        $filters = $request->validated();

        return ScanSyncLogResource::collection(
            WmsScanSyncLog::query()
                ->where('tenant_id', $this->tenantId())
                ->where('status', SyncStatus::Conflict->value)
                ->when(isset($filters['device_id']), static fn ($query) => $query->where('device_id', $filters['device_id']))
                ->when(isset($filters['workflow']), static fn ($query) => $query->where('workflow', $filters['workflow']))
                ->orderBy('scanned_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/wms/sync/conflicts/{id}/resolve', operationId: 'resolveWmsScanConflict', description: 'Supervisor decision on a conflicting offline event: retry (apply it again now), accept (it was handled by hand) or discard. A retry refused again stays a conflict with the new reason.', summary: 'Resolve a sync conflict', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'The conflict after the decision'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function resolve(ConflictResolveRequest $request, string $id): JsonResponse
    {
        $log = WmsScanSyncLog::query()->findOrFail($id);
        $this->authorize('update', $log);
        $data = $request->validated();
        $this->sync->resolve($log, (string) $data['action'], $data['note'] ?? null, (string) $this->userId());

        return $this->successResponse(new ScanSyncLogResource($log->refresh()));
    }
}
