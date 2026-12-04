<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Http\Controllers\Concerns\InteractsWithPortalSupplier;
use Modules\SupplierPortal\Http\Requests\AsnCancelRequest;
use Modules\SupplierPortal\Http\Requests\AsnRequest;
use Modules\SupplierPortal\Http\Requests\NoPayloadRequest;
use Modules\SupplierPortal\Http\Resources\AsnResource;
use Modules\SupplierPortal\Services\AsnDocumentService;
use Modules\SupplierPortal\Services\AsnService;
use Modules\SupplierPortal\Support\Sscc;
use OpenApi\Attributes as OA;

/**
 * The advance shipping notices of a supplier on its portal: prepare a draft, submit it, cancel it before receiving.
 * Only the notices of the supplier that the personal token identifies are ever reachable.
 */
final class PortalAsnController extends Controller
{
    use InteractsWithPortalSupplier;

    public function __construct(private readonly AsnService $asns, private readonly AsnDocumentService $documents) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/asns', operationId: 'supplierPortalAsns', description: 'The shipping notices of the supplier, newest first. Filters: status, purchase_order_id.', summary: 'My shipping notices', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['DRAFT', 'SUBMITTED', 'RECEIVING', 'RECEIVED', 'CANCELLED'])),
        new OA\Parameter(name: 'purchase_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalPerPage'),
    ], responses: [
        new OA\Response(response: 200, description: 'Notices', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/SpAsn'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $request->validate([
            'status' => ['nullable', Rule::in(AsnStatus::values())],
            'purchase_order_id' => ['nullable', 'uuid'],
        ]);

        return AsnResource::collection($this->asns->paginateForSupplier(
            $this->portalSupplier($request),
            ['status' => $request->query('status'), 'purchase_order_id' => $request->query('purchase_order_id')],
            $this->perPage($request),
        ));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns', operationId: 'supplierPortalCreateAsn', description: 'Creates a draft shipping notice on an open order of the supplier (status sent, confirmed or partially received): supplier delivery note, shipment data, lines against order lines with lot and dates, logistic units with SSCC. The number is assigned automatically. Error codes: ORDER_NOT_RECEIVABLE, ASN_NO_LINES, ASN_LINE_NOT_IN_ORDER, ASN_INVALID_QUANTITY, ASN_QUANTITY_EXCEEDS_OPEN, ASN_LOT_REQUIRED, ASN_EXPIRY_REQUIRED, ASN_EXPIRY_BEFORE_PRODUCTION, ASN_EXPIRY_IN_PAST, ASN_DDT_DUPLICATE, ASN_SSCC_INVALID, ASN_SSCC_DUPLICATE, ASN_UNIT_LINE_UNKNOWN, ASN_UNIT_QUANTITY_EXCEEDS_LINE.', summary: 'Create a shipping notice', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SpAsnRequest')), tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 201, description: 'Draft created', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function store(AsnRequest $request): JsonResponse
    {
        $asn = $this->asns->create($this->portalSupplier($request), $request->validated(), $this->portalUserId($request));

        return (new AsnResource($asn))->response()->setStatusCode(201);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/asns/{id}', operationId: 'supplierPortalAsn', description: 'A shipping notice of the supplier with lines and logistic units.', summary: 'My shipping notice', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Notice', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function show(Request $request, string $id): AsnResource
    {
        return new AsnResource($this->asns->ownAsn($this->portalSupplier($request), $id));
    }

    #[OA\Put(path: '/api/v1/supplier-self-service/asns/{id}', operationId: 'supplierPortalUpdateAsn', description: 'Replaces the content of a draft shipping notice (the order cannot change). Only a draft can be edited. Same checks and error codes as the creation, plus ASN_NOT_EDITABLE.', summary: 'Edit a draft shipping notice', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SpAsnRequest')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Draft updated', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function update(AsnRequest $request, string $id): AsnResource
    {
        return new AsnResource($this->asns->update($this->portalSupplier($request), $id, $request->validated()));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns/{id}/submit', operationId: 'supplierPortalSubmitAsn', description: 'Sends the draft to the buyer and the warehouse after checking it again against the order as it is now. Error codes: ASN_NOT_SUBMITTABLE, ASN_NO_LINES and the quantity, lot and expiry codes of the creation.', summary: 'Submit a shipping notice', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Submitted', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function submit(NoPayloadRequest $request, string $id): AsnResource
    {
        return new AsnResource($this->asns->submit($this->portalSupplier($request), $id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/asns/{id}/cancel', operationId: 'supplierPortalCancelAsn', description: 'Cancels a draft or submitted notice (not once the warehouse started receiving). The SSCC codes of its logistic units become reusable. Error code: ASN_NOT_CANCELLABLE.', summary: 'Cancel a shipping notice', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'reason', type: 'string', nullable: true)])), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Cancelled', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', ref: '#/components/schemas/SpAsn')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function cancel(AsnCancelRequest $request, string $id): AsnResource
    {
        return new AsnResource($this->asns->cancel($this->portalSupplier($request), $id, $request->validated('reason')));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/asns/{id}/packing-list', operationId: 'supplierPortalAsnPackingList', description: 'The packing list of a shipping notice as a PDF: header, lines and, for every logistic unit, its SSCC with the packed lines. Drafts can be printed too.', summary: 'Download the packing list', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'PDF document', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function packingList(Request $request, string $id): Response
    {
        $asn = $this->asns->ownAsn($this->portalSupplier($request), $id);

        return $this->pdf($this->documents->packingList($asn), $this->documents->packingListFileName($asn));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/asns/{id}/sscc-labels', operationId: 'supplierPortalAsnSsccLabels', description: 'The sheet of GS1-128 SSCC labels (one per logistic unit, AI 00) of a shipping notice as a PDF. The optional sscc query parameter prints the label of one unit only.', summary: 'Print the SSCC labels', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'sscc', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'PDF document', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function ssccLabels(Request $request, string $id): Response
    {
        $asn = $this->asns->ownAsn($this->portalSupplier($request), $id);
        $only = $request->query('sscc') !== null ? [Sscc::normalize((string) $request->query('sscc'))] : null;

        return $this->pdf($this->documents->ssccLabels($asn, $only), $this->documents->labelsFileName($asn));
    }

    private function pdf(string $content, string $fileName): Response
    {
        return response($content, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$fileName.'"', 'X-Content-Type-Options' => 'nosniff']);
    }
}
