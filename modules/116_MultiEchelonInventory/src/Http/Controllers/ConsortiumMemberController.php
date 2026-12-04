<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\MultiEchelonInventory\Http\Requests\ConsortiumDecisionRequest;
use Modules\MultiEchelonInventory\Http\Requests\InviteConsortiumMemberRequest;
use Modules\MultiEchelonInventory\Http\Requests\RespondConsortiumInvitationRequest;
use Modules\MultiEchelonInventory\Http\Requests\UpdateConsortiumMemberRequest;
use Modules\MultiEchelonInventory\Http\Resources\ConsortiumMemberResource;
use Modules\MultiEchelonInventory\Models\ConsortiumMember;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;
use Modules\MultiEchelonInventory\Services\ConsortiumService;
use OpenApi\Attributes as OA;

/**
 * Members of a purchasing consortium: the coordinator invites and sets the fixed shares, the invited company answers from its own session.
 */
final class ConsortiumMemberController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly ConsortiumService $consortia) {}

    #[OA\Post(path: '/api/v1/inventory-optimization/consortia/{id}/members', operationId: 'inventoryOptimizationConsortiaInvite', summary: 'Invite a company to the consortium (it takes part only after accepting)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Invited'), new OA\Response(response: 409, description: 'Already a member')])]
    public function invite(InviteConsortiumMemberRequest $request, string $id): JsonResponse
    {
        $consortium = PurchasingConsortium::query()->findOrFail($id);
        $member = $this->consortia->invite($consortium, $request->validated('member_tenant_id'), $request->validated('share_pct') === null ? null : (float) $request->validated('share_pct'), $request->user()?->id);

        return $this->successResponse(new ConsortiumMemberResource($member->load('memberTenant:id,name')), __('inventory_optimization.messages.consortium_member_invited'), 201);
    }

    #[OA\Put(path: '/api/v1/inventory-optimization/consortia/{id}/members/{memberId}', operationId: 'inventoryOptimizationConsortiaMemberUpdate', summary: 'Set the fixed share of a member', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'memberId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function update(UpdateConsortiumMemberRequest $request, string $id, string $memberId): JsonResponse
    {
        $member = $this->member($id, $memberId);
        $share = $request->validated('share_pct');
        $member = $this->consortia->updateShare($member, $share === null ? null : (float) $share, $request->user()?->id);

        return $this->successResponse(new ConsortiumMemberResource($member->load('memberTenant:id,name')), __('inventory_optimization.messages.consortium_saved'));
    }

    #[OA\Delete(path: '/api/v1/inventory-optimization/consortia/{id}/members/{memberId}', operationId: 'inventoryOptimizationConsortiaMemberRemove', summary: 'Remove a member (not the coordinator)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'memberId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Removed'), new OA\Response(response: 422, description: 'The coordinator cannot be removed')])]
    public function destroy(ConsortiumDecisionRequest $request, string $id, string $memberId): JsonResponse
    {
        $this->consortia->removeMember($this->member($id, $memberId));

        return $this->successResponse(null, __('inventory_optimization.messages.consortium_member_removed'));
    }

    #[OA\Get(path: '/api/v1/inventory-optimization/consortium-invitations', operationId: 'inventoryOptimizationConsortiumInvitations', summary: 'Invitations and memberships of the company in consortia coordinated by other companies', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], responses: [new OA\Response(response: 200, description: 'Invitations')])]
    public function invitations(): JsonResponse
    {
        return $this->successResponse(ConsortiumMemberResource::collection($this->consortia->invitationsOfCurrentCompany()), __('inventory_optimization.messages.ok'));
    }

    #[OA\Post(path: '/api/v1/inventory-optimization/consortium-invitations/{id}/respond', operationId: 'inventoryOptimizationConsortiumInvitationRespond', summary: 'Accept or decline an invitation, or withdraw from a consortium', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Inventory Optimization'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Answered'), new OA\Response(response: 404, description: 'Not an invitation of this company'), new OA\Response(response: 409, description: 'Not answerable in this state')])]
    public function respond(RespondConsortiumInvitationRequest $request, string $id): JsonResponse
    {
        $member = $this->consortia->respond($id, $request->validated('decision'), $request->user()?->id);

        return $this->successResponse(new ConsortiumMemberResource($member), __('inventory_optimization.messages.consortium_invitation_answered'));
    }

    private function member(string $consortiumId, string $memberId): ConsortiumMember
    {
        PurchasingConsortium::query()->findOrFail($consortiumId);

        return ConsortiumMember::query()->where('consortium_id', $consortiumId)->findOrFail($memberId);
    }
}
