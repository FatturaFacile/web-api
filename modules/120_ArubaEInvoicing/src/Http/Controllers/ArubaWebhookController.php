<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\ArubaEInvoicing\Application\Services\ArubaWebhookService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\ArubaWebhookRequest;

/**
 * Callbacks of Aruba (createInvoice, createNotification, updateInvoiceStatus, updateUsage). Authenticated by the API key of the tenant in the
 * Authorization header and, when configured, by the source IP; logged raw, idempotent and processed by a queued job.
 */
final class ArubaWebhookController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaWebhookService $webhooks) {}

    public function __invoke(ArubaWebhookRequest $request, string $endpoint): JsonResponse
    {
        $result = $this->webhooks->accept($request->configuration(), $endpoint, $request);

        return $this->successResponse(['state' => $result['log']->state], $this->message($result['status'] === ArubaWebhookService::Duplicate ? 'webhook_duplicate' : 'webhook_accepted'), $result['status']);
    }
}
