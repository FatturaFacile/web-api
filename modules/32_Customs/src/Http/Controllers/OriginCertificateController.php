<?php

declare(strict_types=1);

namespace Modules\Customs\Http\Controllers;

use App\Models\Invoice;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\Customs\Enums\OriginCertificateStatus;
use Modules\Customs\Enums\OriginCertificateType;
use Modules\Customs\Http\Requests\CancelOriginCertificateRequest;
use Modules\Customs\Http\Requests\CustomsDocumentRequest;
use Modules\Customs\Http\Requests\EvaluateOriginCertificateRequest;
use Modules\Customs\Http\Requests\IssueOriginCertificateRequest;
use Modules\Customs\Http\Requests\ReplaceOriginCertificateRequest;
use Modules\Customs\Http\Resources\OriginCertificateResource;
use Modules\Customs\Models\CustomsOriginCertificate;
use Modules\Customs\Services\Documents\OriginCertificateDocumentService;
use Modules\Customs\Services\OriginCertificateService;
use OpenApi\Attributes as OA;

/**
 * Preferential origin certificates (EUR.1, EUR-MED, A.TR) generated from invoices.
 */
final class OriginCertificateController extends CustomsController
{
    public function __construct(
        TenantContext $tenantContext,
        private readonly OriginCertificateService $certificates,
        private readonly OriginCertificateDocumentService $documents,
    ) {
        parent::__construct($tenantContext);
    }

    #[OA\Get(path: '/api/v1/customs/origin-certificates', operationId: 'listCustomsOriginCertificates', description: 'Origin certificates, newest first. Filters: status, certificate_type, invoice_id, search (number, consignee).', summary: 'List origin certificates', security: [['bearerAuth' => []]], tags: ['Customs'], parameters: [new OA\Parameter(name: 'status', in: 'query', schema: new OA\Schema(type: 'string', enum: ['issued', 'cancelled', 'replaced'])), new OA\Parameter(name: 'certificate_type', in: 'query', schema: new OA\Schema(type: 'string', enum: ['eur1', 'eur_med', 'atr'])), new OA\Parameter(name: 'invoice_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'search', in: 'query', schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Certificates', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsUnprocessable', response: 422),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', CustomsOriginCertificate::class);
        $filters = $request->validate([
            'status' => ['nullable', Rule::in(OriginCertificateStatus::values())],
            'certificate_type' => ['nullable', Rule::in(OriginCertificateType::values())],
            'invoice_id' => ['nullable', 'uuid'],
            'search' => ['nullable', 'string', 'max:100'],
        ]);

