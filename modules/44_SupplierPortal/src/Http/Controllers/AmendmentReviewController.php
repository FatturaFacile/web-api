<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\PortalDecisionRequest;
use Modules\SupplierPortal\Http\Resources\OrderAmendmentResource;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;
use Modules\SupplierPortal\Services\PortalOrderService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;

/**
 * Buyer side: the counter-proposals of suppliers on purchase orders, to approve or refuse.
 */
final class AmendmentReviewController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly PortalOrderService $orders, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-portal/po-amendments', operationId: 'listSupplierPoAmendments', description: 'Counter-proposals of suppliers on purchase orders, newest first. Filters: status, supplier_id, purchase_order_id.', summary: 'List purchase order counter-proposals', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['pending', 'approved', 'rejected', 'withdrawn'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'purchase_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'Counter-proposals', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', PurchaseOrderAmendment::class);
        $request->validate(['status' => ['nullable', Rule::in(PurchaseOrderAmendment::Statuses)]]);

        return OrderAmendmentResource::collection(
            PurchaseOrderAmendment::query()
                ->with(['lines', 'purchaseOrder'])
                ->where('tenant_id', $this->tenantId())
                ->when($request->filled('status'), static fn ($query) => $query->where('status', (string) $request->query('status')))
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->when($request->filled('purchase_order_id'), static fn ($query) => $query->where('purchase_order_id', (string) $request->query('purchase_order_id')))
                ->orderByDesc('requested_at')
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Get(path: '/api/v1/supplier-portal/po-amendments/{id}', operationId: 'showSupplierPoAmendment', description: 'A counter-proposal with its lines.', summary: 'Show a purchase order counter-proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Counter-proposal', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): OrderAmendmentResource
    {
        $amendment = $this->find($id);
        $this->authorize('view', $amendment);

        return new OrderAmendmentResource($amendment);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/po-amendments/{id}/approve', operationId: 'approveSupplierPoAmendment', description: 'Accepts the counter-proposal: the confirmation of the supplier is recorded with the proposed quantities, prices and dates, the order becomes confirmed and the promised dates reach planning. Owners, administrators, procurement managers or supplier_portal.approve.', summary: 'Approve a counter-proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'note', type: 'string')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Approved', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function approve(PortalDecisionRequest $request, string $id): OrderAmendmentResource
    {
        $amendment = $this->find($id);
        $this->authorize('decide', $amendment);
        $decided = $this->orders->approve($amendment, (string) $this->userId(), $request->validated('note'));
        $this->activity->buyer($request, $this->tenantId(), (string) $decided->supplier_id, $this->userId(), 'purchase_order_amendment_approved', 'purchase_order_amendment', (string) $decided->id, ['status' => PurchaseOrderAmendment::Pending], ['status' => $decided->status]);

        return new OrderAmendmentResource($decided);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/po-amendments/{id}/reject', operationId: 'rejectSupplierPoAmendment', description: 'Refuses the counter-proposal with a reason; the order stays as it was and the supplier can accept it or propose again.', summary: 'Reject a counter-proposal', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [new OA\Property(property: 'note', type: 'string')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Rejected', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function reject(PortalDecisionRequest $request, string $id): OrderAmendmentResource
    {
        $amendment = $this->find($id);
        $this->authorize('decide', $amendment);
        $decided = $this->orders->reject($amendment, (string) $this->userId(), (string) $request->validated('note'));
        $this->activity->buyer($request, $this->tenantId(), (string) $decided->supplier_id, $this->userId(), 'purchase_order_amendment_rejected', 'purchase_order_amendment', (string) $decided->id, ['status' => PurchaseOrderAmendment::Pending], ['status' => $decided->status]);

        return new OrderAmendmentResource($decided);
    }

    private function find(string $id): PurchaseOrderAmendment
    {
        return PurchaseOrderAmendment::query()->with(['lines', 'purchaseOrder'])->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
