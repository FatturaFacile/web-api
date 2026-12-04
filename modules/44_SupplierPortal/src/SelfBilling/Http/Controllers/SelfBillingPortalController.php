<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PortalAccessToken;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Enums\RunStatus;
use Modules\SupplierPortal\SelfBilling\Http\Controllers\Concerns\RespondsWithArtifacts;
use Modules\SupplierPortal\SelfBilling\Http\Requests\PortalAcceptRequest;
use Modules\SupplierPortal\SelfBilling\Http\Resources\PortalAgreementResource;
use Modules\SupplierPortal\SelfBilling\Http\Resources\PortalRunResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingAgreementService;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingArtifactStore;
use OpenApi\Attributes as OA;

/**
 * What a supplier sees of the self-billing on its portal, always limited to its own records: its agreements (read-only,
 * with the electronic acceptance) and the documents issued on its behalf, with their XML and PDF. The tenant and the
 * supplier come from the personal token, never from the request; a record of another supplier is a 404.
 */
final class SelfBillingPortalController extends Controller
{
    use RespondsWithArtifacts;

    public function __construct(private readonly SelfBillingAgreementService $agreements, private readonly SelfBillingArtifactStore $store) {}

    #[OA\Get(path: '/api/v1/supplier-self-service/self-billing/agreements', operationId: 'supplierPortalSelfBillingAgreements', description: 'The self-billing agreements of the supplier, read-only. Drafts are never shown.', summary: 'My self-billing agreements', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Agreements', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function agreements(Request $request): AnonymousResourceCollection
    {
        $supplier = $this->supplier($request);

        return PortalAgreementResource::collection(
            SelfBillingAgreement::query()
                ->where('tenant_id', $supplier->tenant_id)
                ->where('supplier_id', $supplier->id)
                ->whereIn('status', AgreementStatus::visibleToSupplier())
                ->orderByDesc('effective_from')
                ->get()
        );
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/self-billing/agreements/{id}', operationId: 'supplierPortalSelfBillingAgreement', description: 'One self-billing agreement of the supplier.', summary: 'My self-billing agreement', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function agreement(Request $request, string $id): PortalAgreementResource
    {
        return new PortalAgreementResource($this->ownAgreement($request, $id));
    }

    #[OA\Post(path: '/api/v1/supplier-self-service/self-billing/agreements/{id}/accept', operationId: 'supplierPortalSelfBillingAccept', description: 'The supplier accepts the self-billing procedure electronically. The moment, the IP address and the portal access are kept as evidence. An agreement is accepted once.', summary: 'Accept a self-billing agreement', security: [['supplierToken' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/SbPortalAcceptRequest')), tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Agreement', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnprocessable', response: 422),
    ])]
    public function accept(PortalAcceptRequest $request, string $id): PortalAgreementResource
    {
        $agreement = $this->ownAgreement($request, $id);
        $supplier = $this->supplier($request);
        $user = $request->attributes->get('portalUser');

        if ($user instanceof SupplierPortalUser) {
            // A passwordless portal session: the person who accepted is a named user of the supplier.
            $accessId = (string) $user->id;
            $label = $user->name.' <'.$user->email.'>';
        } else {
            $access = PortalAccessToken::query()
                ->where('token_type', 'supplier_portal')
                ->where('scope_id', $supplier->id)
                ->whereNull('revoked_at')
                ->latest('created_at')
                ->first();
            $accessId = $access !== null ? (string) $access->id : null;
            $label = data_get($access, 'contact.email') ?? (string) $supplier->company_name;
        }

        $accepted = $this->agreements->acceptElectronically($agreement, $request->ip(), $request->userAgent(), $accessId, $label);

        return new PortalAgreementResource($accepted);
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/self-billing/documents', operationId: 'supplierPortalSelfBillingDocuments', description: 'The documents issued on behalf of the supplier (Italian invoices and Swiss credit notes), newest first. Only issued documents are shown.', summary: 'My self-billed documents', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], responses: [
        new OA\Response(response: 200, description: 'Documents', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
    ])]
    public function documents(Request $request): AnonymousResourceCollection
    {
        $supplier = $this->supplier($request);

        return PortalRunResource::collection(
            SelfBillingRun::query()
                ->with('agreement')
                ->where('tenant_id', $supplier->tenant_id)
                ->where('supplier_id', $supplier->id)
                ->where('status', RunStatus::Issued->value)
                ->orderByDesc('issued_at')
                ->limit(200)
                ->get()
        );
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/self-billing/documents/{id}', operationId: 'supplierPortalSelfBillingDocument', description: 'One issued document of the supplier with its lines and totals by VAT rate.', summary: 'My self-billed document', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [new OA\Parameter(ref: '#/components/parameters/SupplierPortalId')], responses: [
        new OA\Response(response: 200, description: 'Document', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'object')])),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function document(Request $request, string $id): PortalRunResource
    {
        return new PortalRunResource($this->ownRun($request, $id));
    }

    #[OA\Get(path: '/api/v1/supplier-self-service/self-billing/documents/{id}/download/{format}', operationId: 'supplierPortalSelfBillingDownload', description: 'Downloads the XML (FatturaPA for Italy, structured XML for Switzerland) or the PDF of an issued document of the supplier.', summary: 'Download my self-billed document', security: [['supplierToken' => []]], tags: ['Supplier Portal Area'], parameters: [
        new OA\Parameter(ref: '#/components/parameters/SupplierPortalId'),
        new OA\Parameter(name: 'format', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['xml', 'pdf'])),
    ], responses: [
        new OA\Response(response: 200, description: 'File'),
        new OA\Response(ref: '#/components/responses/SupplierPortalUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/SupplierPortalNotFound', response: 404),
    ])]
    public function download(Request $request, string $id, string $format): Response
    {
        return $this->artifactResponse($this->store, $this->ownRun($request, $id), $format);
    }

    private function supplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }

    private function ownAgreement(Request $request, string $id): SelfBillingAgreement
    {
        $supplier = $this->supplier($request);

        return SelfBillingAgreement::query()
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->whereIn('status', AgreementStatus::visibleToSupplier())
            ->findOrFail($id);
    }

    private function ownRun(Request $request, string $id): SelfBillingRun
    {
        $supplier = $this->supplier($request);

        return SelfBillingRun::query()
            ->with(['agreement', 'lines'])
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->where('status', RunStatus::Issued->value)
            ->findOrFail($id);
    }
}