        return OriginCertificateResource::collection(
            CustomsOriginCertificate::query()
                ->withCount('lines')
                ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
                ->when(isset($filters['certificate_type']), static fn ($query) => $query->where('certificate_type', $filters['certificate_type']))
                ->when(isset($filters['invoice_id']), static fn ($query) => $query->where('invoice_id', $filters['invoice_id']))
                ->when(isset($filters['search']), static function ($query) use ($filters): void {
                    $term = '%'.mb_strtolower(str_replace(['!', '%', '_'], ['!!', '!%', '!_'], (string) $filters['search'])).'%';
                    $query->where(static fn ($inner) => $inner
                        ->whereRaw("LOWER(certificate_number) LIKE ? ESCAPE '!'", [$term])
                        ->orWhereRaw("LOWER(consignee_name) LIKE ? ESCAPE '!'", [$term]));
                })
                ->orderByDesc('issued_on')
                ->orderByDesc('certificate_number')
                ->paginate($this->perPage($request)),
        );
    }

    #[OA\Get(path: '/api/v1/customs/origin-certificates/eligibility', operationId: 'evaluateCustomsOriginCertificate', description: 'What can be issued for an invoice: the origin evaluation, the certificate types the free trade agreement allows and the goods lines proposed, with the number of lines that still lack a tariff code.', summary: 'Evaluate the origin certificate eligibility of an invoice', security: [['bearerAuth' => []]], tags: ['Customs'], parameters: [new OA\Parameter(name: 'invoice_id', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Eligibility', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsUnprocessable', response: 422),
    ])]
    public function eligibility(EvaluateOriginCertificateRequest $request): JsonResponse
    {
        $this->authorize('viewAny', CustomsOriginCertificate::class);
        $invoice = Invoice::query()->with('items')->findOrFail((string) $request->validated('invoice_id'));

        return response()->json(['data' => $this->certificates->eligibility($invoice)]);
    }

    #[OA\Post(path: '/api/v1/customs/origin-certificates', operationId: 'createCustomsOriginCertificate', description: 'Issue an EUR.1, EUR-MED or A.TR certificate from an invoice. The agreement that covers the exporter and the importer country must provide the type; the lines marked as preferential origin become the goods lines (each needs a tariff code, from the invoice line, the product or the payload).', summary: 'Issue an origin certificate', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Customs'], responses: [
        new OA\Response(response: 201, description: 'Certificate', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsUnprocessable', response: 422),
    ])]
    public function store(IssueOriginCertificateRequest $request): JsonResponse
    {
        $this->authorize('create', CustomsOriginCertificate::class);

        return (new OriginCertificateResource($this->certificates->issue($request->validated(), $this->actorId($request))))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/customs/origin-certificates/{id}', operationId: 'showCustomsOriginCertificate', description: 'One origin certificate with its goods lines.', summary: 'Show an origin certificate', security: [['bearerAuth' => []]], tags: ['Customs'], parameters: [new OA\Parameter(ref: '#/components/parameters/CustomsRecordId')], responses: [
        new OA\Response(response: 200, description: 'Certificate', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsNotFound', response: 404),
    ])]
    public function show(string $id): OriginCertificateResource
    {
        $certificate = CustomsOriginCertificate::query()->with('lines')->findOrFail($id);
        $this->authorize('view', $certificate);

        return new OriginCertificateResource($certificate);
    }

    #[OA\Post(path: '/api/v1/customs/origin-certificates/{id}/cancel', operationId: 'cancelCustomsOriginCertificate', description: 'Withdraw a valid certificate with a reason. A cancelled or replaced certificate cannot be changed again.', summary: 'Cancel an origin certificate', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Customs'], parameters: [new OA\Parameter(ref: '#/components/parameters/CustomsRecordId')], responses: [
        new OA\Response(response: 200, description: 'Certificate', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/CustomsUnprocessable', response: 422),
    ])]
    public function cancel(CancelOriginCertificateRequest $request, string $id): OriginCertificateResource
    {
        $certificate = CustomsOriginCertificate::query()->findOrFail($id);
        $this->authorize('update', $certificate);

        return new OriginCertificateResource($this->certificates->cancel($certificate, (string) $request->validated('reason')));
    }

    #[OA\Post(path: '/api/v1/customs/origin-certificates/{id}/replace', operationId: 'replaceCustomsOriginCertificate', description: 'Issue a new certificate that copies the goods of a valid one (a duplicate or a correction of the details). The old certificate becomes replaced and points to the new one.', summary: 'Replace an origin certificate', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Customs'], parameters: [new OA\Parameter(ref: '#/components/parameters/CustomsRecordId')], responses: [
        new OA\Response(response: 201, description: 'The new certificate', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/CustomsUnprocessable', response: 422),
    ])]
    public function replace(ReplaceOriginCertificateRequest $request, string $id): JsonResponse
    {
        $certificate = CustomsOriginCertificate::query()->findOrFail($id);
        $this->authorize('update', $certificate);

        return (new OriginCertificateResource($this->certificates->replace($certificate, $request->validated(), $this->actorId($request))))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/customs/origin-certificates/{id}/pdf', operationId: 'pdfCustomsOriginCertificate', description: 'The certificate as a bilingual PDF laid out in the numbered boxes of the movement certificate. Query language: it_en (default), it_de or it_fr.', summary: 'Print an origin certificate', security: [['bearerAuth' => []]], tags: ['Customs'], parameters: [new OA\Parameter(ref: '#/components/parameters/CustomsRecordId'), new OA\Parameter(name: 'language', in: 'query', schema: new OA\Schema(type: 'string', enum: ['it_en', 'it_de', 'it_fr']))], responses: [
        new OA\Response(response: 200, description: 'PDF', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary'))),
        new OA\Response(ref: '#/components/responses/CustomsUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/CustomsForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/CustomsNotFound', response: 404),
    ])]
    public function pdf(CustomsDocumentRequest $request, string $id): Response
    {
        $certificate = CustomsOriginCertificate::query()->findOrFail($id);
        $this->authorize('view', $certificate);
        $pair = (string) $request->validated('language', 'it_en');

        return $this->fileResponse($this->documents->render($certificate, $this->tenant(), $pair), $certificate->certificate_number.'.pdf', 'application/pdf');
    }
}
