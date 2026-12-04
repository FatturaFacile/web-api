<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\OpenApiInvoice\Application\Services\WebhookService;
use Modules\OpenApiInvoice\Http\Requests\WebhookRequest;
use OpenApi\Attributes as OA;

/**
 * Inbound callbacks of OpenAPI.com (receipt, receipt-error, receipt-credentials, receipt-retry, customer-invoice, supplier-invoice,
 * formal-agreement). Public route: the secret bound in the callback headers, checked against the company that owns the slug, is the credential.
 */
final class WebhookController extends Controller
{
    use ApiResponse;

    #[OA\Post(path: '/api/v1/webhooks/openapi-invoice/{slug}', operationId: 'openapiInvoiceWebhook', summary: 'Receive the callbacks of OpenAPI.com Invoice (secret header)', tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'slug', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Callback stored (a replayed delivery is acknowledged as duplicate)'), new OA\Response(response: 401, description: 'Invalid secret')])]
    public function __invoke(string $slug, WebhookRequest $request, WebhookService $webhooks): JsonResponse
    {
        $body = $request->json()->all() ?: $request->all();

        return $this->successResponse($webhooks->receive($slug, $request, $body), __('openapi_invoice.messages.webhook_received'));
    }
}
