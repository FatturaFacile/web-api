<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\PagoPaEbillHub\Application\Commands\ProcessEbillHubWebhookHandler;
use Modules\SwissEbill\Domain\Exceptions\InvalidTransitionException;
use OpenApi\Attributes as OA;

/**
 * Inbound status notifications of the eBill network for the transmissions of a biller profile. Public route: the signature of the call, verified with the
 * secret of the profile that owns the slug, is the credential.
 */
final class EbillHubWebhookController extends Controller
{
    use ApiResponse;

    #[OA\Post(path: '/api/v1/webhooks/ebill-hub/{slug}', operationId: 'ebillHubWebhook', summary: 'Receive the status notifications of the eBill network for a biller profile (HMAC-SHA256)', tags: ['eBill hub'], parameters: [new OA\Parameter(name: 'slug', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Notifications processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function __invoke(string $slug, Request $request, ProcessEbillHubWebhookHandler $handler): JsonResponse
    {
        try {
            $results = $handler->handle($slug, $request, $request->json()->all() ?: $request->all());
        } catch (InvalidTransitionException $e) {
            // The notification does not fit the state yet (it overtook the receipt): the network should deliver it again.
            return response()->json(['type' => 'https://httpstatuses.com/409', 'title' => $e->errorCode(), 'status' => 409, 'detail' => $e->getMessage(), 'code' => $e->errorCode()], 409, ['Content-Type' => 'application/problem+json']);
        }

        return $this->successResponse(['events' => $results], __('pagopa_ebill_hub.messages.webhook_processed'));
    }
}
