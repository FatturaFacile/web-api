<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\User;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\LeaveManagement\Http\Controllers\Concerns\ResolvesLeaveContext;
use Modules\LeaveManagement\Http\Requests\DecideApprovalStepRequest;
use Modules\LeaveManagement\Http\Requests\SaveLeaveApprovalChainRequest;
use Modules\LeaveManagement\Http\Requests\SaveLeaveApprovalDelegationRequest;
use Modules\LeaveManagement\Http\Resources\LeaveApprovalChainResource;
use Modules\LeaveManagement\Http\Resources\LeaveApprovalDelegationResource;
use Modules\LeaveManagement\Http\Resources\LeaveApprovalStepResource;
use Modules\LeaveManagement\Http\Resources\LeaveRequestResource;
use Modules\LeaveManagement\Models\LeaveApprovalChain;
use Modules\LeaveManagement\Models\LeaveApprovalDelegation;
use Modules\LeaveManagement\Models\LeaveRequest;
use Modules\LeaveManagement\Services\LeaveApprovalChainManager;
use Modules\LeaveManagement\Services\LeaveApprovalChainService;
use OpenApi\Attributes as OA;

/**
 * Native multi-step approval: chain configuration per leave type, the steps of a request, the decision of the current
 * step and the delegation of approvals to a substitute.
 */
final class LeaveApprovalController extends Controller
{
    use ApiResponse;
    use ResolvesLeaveContext;

    public function __construct(private readonly LeaveApprovalChainManager $manager, private readonly LeaveApprovalChainService $chains) {}

    #[OA\Get(path: '/api/v1/leave-management/approval-chains', operationId: 'leaveMgmtListApprovalChains', summary: 'Approval chains per leave type', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], responses: [new OA\Response(response: 200, description: 'The chains')])]
    public function chains(): JsonResponse
    {
        return $this->successResponse(LeaveApprovalChainResource::collection(
            LeaveApprovalChain::query()->where('tenant_id', $this->tenantId())->with('steps')->orderBy('leave_type')->get(),
        ));
    }

    #[OA\Post(path: '/api/v1/leave-management/approval-chains', operationId: 'leaveMgmtCreateApprovalChain', summary: 'Create the approval chain of a leave type (1 to 3 steps)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], responses: [new OA\Response(response: 201, description: 'The chain')])]
    public function storeChain(SaveLeaveApprovalChainRequest $request): JsonResponse
    {
        /** @var array{name: string, leave_type: string, country?: string|null, is_active?: bool, steps: list<array{approver_kind: string, approver_role?: string|null, approver_user_id?: string|null, label?: string|null}>} $data */
        $data = $request->validated();

        return $this->successResponse(new LeaveApprovalChainResource($this->manager->save($this->tenantId(), $data, null, $this->userId($request))), statusCode: 201);
    }

    #[OA\Put(path: '/api/v1/leave-management/approval-chains/{id}', operationId: 'leaveMgmtUpdateApprovalChain', summary: 'Replace an approval chain', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The chain')])]
    public function updateChain(SaveLeaveApprovalChainRequest $request, string $id): JsonResponse
    {
        $chain = LeaveApprovalChain::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        /** @var array{name: string, leave_type: string, country?: string|null, is_active?: bool, steps: list<array{approver_kind: string, approver_role?: string|null, approver_user_id?: string|null, label?: string|null}>} $data */
        $data = $request->validated();

        return $this->successResponse(new LeaveApprovalChainResource($this->manager->save($this->tenantId(), $data, $chain, $this->userId($request))));
    }

    #[OA\Delete(path: '/api/v1/leave-management/approval-chains/{id}', operationId: 'leaveMgmtDeleteApprovalChain', summary: 'Delete an approval chain (requests in flight keep their steps)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyChain(string $id): JsonResponse
    {
        Gate::authorize('manageConfiguration', LeaveRequest::class);
        LeaveApprovalChain::query()->where('tenant_id', $this->tenantId())->findOrFail($id)->delete();

        return $this->successResponse(null);
    }

