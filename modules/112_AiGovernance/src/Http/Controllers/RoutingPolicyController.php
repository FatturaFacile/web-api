<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Services\RoutingPolicyService;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\SaveRoutingPolicyRequest;
use Modules\AiGovernance\Http\Resources\RoutingPolicyResource;
use OpenApi\Attributes as OA;

/**
 * Rules of the sovereign LLM router and the connection test.
 */
final class RoutingPolicyController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Get(path: '/api/v1/ai-governance/routing-policies', operationId: 'aiGovernanceRoutingIndex', summary: 'Routing rules by data sensitivity class and feature', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Routing rules')])]
    public function index(RoutingPolicyService $service): JsonResponse
    {
        $this->can('view');

        return $this->successResponse(RoutingPolicyResource::collection($service->list($this->tenantId(), $this->filters())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ai-governance/routing-policies', operationId: 'aiGovernanceRoutingStore', summary: 'Add a routing rule (refused when it would send confidential data to a non sovereign model)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 201, description: 'Routing rule')])]
    public function store(SaveRoutingPolicyRequest $request, RoutingPolicyService $service): JsonResponse
    {
        $this->can('managePolicies');

        return $this->createdResponse(new RoutingPolicyResource($service->create($this->tenantId(), $request->payload(), $this->userId())), $this->message('routing_saved'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/routing-policies/{id}', operationId: 'aiGovernanceRoutingShow', summary: 'A routing rule', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Routing rule')])]
    public function show(string $id, RoutingPolicyService $service): JsonResponse
    {
        $this->can('view');

        return $this->successResponse(new RoutingPolicyResource($service->find($this->tenantId(), $id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/ai-governance/routing-policies/{id}', operationId: 'aiGovernanceRoutingUpdate', summary: 'Change a routing rule (an empty api_key keeps the stored key)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Routing rule')])]
    public function update(SaveRoutingPolicyRequest $request, string $id, RoutingPolicyService $service): JsonResponse
    {
        $this->can('managePolicies');

        return $this->successResponse(new RoutingPolicyResource($service->update($this->tenantId(), $id, $request->payload())), $this->message('routing_saved'));
    }

    #[OA\Delete(path: '/api/v1/ai-governance/routing-policies/{id}', operationId: 'aiGovernanceRoutingDestroy', summary: 'Remove a routing rule', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, RoutingPolicyService $service): JsonResponse
    {
        $this->can('managePolicies');
        $service->delete($this->tenantId(), $id);

        return $this->successResponse(null, $this->message('routing_deleted'));
    }

    #[OA\Post(path: '/api/v1/ai-governance/routing-policies/{id}/test', operationId: 'aiGovernanceRoutingTest', summary: 'Test the connection of the primary and the fallback route with a one word prompt', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Test result')])]
    public function test(string $id, RoutingPolicyService $service): JsonResponse
    {
        $this->can('managePolicies');

        return $this->successResponse($service->test($this->tenantId(), $id), $this->message('routing_tested'));
    }
}
