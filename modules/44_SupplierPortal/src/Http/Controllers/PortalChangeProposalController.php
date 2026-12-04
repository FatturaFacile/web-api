<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithPortalSupplier;
use Modules\SupplierPortal\Http\Requests\ChangeProposalRequest;
use Modules\SupplierPortal\Http\Requests\NoPayloadRequest;
use Modules\SupplierPortal\Http\Resources\OrderChangeProposalResource;
use Modules\SupplierPortal\Services\OrderChangeProposalService;
use OpenApi\Attributes as OA;

/**
 * The change proposals of a supplier on its purchase orders: propose, list, show, withdraw. Only the proposals of the
 * supplier that the personal token identifies are ever reachable.
 */
final class PortalChangeProposalController extends Controller
{
    use InteractsWithPortalSupplier;

    public function __construct(private readonly OrderChangeProposalService $proposals) {}

    #[OA\Post(path: '/api/v1/supplier-self-service/purchase-orders/{id}/change-proposals', operationId: 'supplierPortalProposeOrderChange', description: 'Proposes a different quantity, unit price and/or delivery date for lines of the order, with a note per line and for the whole proposal. Only the fields that change are sent. The order does not change until the buyer approves. One open proposal per order; quantity above zero and not below what was received; dates not in the past; prices with at most 4 decimals. Error codes: ORDER_STATUS_NOT_ALLOWED, PROPOSAL_ALREADY_OPEN, PROPOSAL_NO_CHANGES, PROPOSAL_LINE_NOT_IN_ORDER, PROPOSAL_LINE_DUPLICATE, PROPOSAL_INVALID_QUANTITY, PROPOSAL_QUANTITY_BELOW_RECEIVED, PROPOSAL_DATE_IN_PAST.', summary: 'Propose changes to an order', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SpOrderChangeProposalRequest')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 201, description: 'Proposal sent', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(ChangeProposalRequest $request, string $id): JsonResponse
    {
        $proposal = $this->proposals->propose($this->portalSupplier($request), $id, $request->validated(), $this->portalUserId($request));

        return (new OrderChangeProposalResource($proposal->load('purchaseOrder')))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/change-proposals', operationId: 'supplierPortalChangeProposals', description: 'The change proposals of the supplier, newest first. Filters: status, purchase_order_id.', summary: 'My change proposals', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['PENDING', 'APPROVED', 'REJECTED', 'WITHDRAWN'])),
        new OA\Parameter(name: 'purchase_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Proposals', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpOrderChangeProposal'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $request->validate([
            'status' => ['nullable', Rule::in(ProposalStatus::values())],
            'purchase_order_id' => ['nullable', 'uuid'],
        ]);

        return OrderChangeProposalResource::collection($this->proposals->paginateForSupplier(
            $this->portalSupplier($request),
            ['status' => $request->query('status'), 'purchase_order_id' => $request->query('purchase_order_id')],
            $this->perPage($request),
        ));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/change-proposals/{id}', operationId: 'supplierPortalChangeProposal', description: 'A change proposal of the supplier with, per line, the original and the proposed values and the variances, and the decision of the buyer.', summary: 'My change proposal', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Proposal', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(Request $request, string $id): OrderChangeProposalResource
    {
        return new OrderChangeProposalResource($this->proposals->ownProposal($this->portalSupplier($request), $id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/change-proposals/{id}/withdraw', operationId: 'supplierPortalWithdrawChangeProposal', description: 'Takes back a proposal that was not decided yet. Error code: PROPOSAL_NOT_PENDING.', summary: 'Withdraw a change proposal', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Withdrawn', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpOrderChangeProposal')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function withdraw(NoPayloadRequest $request, string $id): OrderChangeProposalResource
    {
        return new OrderChangeProposalResource($this->proposals->withdraw($this->portalSupplier($request), $id));
    }
}
