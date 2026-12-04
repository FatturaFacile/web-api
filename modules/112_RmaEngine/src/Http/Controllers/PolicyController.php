<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\RmaEngine\Application\Services\RmaPolicyService;
use Modules\RmaEngine\Http\Controllers\Concerns\InteractsWithRma;
use Modules\RmaEngine\Http\Requests\UpdatePolicyRequest;
use Modules\RmaEngine\Http\Resources\RmaPolicyResource;
use Modules\RmaEngine\Models\RmaAuthorization;
use OpenApi\Attributes as OA;

/**
 * Return policies per legal entity (return window, warranty, restocking fee, default carrier).
 */
final class PolicyController extends Controller
{
    use InteractsWithRma;

    public function __construct(private readonly RmaPolicyService $policies) {}

    #[OA\Get(path: '/api/v1/rma-engine/policies', operationId: 'rmaEnginePolicies', summary: 'Return policies of the company', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function index(): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);

        return $this->successResponse(RmaPolicyResource::collection($this->policies->all($this->tenantId()))->resolve());
    }

    #[OA\Put(path: '/api/v1/rma-engine/policies', operationId: 'rmaEnginePolicyUpsert', summary: 'Create or update the return policy of a legal entity', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function upsert(UpdatePolicyRequest $request): JsonResponse
    {
        $this->authorize('approve', new RmaAuthorization(['tenant_id' => $this->tenantId()]));

        return $this->successResponse((new RmaPolicyResource($this->policies->upsert($this->tenantId(), $request->validated())))->resolve());
    }
}
