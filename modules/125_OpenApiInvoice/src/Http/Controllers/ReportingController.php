<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\EReportingService;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\CreateEReportRequest;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\PaymentNotificationRequest;
use Modules\OpenApiInvoice\Http\Resources\EreportResource;
use Modules\OpenApiInvoice\Models\OaiEreport;
use OpenApi\Attributes as OA;

/**
 * French e-reporting (FR-ereporting) and payment notifications (FR-payment-notifications).
 */
final class ReportingController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/ereports', operationId: 'openapiInvoiceListEReports', summary: 'List the e-reports and payment notifications (local mirror)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'E-reports')])]
    public function index(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiEreport::class);

        return $this->paged($queries->ereports($this->filters(), $this->perPage()), EreportResource::class);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/ereports', operationId: 'openapiInvoiceCreateEReport', summary: 'Submit a transaction or payment report (POST /FR-ereporting)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Submitted report')])]
    public function store(CreateEReportRequest $request, EReportingService $service): JsonResponse
    {
        Gate::authorize('create', OaiEreport::class);

        return $this->successResponse(new EreportResource($service->create($request->report())), $this->message('ereport_created'), 201);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/ereports/sync', operationId: 'openapiInvoiceSyncEReports', summary: 'Mirror the remote e-reports (GET /FR-ereporting)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function sync(NoInputRequest $request, EReportingService $service): JsonResponse
    {
        Gate::authorize('create', OaiEreport::class);

        return $this->successResponse($service->sync(array_filter($request->only(['fiscal_id', 'state', 'type', 'kind']))), $this->message('synced'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/ereports/{id}', operationId: 'openapiInvoiceShowEReport', summary: 'Show an e-report', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'E-report')])]
    public function show(string $id, EReportingService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('view', $report);

        return $this->successResponse(new EreportResource($report), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/ereports/{id}/refresh', operationId: 'openapiInvoiceRefreshEReport', summary: 'Read the e-report again from the API (GET /FR-ereporting/{id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Refreshed e-report')])]
    public function refresh(string $id, NoInputRequest $request, EReportingService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EreportResource($service->refresh($report)), $this->message('refreshed'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/payment-notifications', operationId: 'openapiInvoiceNotifyPayment', summary: 'Tell the platform an invoice was paid (POST /FR-payment-notifications)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Recorded notification')])]
    public function notifyPayment(PaymentNotificationRequest $request, EReportingService $service): JsonResponse
    {
        Gate::authorize('create', OaiEreport::class);

        return $this->successResponse(new EreportResource($service->notifyPayment($request->notification())), $this->message('payment_notified'), 201);
    }
}
