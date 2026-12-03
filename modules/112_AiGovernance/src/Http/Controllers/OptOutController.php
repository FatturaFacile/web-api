<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Services\OptOutService;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\OptOutRequest;
use Modules\AiGovernance\Http\Requests\SelfOptOutRequest;
use Modules\AiGovernance\Http\Resources\OptOutResource;
use OpenApi\Attributes as OA;

/**
 * Right to object to the AI processing: the registry of the DPO and the self service of every user.
 */
final class OptOutController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Get(path: '/api/v1/ai-governance/opt-outs', operationId: 'aiGovernanceOptOutsIndex', summary: 'Opt-out registry (filters: subject_type, subject_id, active)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Opt-outs')])]
    public function index(OptOutService $service): JsonResponse
    {
        $this->can('manageOptOuts');

        return $this->paged($service->paginate($this->tenantId(), $this->filters(), $this->perPage()), OptOutResource::class);
    }

    #[OA\Post(path: '/api/v1/ai-governance/opt-outs', operationId: 'aiGovernanceOptOutsStore', summary: 'Register the objection of a user, customer, supplier or employee (effective immediately)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 201, description: 'Opt-out')])]
    public function store(OptOutRequest $request, OptOutService $service): JsonResponse
    {
        $this->can('manageOptOuts');
        $data = $request->validated();

        return $this->createdResponse(new OptOutResource($service->optOut($this->tenantId(), OptOutSubjectType::from($data['subject_type']), $data['subject_id'], $data['reason'] ?? null, $this->userId())), $this->message('opt_out_saved'));
    }

    #[OA\Delete(path: '/api/v1/ai-governance/opt-outs/{id}', operationId: 'aiGovernanceOptOutsDestroy', summary: 'Revoke an opt-out (the row stays as evidence)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Opt-out')])]
    public function destroy(string $id, OptOutService $service): JsonResponse
    {
        $this->can('manageOptOuts');

        return $this->successResponse(new OptOutResource($service->revoke($this->tenantId(), $id, $this->userId())), $this->message('opt_out_revoked'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/opt-outs/status', operationId: 'aiGovernanceOptOutsStatus', summary: 'Whether a subject objected (subject_type, subject_id); any member may ask', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Status')])]
    public function status(OptOutService $service): JsonResponse
    {
        $this->can('selfService');
        $type = OptOutSubjectType::tryFrom((string) request()->query('subject_type'));
        $subjectId = (string) request()->query('subject_id');
        $active = $type === null ? null : $service->status($this->tenantId(), $type, $subjectId);

        return $this->successResponse(['opted_out' => $active !== null, 'opt_out' => $active === null ? null : new OptOutResource($active)], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/me/opt-out', operationId: 'aiGovernanceMeOptOutShow', summary: 'Whether the signed-in user objected to the AI processing of the own requests', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Status')])]
    public function showSelf(OptOutService $service): JsonResponse
    {
        $this->can('selfService');
        $active = $service->status($this->tenantId(), OptOutSubjectType::USER, (string) $this->userId());

        return $this->successResponse(['opted_out' => $active !== null, 'opt_out' => $active === null ? null : new OptOutResource($active)], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/ai-governance/me/opt-out', operationId: 'aiGovernanceMeOptOutUpdate', summary: 'The signed-in user objects to, or accepts again, the AI processing of the own requests', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Status')])]
    public function updateSelf(SelfOptOutRequest $request, OptOutService $service): JsonResponse
    {
        $this->can('selfService');
        $tenantId = $this->tenantId();
        $userId = (string) $this->userId();

        if ($request->boolean('opted_out')) {
            $active = $service->optOut($tenantId, OptOutSubjectType::USER, $userId, $request->validated('reason'), $userId);
        } else {
            $existing = $service->status($tenantId, OptOutSubjectType::USER, $userId);
            $active = null;

            if ($existing !== null) {
                $service->revoke($tenantId, (string) $existing->getKey(), $userId);
            }
        }

        return $this->successResponse(['opted_out' => $active !== null, 'opt_out' => $active === null ? null : new OptOutResource($active)], $this->message($active !== null ? 'opt_out_saved' : 'opt_out_revoked'));
    }
}
