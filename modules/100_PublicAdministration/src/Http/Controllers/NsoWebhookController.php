<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\PublicAdministration\Application\Services\NsoOrderIngestionService;
use Modules\PublicAdministration\Http\Controllers\Concerns\InteractsWithPublicAdministration;
use Modules\PublicAdministration\Http\Requests\NsoWebhookRequest;
use Modules\PublicAdministration\Models\NsoOrder;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Endpoint of the PEPPOL access point: a signed UBL document of the NSO delivered to the company in the URL. A document that is received again is answered
 * with the order already stored.
 */
final class NsoWebhookController extends Controller
{
    use ApiResponse;
    use InteractsWithPublicAdministration;

    #[OA\Post(path: '/api/v1/webhooks/nso/orders/{tenant}', operationId: 'publicAdministrationNsoWebhook', summary: 'Receive a UBL document of the NSO from the PEPPOL access point (signed with HMAC SHA-256 in X-Nso-Signature)', tags: ['Webhooks', 'Public administration'], parameters: [new OA\Parameter(name: 'tenant', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Order stored'), new OA\Response(response: 403, description: 'Signature missing or wrong'), new OA\Response(response: 422, description: 'Document not readable')])]
    public function __invoke(NsoWebhookRequest $request, string $tenant, TenantContext $context, NsoOrderIngestionService $ingestion): JsonResponse
    {
        $model = Tenant::query()->findOrFail($tenant);

        $order = $context->runWithTenant($model, fn (): NsoOrder => $this->guarded(fn (): NsoOrder => $ingestion->ingest($request->xml(), 'webhook')));

        return $this->successResponse(['id' => $order->id, 'status' => $order->status], $this->message('nso_imported'), Response::HTTP_CREATED);
    }
}
