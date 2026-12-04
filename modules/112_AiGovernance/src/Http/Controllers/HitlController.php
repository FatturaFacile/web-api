<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Services\HitlService;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\ReviewHitlRequest;
use Modules\AiGovernance\Http\Resources\AuditLogResource;
use OpenApi\Attributes as OA;

/**
 * Human in the loop review of AI results that would change accounting, tax or HR data.
 */
final class HitlController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Post(path: '/api/v1/ai-governance/hitl/{auditLogId}/approve', operationId: 'aiGovernanceHitlApprove', summary: 'Approve a pending AI result', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function approve(ReviewHitlRequest $request, string $auditLogId, HitlService $service): JsonResponse
    {
        $this->can('reviewHitl');

        return $this->successResponse(new AuditLogResource($service->approve($this->tenantId(), $auditLogId, (string) $this->userId(), $request->validated('notes'))), $this->message('hitl_approved'));
    }

    #[OA\Post(path: '/api/v1/ai-governance/hitl/{auditLogId}/reject', operationId: 'aiGovernanceHitlReject', summary: 'Reject a pending AI result (notes required)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Record')])]
    public function reject(ReviewHitlRequest $request, string $auditLogId, HitlService $service): JsonResponse
    {
        $this->can('reviewHitl');

        return $this->successResponse(new AuditLogResource($service->reject($this->tenantId(), $auditLogId, (string) $this->userId(), $request->validated('notes'))), $this->message('hitl_rejected'));
    }
}
