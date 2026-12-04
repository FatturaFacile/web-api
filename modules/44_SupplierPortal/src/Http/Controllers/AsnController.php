<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithSupplierPortal;
use Modules\SupplierPortal\Http\Requests\AsnReceiptRequest;
use Modules\SupplierPortal\Http\Requests\NoPayloadRequest;
use Modules\SupplierPortal\Http\Resources\AsnReceivingPrefillResource;
use Modules\SupplierPortal\Http\Resources\AsnResource;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Services\AsnDocumentService;
use Modules\SupplierPortal\Services\AsnReceivingBridge;
use Modules\SupplierPortal\Services\AsnService;
use Modules\SupplierPortal\Support\Sscc;
use OpenApi\Attributes as OA;

/**
 * The incoming shipping notices for the buyers and the warehouse: list, inspect, look up by SSCC or delivery note to
 * pre-fill the goods receipt, and follow the receiving.
 */
final class AsnController extends Controller
{
    use InteractsWithSupplierPortal;

    public function __construct(
        private readonly AsnService $asns,
        private readonly AsnReceivingBridge $bridge,
        private readonly AsnDocumentService $documents,
    ) {}

    #[OA\Get(path: '/api/v1/supplier-portal/asns', operationId: 'listSupplierAsns', description: 'Paginated incoming shipping notices (drafts of the suppliers are never listed), newest first. Filters: status, supplier_id, purchase_order_id, ddt (part of the supplier delivery note number), sscc.', summary: 'List incoming shipping notices', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['SUBMITTED', 'RECEIVING', 'RECEIVED', 'CANCELLED'])),
        new OA\Parameter(name: 'supplier_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'purchase_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'ddt', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'sscc', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Notices', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpAsn'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', Asn::class);
        $request->validate([
            'status' => ['nullable', Rule::in(array_values(array_diff(AsnStatus::values(), [AsnStatus::Draft->value])))],
            'supplier_id' => ['nullable', 'uuid'],
            'purchase_order_id' => ['nullable', 'uuid'],
            'ddt' => ['nullable', 'string', 'max:60'],
            'sscc' => ['nullable', 'string', 'max:30'],
        ]);

        return AsnResource::collection($this->asns->paginateForTenant(
            $this->tenantId(),
            ['status' => $request->query('status'), 'supplier_id' => $request->query('supplier_id'), 'purchase_order_id' => $request->query('purchase_order_id'), 'ddt' => $request->query('ddt'), 'sscc' => $request->query('sscc')],
            $this->perPage(),
        ));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/lookup', operationId: 'lookupSupplierAsn', description: 'Looks a shipping notice up by the code the warehouse has in hand: an SSCC (also as scanned from a GS1-128 label with its 00 identifier), the notice number or the supplier delivery note number. Returns the lines, lots and expiry dates ready to receive and the payload of a goods receipt on the order. With `sscc` given (or when the code is an SSCC) only the content of that pallet or box is returned. Error codes (404): ASN_NOT_FOUND when nothing matches the code.', summary: 'Look up a shipping notice for receiving', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(name: 'code', in: 'query', required: true, schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'Notice ready to receive', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsnReceivingPrefill')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function lookup(Request $request): AsnReceivingPrefillResource
    {
        $this->authorize('viewAny', Asn::class);
        $data = $request->validate(['code' => ['required', 'string', 'max:60']]);
        $asn = $this->bridge->lookup($this->tenantId(), (string) $data['code']) ?? throw OrderCollaborationException::because('asn_not_found', [], 404);
        $sscc = Sscc::normalize((string) $data['code']);

        return new AsnReceivingPrefillResource($this->bridge->prefill($asn, Sscc::isValid($sscc) ? $sscc : null));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/{id}', operationId: 'showSupplierAsn', description: 'A shipping notice with its lines (lot, dates, received quantity) and logistic units (SSCC with packed lines).', summary: 'Show a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Notice', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(string $id): AsnResource
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);

        return new AsnResource($asn);
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/{id}/receiving', operationId: 'showSupplierAsnReceiving', description: 'The receiving data of a notice (lines, lots, expiry dates, expected quantities and the goods receipt payload); `sscc` limits it to one pallet or box.', summary: 'Receiving data of a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'sscc', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'Receiving data', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsnReceivingPrefill')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function receiving(Request $request, string $id): AsnReceivingPrefillResource
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);
        $request->validate(['sscc' => ['nullable', 'string', 'max:30']]);

        return new AsnReceivingPrefillResource($this->bridge->prefill($asn, $request->query('sscc') !== null ? (string) $request->query('sscc') : null));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/asns/{id}/start-receiving', operationId: 'startSupplierAsnReceiving', description: 'The warehouse starts receiving the notice (SUBMITTED to RECEIVING). Idempotent while receiving. The notice also moves by itself when a goods receipt quotes its delivery note number. Error code: ASN_NOT_RECEIVABLE.', summary: 'Start receiving a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Receiving', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function startReceiving(NoPayloadRequest $request, string $id): AsnResource
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);
        $this->bridge->startReceiving($asn);

        return new AsnResource($this->asns->forTenant($this->tenantId(), $id));
    }

    #[OA\Post(path: '/api/v1/supplier-portal/asns/{id}/receipts', operationId: 'linkSupplierAsnReceipt', description: 'Books the quantities of a posted goods receipt (same purchase order) on the notice: RECEIVING while quantities are missing, RECEIVED when everything announced arrived. The explicit alternative to the automatic follow-up. Error codes: ASN_NOT_RECEIVABLE, ASN_RECEIPT_NOT_MATCHING.', summary: 'Link a goods receipt to a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['purchase_receipt_id'], properties: [new OA\Property(property: 'purchase_receipt_id', type: 'string', format: 'uuid')])), tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Notice updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function receipt(AsnReceiptRequest $request, string $id): AsnResource
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);
        $this->bridge->applyPostedReceipt($asn, (string) $request->validated('purchase_receipt_id'));

        return new AsnResource($this->asns->forTenant($this->tenantId(), $id));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/{id}/packing-list', operationId: 'downloadSupplierAsnPackingList', description: 'The packing list of a received shipping notice as a PDF: header, lines and the packed content of every logistic unit.', summary: 'Download the packing list of a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'PDF document', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function packingList(string $id): Response
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);

        return $this->pdf($this->documents->packingList($asn), $this->documents->packingListFileName($asn));
    }

    #[OA\Get(path: '/api/v1/supplier-portal/asns/{id}/sscc-labels', operationId: 'downloadSupplierAsnSsccLabels', description: 'The GS1-128 SSCC label sheet of a shipping notice as a PDF (for a pallet that arrives without readable labels). The optional sscc query parameter prints one unit only.', summary: 'Download the SSCC labels of a shipping notice', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Supplier Portal'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'sscc', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'PDF document', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function ssccLabels(Request $request, string $id): Response
    {
        $asn = $this->asns->forTenant($this->tenantId(), $id);
        $this->authorize('view', $asn);
        $only = $request->query('sscc') !== null ? [Sscc::normalize((string) $request->query('sscc'))] : null;

        return $this->pdf($this->documents->ssccLabels($asn, $only), $this->documents->labelsFileName($asn));
    }

    private function pdf(string $content, string $fileName): Response
    {
        return response($content, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$fileName.'"', 'X-Content-Type-Options' => 'nosniff']);
    }
}
