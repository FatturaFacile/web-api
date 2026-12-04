<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\WebhookService;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Resources\ApiLogResource;
use Modules\OpenApiInvoice\Http\Resources\WebhookEventResource;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;
use OpenApi\Attributes as OA;

/**
 * Audit logs: the calls to the API (with the raw error answers) and the callbacks received, with manual reprocessing.
 */
final class LogController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/api-logs', operationId: 'openapiInvoiceListApiLogs', summary: 'List the API calls with their redacted request and response', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'API calls')])]
    public function apiLogs(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiApiLog::class);

        return $this->paged($queries->apiLogs($this->filters(), $this->perPage()), ApiLogResource::class);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/api-logs/{id}', operationId: 'openapiInvoiceShowApiLog', summary: 'Show one API call', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'API call')])]
    public function showApiLog(string $id): JsonResponse
    {
        $log = OaiApiLog::query()->findOrFail($id);
        Gate::authorize('view', $log);

        return $this->successResponse(new ApiLogResource($log), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/webhook-events', operationId: 'openapiInvoiceListWebhookEvents', summary: 'List the callbacks received from OpenAPI.com', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Callbacks')])]
    public function webhookEvents(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiWebhookEvent::class);

        return $this->paged($queries->webhookEvents($this->filters(), $this->perPage()), WebhookEventResource::class);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/webhook-events/{id}', operationId: 'openapiInvoiceShowWebhookEvent', summary: 'Show one callback with its payload and error', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Callback')])]
    public function showWebhookEvent(string $id, WebhookService $service): JsonResponse
    {
        $event = $service->find($id);
        Gate::authorize('view', $event);

        return $this->successResponse(new WebhookEventResource($event), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/webhook-events/{id}/reprocess', operationId: 'openapiInvoiceReprocessWebhookEvent', summary: 'Process a failed or stuck callback again', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Reprocessed callback')])]
    public function reprocess(string $id, NoInputRequest $request, WebhookService $service): JsonResponse
    {
        $event = $service->find($id);
        Gate::authorize('update', $event);

        return $this->successResponse(new WebhookEventResource($service->reprocess($event)), $this->message('webhook_reprocessed'));
    }
}
