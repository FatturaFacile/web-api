<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Controllers\PublicApi;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use App\Support\Http\RequestedPerPage;
use Illuminate\Http\JsonResponse;
use Modules\Integrations\Http\Requests\PublicApi\PublicInvoiceIndexRequest;
use Modules\Integrations\Http\Requests\PublicApi\PublicInvoiceStoreRequest;
use Modules\Integrations\Http\Resources\PublicApi\PublicInvoiceDetailResource;
use Modules\Integrations\Http\Resources\PublicApi\PublicInvoiceResource;
use Modules\Integrations\Services\PublicApiQueries;
use OpenApi\Attributes as OA;

#[OA\SecurityScheme(
    securityScheme: 'apiKeyAuth',
    type: 'http',
    scheme: 'bearer',
    description: 'API key (prefix ffk_) created in the developer portal. The key fixes the tenant; its scopes (invoices:read, invoices:write, clients:read, f24:read, templates:read) decide which public endpoints it may call. Limited per key and per tenant: see Retry-After on 429.'
)]
final class PublicInvoiceController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly PublicApiQueries $queries, private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/public/invoices', operationId: 'publicListInvoices', summary: 'List sales documents', description: 'Needs the invoices:read scope. Newest first.', security: [['apiKeyAuth' => []]], tags: ['Public API'], parameters: [
        new OA\Parameter(name: 'status', in: 'query', schema: new OA\Schema(type: 'string', enum: ['draft', 'posted', 'cancelled'])),
        new OA\Parameter(name: 'invoice_type', in: 'query', schema: new OA\Schema(type: 'string', enum: ['standard', 'credit_note', 'proforma'])),
        new OA\Parameter(name: 'payment_status', in: 'query', schema: new OA\Schema(type: 'string', enum: ['unpaid', 'partial', 'paid'])),
        new OA\Parameter(name: 'client_id', in: 'query', schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'number', in: 'query', schema: new OA\Schema(type: 'string')),
        new OA\Parameter(name: 'date_from', in: 'query', schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'date_to', in: 'query', schema: new OA\Schema(type: 'string', format: 'date')),
        new OA\Parameter(name: 'per_page', in: 'query', schema: new OA\Schema(type: 'integer', maximum: 200)),
    ], responses: [
        new OA\Response(response: 200, description: 'A page of documents', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 401, description: 'Missing, revoked or expired key', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 403, description: 'The key lacks the scope', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
        new OA\Response(response: 429, description: 'Rate limit exceeded', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function index(PublicInvoiceIndexRequest $request): JsonResponse
    {
        $page = $this->queries->invoices($request->validated(), RequestedPerPage::resolve(25));

        return $this->successResponse(PublicInvoiceResource::collection($page->items()), 'Invoices retrieved', meta: [
            'current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total(),
        ]);
    }

    #[OA\Get(path: '/api/v1/public/invoices/{id}', operationId: 'publicShowInvoice', summary: 'Get one sales document', description: 'Needs the invoices:read scope. With lines, instalments and SDI status.', security: [['apiKeyAuth' => []]], tags: ['Public API'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'The document', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 404, description: 'Not found in the tenant of the key', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new PublicInvoiceDetailResource($this->queries->invoice($id)), 'Invoice retrieved');
    }

    #[OA\Post(path: '/api/v1/public/invoices', operationId: 'publicCreateInvoice', summary: 'Create a draft invoice or proforma', description: 'Needs the invoices:write scope. The document is a draft: it is not issued and never sent to SDI.', security: [['apiKeyAuth' => []]], tags: ['Public API'], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['client_id', 'lines'], properties: [
        new OA\Property(property: 'client_id', type: 'string', format: 'uuid'),
        new OA\Property(property: 'invoice_type', type: 'string', enum: ['standard', 'proforma']),
        new OA\Property(property: 'date', type: 'string', format: 'date'),
        new OA\Property(property: 'due_date', type: 'string', format: 'date'),
        new OA\Property(property: 'currency', type: 'string', example: 'EUR'),
        new OA\Property(property: 'notes', type: 'string'),
        new OA\Property(property: 'lines', type: 'array', items: new OA\Items(required: ['description', 'quantity', 'unit_price', 'tax_rate'], properties: [
            new OA\Property(property: 'description', type: 'string'),
            new OA\Property(property: 'quantity', type: 'number'),
            new OA\Property(property: 'unit_price', type: 'number'),
            new OA\Property(property: 'tax_rate', type: 'number'),
            new OA\Property(property: 'discount_percentage', type: 'number'),
        ])),
    ])), responses: [
        new OA\Response(response: 201, description: 'The draft', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiValidationErrorResponse')),
    ])]
    public function store(PublicInvoiceStoreRequest $request): JsonResponse
    {
        $invoice = $this->queries->createInvoice((string) $this->tenantContext->getTenantId(), $request->validated());

        return $this->createdResponse(new PublicInvoiceResource($invoice), 'Draft created');
    }
}
