<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Scanning;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithScanning;
use Modules\Wms\Http\Requests\Scanning\ScanCommitRequest;
use Modules\Wms\Http\Requests\Scanning\ScanVerifyRequest;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Services\ScanSyncService;
use Modules\Wms\Scanning\Services\ScanWorkflowService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The guided flows of the handheld: receiving, putaway, picking, packing and inventory count. Verifying a scan reads only and
 * answers with the feedback directive (colour, vibration, tone, error code, next scan); posting is idempotent by client event uuid.
 */
final class ScanWorkflowController extends Controller
{
    use ApiResponse;
    use InteractsWithScanning;

    public function __construct(
        private readonly ScanWorkflowService $workflows,
        private readonly ScanSyncService $ledger,
    ) {}

    #[OA\Post(path: '/api/v1/wms/scanning/workflows/{workflow}/verify', operationId: 'verifyWmsScan', description: 'Checks one scan of a guided flow without posting anything (wrong bin, wrong item or lot, expired, over receipt, serial rules...). The answer carries the feedback directive: feedback_signal (success, warning, error), haptic_pattern, audio_cue, error_code and next_expected_scan.', summary: 'Verify a scan of a guided flow', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(name: 'workflow', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receiving', 'putaway', 'picking', 'packing', 'inventory_count', 'transfer']))], responses: [
        new OA\Response(response: 200, description: 'The verification with its feedback directive'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function verify(ScanVerifyRequest $request, string $workflow): JsonResponse
    {
        return $this->successResponse($this->workflows->verify($this->tenantId(), $this->userId(), ScanWorkflow::from($workflow), $request->flowPayload()));
    }

    #[OA\Post(path: '/api/v1/wms/scanning/workflows/{workflow}/commit', operationId: 'commitWmsScan', description: 'Posts a step of a guided flow (goods receipt, putaway move, pick confirmation, packing, count scan, transfer move / shipment / receipt). A resend with the same client_event_uuid returns the first answer with already_processed true and posts nothing. A scan the rules refuse answers 422 with the feedback directive.', summary: 'Post a step of a guided flow', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Scanning'], parameters: [new OA\Parameter(name: 'workflow', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['receiving', 'putaway', 'picking', 'packing', 'inventory_count', 'transfer']))], responses: [
        new OA\Response(response: 200, description: 'The step was posted (or was already)'),
        new OA\Response(response: 422, description: 'The warehouse rules refuse the scan; the body carries the feedback directive'),
    ])]
    public function commit(ScanCommitRequest $request, string $workflow): JsonResponse
    {
        $result = $this->ledger->submit($this->tenantId(), (string) $this->userId(), $request->event($workflow), false);

        if ($result['status'] === 'conflict' && ! $result['already_processed']) {
            return response()->json(['success' => false, 'message' => (string) ($result['conflict']['message'] ?? ''), 'data' => $result, 'meta' => (object) []], Response::HTTP_UNPROCESSABLE_ENTITY);
        }

        return $this->successResponse($result, '', Response::HTTP_OK);
    }
}
