<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Inventory\Contracts\InventoryCountServiceInterface;
use Modules\Inventory\Models\InventoryCountSession;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanBurstRequest;
use Modules\Wms\Http\Requests\Scanning\ScanReconcileRequest;
use Modules\Wms\Scanning\Services\ScanSyncService;
use Modules\Wms\Scanning\Workflows\InventoryCountWorkflow;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Rapid cycle count by scanning: burst scans, the variance summary of the session and its approval by a supervisor.
 */
final class ScanCountController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    #[OA\Post(path: '/api/v1/wms/inventory-counts/{id}/scan-burst', operationId: 'scanBurstWmsInventoryCount', description: 'A burst of barcode, GS1 or RFID EPC scans on an open count session: each scan adds one unit (or the count carried by the code) to the count line of the current bin; a bin barcode switches the bin; a tag read twice counts once; mode "set" replaces the count of a line with a typed quantity. Idempotent by client_event_uuid.', summary: 'Burst-scan a count session', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'The counted lines and the feedback directive'),
        new OA\Response(response: 422, description: 'The count session is closed or the scans were refused'),
    ])]
    public function burst(ScanBurstRequest $request, string $id, ScanSyncService $ledger): JsonResponse
    {
        // Who may count, and whether the session still takes counts, is decided by the flow (a closed session answers with feedback).
        $this->authorize('view', InventoryCountSession::query()->findOrFail($id));
        $result = $ledger->submit($this->tenantId(), (string) $this->userId(), $request->event($id), false);

        if ($result['status'] === 'conflict' && ! $result['already_processed']) {
            return response()->json(['success' => false, 'message' => (string) ($result['conflict']['message'] ?? ''), 'data' => $result, 'meta' => (object) []], Response::HTTP_UNPROCESSABLE_ENTITY);
        }

        return $this->successResponse($result);
    }

    #[OA\Get(path: '/api/v1/wms/inventory-counts/{id}/summary', operationId: 'summaryWmsInventoryCount', description: 'Counted and uncounted lines of a session with the variance against the system quantity. A blind session hides the system quantity unless reveal=1 is sent (supervisors).', summary: 'Variance summary of a count session', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'reveal', in: 'query', required: false, schema: new OA\Schema(type: 'boolean'))], responses: [
        new OA\Response(response: 200, description: 'Variance summary'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function summary(Request $request, string $id, InventoryCountWorkflow $workflow): JsonResponse
    {
        $session = InventoryCountSession::query()->findOrFail($id);
        $reveal = $request->boolean('reveal');
        $this->authorize('view', $session);

        if ($reveal) {
            $this->authorize('viewVariance', $session);
        }

        return $this->successResponse($workflow->summary($session, $reveal));
    }

    #[OA\Post(path: '/api/v1/wms/inventory-counts/{id}/reconcile', operationId: 'reconcileWmsInventoryCount', description: 'Supervisor review: approves the count and posts the differences as a stock adjustment (the approval levels of the count policy apply).', summary: 'Approve a count and post the adjustment', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'The adjustment that was posted'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function reconcile(ScanReconcileRequest $request, string $id, InventoryCountServiceInterface $counts): JsonResponse
    {
        $session = InventoryCountSession::query()->findOrFail($id);
        $this->authorize('reconcile', $session);
        $adjustment = $counts->reconcileSession($session, (string) $this->userId());

        return $this->successResponse(['adjustment_id' => (string) $adjustment->id, 'session_id' => (string) $session->id]);
    }
}
