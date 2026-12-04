<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\ProposalDecisionRequest;
use Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Services\OrderChangeProposalService;
use OpenApi\Attributes as OA;

/**
 * The queue of the change proposals of the suppliers for the buyers: review them side by side with the order, approve
 * (the order is amended) or reject with a reason.
 */
final class OrderChangeProposalController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly OrderChangeProposalService $proposals) {}

    #[OA\Get(path: '/api/v1/supplier-portal/change-proposals', operationId: 'listSupplierOrderChangeProposals', description: 'Paginated change proposals of the suppliers, newest first. Filters: status, supplier_id, purchase_order_id.', summary: 'List order change proposals', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['PENDING', 'APPROVED', 'REJECTED', 'WITHDRAWN'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'purchase_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Proposals', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpOrderChangeProposal'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', OrderChangeProposal::class);
        $request->validate([
            'status' => ['nullable', Rule::in(ProposalStatus::values())],
            'supplier_id' => ['nullable', 'uuid'],
            'purchase_order_id' => ['nullable', 'uuid'],
        ]);

        return OrderChangeProposalResource::collection($this->proposals->paginateForTenant(
            $this->tenantId(),
            ['status' => $request->query('status'), 'supplier_id' => $request->query('supplier_id'), 'purchase_order_id' => $request->query('purchase_order_id')],
            $this->perPage(),
        ));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/change-proposals/{id}', operationId: 'showSupplierOrderChangeProposal', description: 'A change proposal with, per line, the original and the proposed quantity, price and date side by side and the variance (quantity percent, price percent, delivery days).', summary: 'Show an order change proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Proposal', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): OrderChangeProposalResource
    {
        $proposal = $this->proposals->forTenant($this->tenantId(), $id);
        $this->authorize('view', $proposal);

        return new OrderChangeProposalResource($proposal);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/change-proposals/{id}/approve', operationId: 'approveSupplierOrderChangeProposal', description: 'Approves the proposal and applies it to the purchase order in one transaction, through the procurement services: the supplier confirmation is recorded with its variances, line quantities, prices and dates, the order totals, the framework agreement consumption, the budget spend lock and the budget commitment follow. Owners, administrators, purchasing, procurement managers or supplier_portal.orders_decide. Error codes: PROPOSAL_NOT_PENDING, PROPOSAL_STALE, PROPOSAL_QUANTITY_BELOW_RECEIVED, ORDER_STATUS_NOT_ALLOWED, CONTRACT_EXCEEDED.', summary: 'Approve an order change proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'reason', type: 'string', nullable: true)])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Approved', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function approve(ProposalDecisionRequest $request, string $id): OrderChangeProposalResource
    {
        $proposal = $this->proposals->forTenant($this->tenantId(), $id);
        $this->authorize('decide', $proposal);

        $note = $request->validated('reason');

        return new OrderChangeProposalResource($this->proposals->approve($proposal, (string) $this->userId(), $note !== null ? (string) $note : null));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/change-proposals/{id}/reject', operationId: 'rejectSupplierOrderChangeProposal', description: 'Rejects the proposal with a reason (required); the order stays as it was and the supplier is told. Error code: PROPOSAL_NOT_PENDING.', summary: 'Reject an order change proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['reason'], properties: [new OA\Property(property: 'reason', type: 'string')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Rejected', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function reject(ProposalDecisionRequest $request, string $id): OrderChangeProposalResource
    {
        $proposal = $this->proposals->forTenant($this->tenantId(), $id);
        $this->authorize('decide', $proposal);

        return new OrderChangeProposalResource($this->proposals->reject($proposal, (string) $this->userId(), (string) $request->validated('reason')));
    }
}
