<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Modules\ConversationalPortalAiBot\Application\Services\OmnichannelService;
use Modules\ConversationalPortalAiBot\Http\Support\ActorResolver;
use Modules\ConversationalPortalAiBot\Http\Support\PostgresTenantSession;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use OpenApi\Attributes as OA;

/**
 * Inbound webhooks of the omnichannel bridges: the Telegram bot API and the WhatsApp Business cloud API (Mod 143). The public key in the URL selects the
 * company and channel; every call is authenticated by the secret the provider signs it with, compared in constant time. The body is never trusted to name
 * a tenant, a customer or a role.
 */
final class WebhookController extends Controller
{
    public function __construct(private readonly OmnichannelService $omnichannel, private readonly ActorResolver $resolver, private readonly PostgresTenantSession $postgres) {}

    #[OA\Post(path: '/api/v1/chatbot/webhooks/telegram/{publicKey}', operationId: 'chatbotTelegramWebhook', summary: 'Telegram bot webhook', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'Accepted'), new OA\Response(response: 403, description: 'Bad secret')])]
    public function telegram(Request $request): JsonResponse
    {
        $config = $this->config($request);
        $secret = (string) $config->webhook_secret;

        abort_unless($secret !== '' && hash_equals($secret, (string) $request->header('X-Telegram-Bot-Api-Secret-Token')), 403);

        $chat = data_get($request->input(), 'message.chat.id');
        $text = data_get($request->input(), 'message.text');

        if ($chat !== null && is_string($text) && $text !== '') {
            $this->omnichannel->receive($config, (string) $chat, $text);
        }

        return response()->json(['ok' => true]);
    }

    #[OA\Get(path: '/api/v1/chatbot/webhooks/whatsapp/{publicKey}', operationId: 'chatbotWhatsappVerify', summary: 'WhatsApp Business webhook verification handshake', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'Challenge'), new OA\Response(response: 403, description: 'Bad token')])]
    public function whatsappVerify(Request $request): Response
    {
        $config = $this->config($request);
        $secret = (string) $config->webhook_secret;

        abort_unless($request->query('hub_mode') === 'subscribe' && $secret !== '' && hash_equals($secret, (string) $request->query('hub_verify_token')), 403);

        return response((string) $request->query('hub_challenge'), 200, ['Content-Type' => 'text/plain']);
    }

    #[OA\Post(path: '/api/v1/chatbot/webhooks/whatsapp/{publicKey}', operationId: 'chatbotWhatsappWebhook', summary: 'WhatsApp Business inbound messages', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'Accepted'), new OA\Response(response: 403, description: 'Bad signature')])]
    public function whatsapp(Request $request): JsonResponse
    {
        $config = $this->config($request);
        $appSecret = (string) (((array) $config->credentials)['app_secret'] ?? '');
        $expected = 'sha256='.hash_hmac('sha256', $request->getContent(), $appSecret);

        abort_unless($appSecret !== '' && hash_equals($expected, (string) $request->header('X-Hub-Signature-256')), 403);

        foreach ((array) $request->input('entry', []) as $entry) {
            foreach ((array) data_get($entry, 'changes', []) as $change) {
                foreach ((array) data_get($change, 'value.messages', []) as $message) {
                    $from = data_get($message, 'from');
                    $body = data_get($message, 'text.body');

                    if (is_string($from) && is_string($body) && $body !== '') {
                        $this->omnichannel->receive($config, $from, $body);
                    }
                }
            }
        }

        return response()->json(['ok' => true]);
    }

    private function config(Request $request): ChatbotChannelConfig
    {
        $config = $this->resolver->config($request);
        abort_if($config === null || $config->tenant_id === null, 404);

        $this->postgres->apply((string) $config->tenant_id);

        return $config;
    }
}
