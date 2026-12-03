<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\AsnReceiveRequest;
use Modules\SupplierPortal\Http\Resources\AsnResource;
use Modules\SupplierPortal\Models\SupplierAsn;
use Modules\SupplierPortal\Services\PortalAsnService;
use Modules\SupplierPortal\Services\SupplierActivityLogger;
use OpenApi\Attributes as OA;

/**
 * Warehouse side: the advance shipping notices of the suppliers as expected inbound goods, and their receipt.
 */
final class AsnInboundController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(private readonly PortalAsnService $asns, private readonly SupplierActivityLogger $activity) {}

    #[OA\Get(path: '/api/v1/supplier-portal/asns', operationId: 'listSupplierAsns', description: 'Advance shipping notices of the suppliers, newest first. Filters: status (submitted notices are the expected inbound goods), supplier_id.', summary: 'List shipping notices', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['draft', 'submitted', 'received', 'cancelled'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'Notices', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', SupplierAsn::class);
        $request->validate(['status' => ['nullable', Rule::in(SupplierAsn::Statuses)]]);

        return AsnResource::collection(
            SupplierAsn::query()
                ->with('orders')
                ->where('tenant_id', $this->tenantId())
                ->where('status', '!=', SupplierAsn::Draft)
                ->when($request->filled('status'), static fn ($query) => $query->where('status', (string) $request->query('status')))
                ->when($request->filled('supplier_id'), static fn ($query) => $query->where('supplier_id', (string) $request->query('supplier_id')))
                ->orderByDesc('submitted_at')
                ->gridPaginate($this->perPage())
        );
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/{id}', operationId: 'showSupplierAsn', description: 'A shipping notice with its orders and lines (quantity, batch and expiry).', summary: 'Show a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Notice', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): AsnResource
    {
        $asn = $this->find($id);
        $this->authorize('view', $asn);

        return new AsnResource($asn);
    }

    #[OA\Post(path: '/api/v1/supplier-portal/asns/{id}/receive', operationId: 'receiveSupplierAsn', description: 'Receives a submitted notice in the warehouse: one goods receipt per order with the shipped quantities and batch numbers (optionally into quarantine until inspected); the notice is closed and linked to its receipts.', summary: 'Receive goods against a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Received', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function receive(AsnReceiveRequest $request, string $id): JsonResponse
    {
        $asn = $this->find($id);
        $this->authorize('receive', $asn);
        $receipts = $this->asns->receive($id, (string) $this->userId(), $request->validated('received_date'), $request->validated('warehouse_id'), (bool) $request->validated('inspection_required'));
        $this->activity->buyer($request, $this->tenantId(), (string) $asn->supplier_id, $this->userId(), 'asn_received', 'asn', $id, ['status' => SupplierAsn::Submitted], ['status' => SupplierAsn::Received, 'receipts' => $receipts]);

        return response()->json(['data' => [...(new AsnResource($this->find($id)))->resolve(), 'purchase_receipt_ids' => $receipts]]);
    }

    private function find(string $id): SupplierAsn
    {
        return SupplierAsn::query()->with(['orders', 'lines'])->where('tenant_id', $this->tenantId())->findOrFail($id);
    }
}
