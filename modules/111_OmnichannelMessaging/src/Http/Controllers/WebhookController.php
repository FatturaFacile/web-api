<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Str;
use Modules\OmnichannelMessaging\Application\Services\InboundWebhookProcessor;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Http\Controllers\Concerns\RespondsWithPages;
use Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;
use OpenApi\Attributes as OA;

/**
 * Public callbacks of the providers. WhatsApp, Telegram and the SMS gateways each post to their own URL; the signature middleware has already
 * authenticated the call and stored the account on the request.
 */
final class WebhookController extends Controller
{
    use RespondsWithPages;

    public function __construct(private readonly InboundWebhookProcessor $processor) {}

    #[OA\Get(path: '/api/webhooks/omnichannel/whatsapp/{accountId}', operationId: 'omnichannelWhatsAppWebhookVerify', summary: 'Meta webhook verification challenge (hub.mode, hub.verify_token, hub.challenge)', tags: ['Omnichannel Webhooks'], parameters: [new OA\Parameter(name: 'accountId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The challenge, as plain text'), new OA\Response(response: 403, description: 'Wrong verify token')])]
    public function verifyWhatsApp(Request $request, string $accountId): Response
    {
        $account = Str::isUuid($accountId)
            ? OmnichannelMessagingAccount::query()->withoutGlobalScope(TenantScope::class)->where('channel_type', ChannelType::WhatsAppCloudApiMeta->value)->find($accountId)
            : null;

        $mode = (string) $request->query('hub_mode', $request->query('hub.mode', ''));
        $token = (string) $request->query('hub_verify_token', $request->query('hub.verify_token', ''));
        $challenge = (string) $request->query('hub_challenge', $request->query('hub.challenge', ''));
        $expected = (string) $account?->credential('verify_token');

        if ($account === null || $mode !== 'subscribe' || $expected === '' || ! hash_equals($expected, $token)) {
            return response(__('omnichannel_errors.webhook.invalid_verify_token'), 403, ['Content-Type' => 'text/plain']);
        }

        return response($challenge, 200, ['Content-Type' => 'text/plain']);
    }

    #[OA\Post(path: '/api/webhooks/omnichannel/whatsapp/{accountId}', operationId: 'omnichannelWhatsAppWebhook', summary: 'WhatsApp Cloud API callback: delivery statuses, customer texts and button replies (X-Hub-Signature-256 HMAC-SHA256)', tags: ['Omnichannel Webhooks'], parameters: [new OA\Parameter(name: 'accountId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function whatsApp(Request $request): JsonResponse
    {
        return $this->handle($request);
    }

    #[OA\Post(path: '/api/webhooks/omnichannel/telegram/{accountId}', operationId: 'omnichannelTelegramWebhook', summary: 'Telegram bot update: customer texts and inline button callbacks (X-Telegram-Bot-Api-Secret-Token)', tags: ['Omnichannel Webhooks'], parameters: [new OA\Parameter(name: 'accountId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid secret token')])]
    public function telegram(Request $request): JsonResponse
    {
        return $this->handle($request);
    }

    #[OA\Post(path: '/api/webhooks/omnichannel/sms/{accountId}', operationId: 'omnichannelSmsWebhook', summary: 'SMS gateway callback: delivery reports and inbound texts (Twilio X-Twilio-Signature, other providers X-Signature HMAC-SHA256 or X-Webhook-Token)', tags: ['Omnichannel Webhooks'], parameters: [new OA\Parameter(name: 'accountId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Processed'), new OA\Response(response: 401, description: 'Invalid signature')])]
    public function sms(Request $request): JsonResponse
    {
        return $this->handle($request);
    }

    private function handle(Request $request): JsonResponse
    {
        /** @var OmnichannelMessagingAccount $account */
        $account = $request->attributes->get(VerifyOmnichannelWebhookSignature::AccountAttribute);
        $processed = $this->processor->process($account, $request->all());

        return $this->successResponse(['processed' => $processed]);
    }
}
