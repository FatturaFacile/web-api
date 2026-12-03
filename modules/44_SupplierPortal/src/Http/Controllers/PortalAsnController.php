<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Http\Requests\AsnRequest;
use Modules\SupplierPortal\Http\Resources\AsnResource;
use Modules\SupplierPortal\Models\SupplierAsn;
use Modules\SupplierPortal\Services\PortalAsnService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;

/**
 * Advance shipping notices of a supplier: create (draft or submitted at once), follow, submit and cancel.
 */
final class PortalAsnController extends Controller
{
    public function __construct(private readonly PortalAsnService $asns, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/asns', operationId: 'supplierPortalAsns', description: 'The advance shipping notices of the supplier, newest first.', summary: 'My shipping notices', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Notices', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        return AsnResource::collection(SupplierAsn::query()->with('orders')->where('supplier_id', $this->supplier($request)->id)->orderByDesc('created_at')->limit(200)->get());
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/asns/{id}', operationId: 'supplierPortalAsn', description: 'A shipping notice with its orders and lines (quantity, batch and expiry).', summary: 'My shipping notice', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Notice', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(Request $request, string $id): AsnResource
    {
        return new AsnResource(SupplierAsn::query()->with(['orders', 'lines'])->where('supplier_id', $this->supplier($request)->id)->findOrFail($id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns', operationId: 'supplierPortalCreateAsn', description: 'Announces a shipment against one or more confirmed purchase orders: carrier, waybill, tracking, arrival date, packages, weights and dimensions and, per line, the shipped quantity with batch and expiry. With submit=true it is registered at once as expected inbound goods for the warehouse. The shipped quantity cannot exceed what is still open on the order. Multipart when a delivery note is attached.', summary: 'Create a shipping notice', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 201, description: 'Notice created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(AsnRequest $request): JsonResponse
    {
        $submit = (bool) $request->validated('submit');
        $asn = $this->asns->create($this->supplier($request), $request->validated(), $submit, $request->file('delivery_note'));
        $this->activity->supplier($request, $submit ? 'asn_submitted' : 'asn_drafted', 'asn', (string) $asn->id, [], ['asn_number' => $asn->asn_number, 'status' => $asn->status, 'orders' => $asn->orders->count(), 'lines' => $asn->lines->count()]);

        return (new AsnResource($asn))->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns/{id}/submit', operationId: 'supplierPortalSubmitAsn', description: 'Submits a draft: it becomes expected inbound goods the warehouse can receive against.', summary: 'Submit a shipping notice', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Submitted', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function submit(Request $request, string $id): AsnResource
    {
        $asn = $this->asns->submit($this->supplier($request), $id);
        $this->activity->supplier($request, 'asn_submitted', 'asn', (string) $asn->id, ['status' => SupplierAsn::Draft], ['status' => $asn->status]);

        return new AsnResource($asn);
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns/{id}/cancel', operationId: 'supplierPortalCancelAsn', description: 'Withdraws a notice before the goods are received.', summary: 'Cancel a shipping notice', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Cancelled', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function cancel(Request $request, string $id): AsnResource
    {
        $asn = $this->asns->cancel($this->supplier($request), $id);
        $this->activity->supplier($request, 'asn_cancelled', 'asn', (string) $asn->id, [], ['status' => $asn->status]);

        return new AsnResource($asn);
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }
}
