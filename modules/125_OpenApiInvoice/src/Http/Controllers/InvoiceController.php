<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\AttachmentService;
use Modules\OpenApiInvoice\Application\Services\InvoiceService;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\ImportInvoiceRequest;
use Modules\OpenApiInvoice\Http\Requests\InvoiceXmlRequest;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\RespondInvoiceRequest;
use Modules\OpenApiInvoice\Http\Requests\SendForeignInvoiceRequest;
use Modules\OpenApiInvoice\Http\Requests\SimulateSupplierInvoiceRequest;
use Modules\OpenApiInvoice\Http\Requests\SyncRequest;
use Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource;
use Modules\OpenApiInvoice\Http\Resources\InvoiceResource;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use OpenApi\Attributes as OA;

/**
 * Electronic invoices through OpenAPI.com: Italian SDI (validation, transmission, import, supplier simulation), EU / worldwide
 * transmission, the French buyer response, the status timeline and the XML / PDF / attachment downloads.
 */
final class InvoiceController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/invoices', operationId: 'openapiInvoiceListInvoices', summary: 'List the invoices (local mirror) with filters', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Invoices')])]
    public function index(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiInvoice::class);

        return $this->paged($queries->invoices($this->filters(), $this->perPage()), InvoiceResource::class);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/invoices/{id}', operationId: 'openapiInvoiceShowInvoice', summary: 'Show an invoice with its status timeline', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Invoice')])]
    public function show(string $id, InvoiceService $service): JsonResponse
    {
        $invoice = $service->find($id);
        Gate::authorize('view', $invoice);

        return $this->successResponse(new InvoiceResource($invoice->load('events')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/invoices/{id}/timeline', operationId: 'openapiInvoiceInvoiceTimeline', summary: 'Status timeline of an invoice (SDI / platform notifications)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Timeline')])]
    public function timeline(string $id, InvoiceService $service): JsonResponse
    {
        $invoice = $service->find($id);
        Gate::authorize('view', $invoice);

        return $this->successResponse(InvoiceEventResource::collection($invoice->events()->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/validate', operationId: 'openapiInvoiceValidateXml', summary: 'Validate a FatturaPA XML before sending it (POST /IT-invoices_validate)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Validation result')])]
    public function validateXml(InvoiceXmlRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        $result = $service->validateXml((string) $request->validated('xml'));

        return $this->successResponse($result, $this->message($result['valid'] ? 'xml_valid' : 'xml_invalid'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/italian', operationId: 'openapiInvoiceSendItalianInvoice', summary: 'Transmit a FatturaPA XML to the SDI (POST /IT-invoices): queued, or immediate with send_now', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 202, description: 'Queued invoice'), new OA\Response(response: 201, description: 'Transmitted invoice')])]
    public function sendItalian(InvoiceXmlRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        $data = $request->validated();

        if ($request->boolean('send_now') || ! empty($data['signature_user'])) {
            $invoice = $service->sendItalianNow((string) $data['xml'], $data['local_invoice_id'] ?? null, $data['signature_user'] ?? null, $data['signature_password'] ?? null);

            return $this->successResponse(new InvoiceResource($invoice), $this->message('invoice_sent'), 201);
        }

        return $this->successResponse(new InvoiceResource($service->queueItalian((string) $data['xml'], $data['local_invoice_id'] ?? null)), $this->message('invoice_queued'), 202);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/{country}/send', operationId: 'openapiInvoiceSendForeignInvoice', summary: 'Transmit an invoice through the FR / DE / BE / WW endpoints (POST /{CC}-invoices)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'country', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['FR', 'DE', 'BE', 'WW']))], responses: [new OA\Response(response: 202, description: 'Queued invoice')])]
    public function sendForeign(string $country, SendForeignInvoiceRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        $invoice = $service->queueForeign(OpenApiCountry::from($country), $request->invoice(), $request->validated('local_invoice_id'));

        return $this->successResponse(new InvoiceResource($invoice), $this->message('invoice_queued'), 202);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/import', operationId: 'openapiInvoiceImportInvoice', summary: 'Import an external invoice with its SDI outcome (POST /IT-invoices_import)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Imported invoice')])]
    public function import(ImportInvoiceRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        return $this->successResponse(new InvoiceResource($service->import($request->importPayload())), $this->message('invoice_imported'), 201);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/simulate-supplier', operationId: 'openapiInvoiceSimulateSupplierInvoice', summary: 'Sandbox: simulate an incoming supplier invoice (POST /IT-invoices_supplier_simulate)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Simulated incoming invoice')])]
    public function simulateSupplier(SimulateSupplierInvoiceRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        return $this->successResponse(new InvoiceResource($service->simulateSupplier((string) $request->validated('fiscal_id'), $request->validated('invoice'))), $this->message('invoice_simulated'), 201);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/sync', operationId: 'openapiInvoiceSyncInvoices', summary: 'Pull the remote invoice list of a country (GET /{CC}-invoices)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function sync(SyncRequest $request, InvoiceService $service): JsonResponse
    {
        Gate::authorize('create', OaiInvoice::class);

        $country = OpenApiCountry::tryFrom((string) $request->input('country', 'IT')) ?? OpenApiCountry::Italy;
        $filters = array_filter($request->only(['fiscal_id', 'state', 'direction']), static fn (mixed $value): bool => $value !== null && $value !== []);

        return $this->successResponse($service->sync($country, $filters), $this->message('synced'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/{id}/refresh', operationId: 'openapiInvoiceRefreshInvoice', summary: 'Read the invoice again from the API (GET /{CC}-invoices/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Refreshed invoice')])]
    public function refresh(string $id, NoInputRequest $request, InvoiceService $service): JsonResponse
    {
        $invoice = $service->find($id);
        Gate::authorize('update', $invoice);

        return $this->successResponse(new InvoiceResource($service->refresh($invoice)->load('events')), $this->message('refreshed'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/{id}/retry', operationId: 'openapiInvoiceRetryInvoice', summary: 'Queue a failed transmission again', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 202, description: 'Queued invoice')])]
    public function retry(string $id, NoInputRequest $request, InvoiceService $service): JsonResponse
    {
        $invoice = $service->find($id);
        Gate::authorize('update', $invoice);

        return $this->successResponse(new InvoiceResource($service->retry($invoice)), $this->message('invoice_queued'), 202);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/invoices/{id}/response', operationId: 'openapiInvoiceRespondInvoice', summary: 'Send the buyer lifecycle status of a French invoice (POST /FR-invoices/{id}/response)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Invoice with the response')])]
    public function respond(string $id, RespondInvoiceRequest $request, InvoiceService $service): JsonResponse
    {
        $invoice = $service->find($id);
        Gate::authorize('update', $invoice);

        return $this->successResponse(new InvoiceResource($service->respond($invoice, $request->lifecycleResponse())->load('events')), $this->message('response_sent'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/invoices/{id}/download/{format}', operationId: 'openapiInvoiceDownloadInvoice', summary: 'Download the original XML or the PDF courtesy copy of an Italian invoice', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'format', in: 'path', required: true, schema: new OA\Schema(type: 'string', enum: ['xml', 'pdf']))], responses: [new OA\Response(response: 200, description: 'The document')])]
    public function download(string $id, string $format, InvoiceService $service): Response
    {
        $invoice = $service->find($id);
        Gate::authorize('view', $invoice);

        $document = $service->document($invoice, $format);

        return response($document['content'], 200, ['Content-Type' => $document['mime'], 'Content-Disposition' => 'attachment; filename="'.$document['filename'].'"']);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/invoices/{id}/attachments/{index}', operationId: 'openapiInvoiceDownloadAttachment', summary: 'Download an attachment of an invoice', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'index', in: 'path', required: true, schema: new OA\Schema(type: 'integer'))], responses: [new OA\Response(response: 200, description: 'The attachment')])]
    public function attachment(string $id, int $index, InvoiceService $service, AttachmentService $attachments): Response
    {
        $invoice = $service->find($id);
        Gate::authorize('view', $invoice);

        $file = $attachments->read($invoice, $index);

        return response($file['content'], 200, ['Content-Type' => $file['mime'], 'Content-Disposition' => 'attachment; filename="'.str_replace('"', '', $file['filename']).'"']);
    }
}