    #[OA\Get(path: '/api/v1/leave-management/requests/{id}/approval-steps', operationId: 'leaveMgmtApprovalSteps', summary: 'Approval steps of a leave request', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The steps')])]
    public function steps(Request $request, string $id): JsonResponse
    {
        $leave = LeaveRequest::query()->where('tenant_id', $this->tenantId())->with(['employee:id,user_id', 'approvalSteps'])->findOrFail($id);

        $isApprover = $leave->approvalSteps->contains(fn ($s): bool => (string) $s->approver_user_id === (string) $request->user()?->id);

        if (! Gate::allows('manageConfiguration', LeaveRequest::class) && ! $isApprover && $leave->employee?->user_id !== $request->user()?->id) {
            abort(403);
        }

        return $this->successResponse(LeaveApprovalStepResource::collection($leave->approvalSteps));
    }

    #[OA\Post(path: '/api/v1/leave-management/requests/{id}/decisions', operationId: 'leaveMgmtDecideApprovalStep', summary: 'Approve or reject the current approval step', description: 'Only the approver of the current step, or an active substitute, can decide. The balance moves on the final approval.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The request after the decision'), new OA\Response(response: 403, description: 'Not the approver')])]
    public function decide(DecideApprovalStepRequest $request, string $id): JsonResponse
    {
        $leave = LeaveRequest::query()->where('tenant_id', $this->tenantId())->findOrFail($id);
        /** @var User $user */
        $user = $request->user();
        $updated = $this->chains->decide($leave, $user, (string) $request->validated('decision'), $request->validated('comment'));

        return $this->successResponse(new LeaveRequestResource($updated->load('approvalSteps')));
    }

    #[OA\Get(path: '/api/v1/leave-management/approvals/pending', operationId: 'leaveMgmtPendingApprovals', summary: 'Approval steps waiting for me (as approver or substitute)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], responses: [new OA\Response(response: 200, description: 'The steps')])]
    public function pending(Request $request): JsonResponse
    {
        /** @var User $user */
        $user = $request->user();

        return $this->successResponse(LeaveApprovalStepResource::collection($this->chains->pendingFor($user, $this->tenantId())));
    }

    #[OA\Get(path: '/api/v1/leave-management/approval-delegations', operationId: 'leaveMgmtListDelegations', summary: 'Approval delegations (own, or all for HR)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], responses: [new OA\Response(response: 200, description: 'The delegations')])]
    public function delegations(Request $request): JsonResponse
    {
        $me = (string) $this->userId($request);
        $all = Gate::allows('manageConfiguration', LeaveRequest::class);

        return $this->successResponse(LeaveApprovalDelegationResource::collection(
            LeaveApprovalDelegation::query()->where('tenant_id', $this->tenantId())
                ->when(! $all, fn ($q) => $q->where(fn ($w) => $w->where('delegator_user_id', $me)->orWhere('delegate_user_id', $me)))
                ->orderByDesc('valid_from')->get(),
        ));
    }

    #[OA\Post(path: '/api/v1/leave-management/approval-delegations', operationId: 'leaveMgmtCreateDelegation', summary: 'Delegate approvals to a substitute for a period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], responses: [new OA\Response(response: 201, description: 'The delegation')])]
    public function storeDelegation(SaveLeaveApprovalDelegationRequest $request): JsonResponse
    {
        $me = (string) $this->userId($request);
        $delegator = (string) ($request->validated('delegator_user_id') ?? $me);

        if ($delegator !== $me) {
            Gate::authorize('manageConfiguration', LeaveRequest::class);
        }

        return $this->successResponse(new LeaveApprovalDelegationResource($this->manager->createDelegation(
            $this->tenantId(), $delegator, (string) $request->validated('delegate_user_id'), (string) $request->validated('valid_from'), (string) $request->validated('valid_to'), $request->validated('reason'), $me,
        )), statusCode: 201);
    }

    #[OA\Delete(path: '/api/v1/leave-management/approval-delegations/{id}', operationId: 'leaveMgmtRevokeDelegation', summary: 'Revoke a delegation', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Leave Management'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The revoked delegation')])]
    public function revokeDelegation(Request $request, string $id): JsonResponse
    {
        $delegation = LeaveApprovalDelegation::query()->where('tenant_id', $this->tenantId())->findOrFail($id);

        if ((string) $delegation->delegator_user_id !== (string) $this->userId($request)) {
            Gate::authorize('manageConfiguration', LeaveRequest::class);
        }

        return $this->successResponse(new LeaveApprovalDelegationResource($this->manager->revokeDelegation($delegation)));
    }
}
