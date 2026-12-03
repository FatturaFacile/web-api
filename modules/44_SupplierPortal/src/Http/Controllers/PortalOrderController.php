<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Requests\AcceptOrderRequest;
use Modules\SupplierPortal\Http\Requests\OrderAmendmentRequest;
use Modules\SupplierPortal\Http\Resources\OrderAmendmentResource;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;
use Modules\SupplierPortal\Services\PortalOrderService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use Modules\SupplierPortal\Services\SupplierSelfService;
use OpenApi\Attributes as OA;

/**
 * Purchase order confirmation from the portal: one-click acceptance and counter-proposals that go back to the buyer.
 */
final class PortalOrderController extends Controller
{
    public function __construct(
        private readonly PortalOrderService $orders,
        private readonly SupplierSelfService $self,
        private readonly SupplierActivityLogger $activity,
    ) {}

    #[OA\Post(path: '/api/v1/supplier-self-service/purchase-orders/{id}/accept', operationId: 'supplierPortalAcceptOrder', description: 'Accepts the purchase order in full with one click, with the order confirmation number of the supplier if it has one. The order becomes confirmed and the promised dates reach planning.', summary: 'Accept a purchase order', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'confirmation_number', type: 'string')])), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Order confirmed', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function accept(AcceptOrderRequest $request, string $id): JsonResponse
    {
        $supplier = $this->supplier($request);
        $before = $this->self->purchaseOrder($supplier, $id)->status;
        $order = $this->orders->accept($supplier, $id, $request->validated('confirmation_number'));
        $this->activity->supplier($request, 'purchase_order_accepted', 'purchase_order', (string) $order->id, ['status' => $before], ['status' => (string) $order->status, 'confirmation_number' => $order->supplier_confirmation_number]);

        return response()->json(['data' => ['id' => (string) $order->id, 'status' => (string) $order->status, 'confirmation_state' => $this->orders->confirmationState($order), 'supplier_confirmation_number' => $order->supplier_confirmation_number]]);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/purchase-orders/{id}/amendments', operationId: 'supplierPortalOrderAmendments', description: 'The counter-proposals of the supplier on an order, newest first, with the decision of the buyer.', summary: 'Counter-proposals on an order', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Counter-proposals', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function amendments(Request $request, string $id): AnonymousResourceCollection
    {
        $order = $this->self->purchaseOrder($this->supplier($request), $id);

        return OrderAmendmentResource::collection(PurchaseOrderAmendment::query()->with('lines')->where('purchase_order_id', $order->id)->orderByDesc('requested_at')->get());
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/purchase-orders/{id}/amendments', operationId: 'supplierPortalRequestAmendment', description: 'Proposes another delivery date, quantity or price for the whole order or per line, with a reason. The order stays as it is until the buyer decides; one proposal is open per order.', summary: 'Counter-propose on a purchase order', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 201, description: 'Proposal received', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function requestAmendment(OrderAmendmentRequest $request, string $id): JsonResponse
    {
        $amendment = $this->orders->requestAmendment($this->supplier($request), $id, $request->validated());
        $this->activity->supplier($request, 'purchase_order_amendment_requested', 'purchase_order_amendment', (string) $amendment->id, [], ['purchase_order_id' => $id, 'reason' => $amendment->reason, 'proposed_delivery_date' => $amendment->proposed_delivery_date?->toDateString(), 'lines' => $amendment->lines->count()]);

        return (new OrderAmendmentResource($amendment))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/amendments/{id}/withdraw', operationId: 'supplierPortalWithdrawAmendment', description: 'Takes back a counter-proposal that the buyer has not decided yet.', summary: 'Withdraw a counter-proposal', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Withdrawn', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function withdraw(Request $request, string $id): OrderAmendmentResource
    {
        $amendment = $this->orders->withdraw($this->supplier($request), $id);
        $this->activity->supplier($request, 'purchase_order_amendment_withdrawn', 'purchase_order_amendment', (string) $amendment->id, ['status' => PurchaseOrderAmendment::Pending], ['status' => PurchaseOrderAmendment::Withdrawn]);

        return new OrderAmendmentResource($amendment);
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }
}
