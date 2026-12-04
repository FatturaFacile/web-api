<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptCommand;
use Modules\PagoPaEbillHub\Application\Commands\IngestPagoPaRtReceiptHandler;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use OpenApi\Attributes as OA;

/**
 * Inbound telematic receipts (RT) pushed by the technical partner. Public route: the HMAC-SHA256 signature of the body, made with the webhook secret of the
 * creditor institution that owns the slug, is the credential.
 */
final class PagoPaWebhookController extends Controller
{
    use ApiResponse;

    #[OA\Post(path: '/api/v1/webhooks/pagopa/{slug}', operationId: 'pagopaReceiptWebhook', summary: 'Receive a telematic receipt (RT) from the technical partner (HMAC-SHA256 signature)', tags: ['PagoPA'], parameters: [new OA\Parameter(name: 'slug', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Receipt processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function __invoke(string $slug, Request $request, IngestPagoPaRtReceiptHandler $handler, TenantContext $tenants): JsonResponse
    {
        $config = PagoPaIntermediaryConfig::withoutGlobalScopes()->where('webhook_slug', $slug)->where('is_active', true)->first();

        // The same answer for an unknown slug and a disabled institution: the endpoint reveals nothing.
        if ($config === null) {
            throw HubException::because('unknown_webhook', [], 404);
        }

        $secret = (string) $config->webhook_secret;
        $given = strtolower((string) preg_replace('/^sha256=/i', '', trim((string) $request->header('X-Pagopa-Signature'))));

        if ($secret === '' || $given === '' || ! hash_equals(hash_hmac('sha256', $request->getContent(), $secret), $given)) {
            throw HubException::because('invalid_signature', [], 401);
        }

        $tenant = Tenant::query()->findOrFail($config->tenant_id);
        $format = str_contains((string) $request->header('Content-Type'), 'json') ? 'json' : 'xml';

        $receipt = $tenants->runWithTenant($tenant, static fn () => $handler->handle(new IngestPagoPaRtReceiptCommand($request->getContent(), $format, (string) $config->id)));

        return $this->successResponse(new RtReceiptResource($receipt), __('pagopa_ebill_hub.messages.receipt_ingested'));
    }
}
