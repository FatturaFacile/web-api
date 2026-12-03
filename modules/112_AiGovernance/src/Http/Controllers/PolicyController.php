<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Services\AiPolicyService;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\UpdatePolicyRequest;
use Modules\AiGovernance\Http\Resources\PolicyResource;
use OpenApi\Attributes as OA;

/**
 * Tenant AI governance and PII redaction settings.
 */
final class PolicyController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Get(path: '/api/v1/ai-governance/policy', operationId: 'aiGovernancePolicyShow', summary: 'AI governance and PII redaction settings of the company', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function show(AiPolicyService $service): JsonResponse
    {
        $this->can('view');

        return $this->successResponse(new PolicyResource($service->forTenant($this->tenantId())), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/ai-governance/policy', operationId: 'aiGovernancePolicyUpdate', summary: 'Change the redaction mode, vault TTL, detectors, human review rules, zero data retention and regions', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function update(UpdatePolicyRequest $request, AiPolicyService $service): JsonResponse
    {
        $this->can('managePolicies');

        return $this->successResponse(new PolicyResource($service->update($this->tenantId(), $request->validated(), $this->userId())), $this->message('policy_saved'));
    }
}
