<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Illuminate\Support\Facades\Http;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Throwable;

/**
 * Sends an outbound message (bot answer or operator reply) to the external channel of a conversation: the Telegram bot API or the WhatsApp Business cloud
 * API (the bridge of Mod 143). Portal and web widget conversations are polled by the client and need no push. A delivery failure never breaks the chat.
 */
final class ChannelDispatcher
{
    public function deliver(CustomerChatSession $session, string $text): bool
    {
        $channel = ChannelType::tryFrom($session->channel);

        if (! in_array($channel, [ChannelType::Telegram, ChannelType::Whatsapp], true) || $session->external_identity === null || $session->channel_config_id === null) {
            return false;
        }

        $config = ChatbotChannelConfig::query()->find($session->channel_config_id);
        $credentials = (array) ($config?->credentials ?? []);

        if ($config === null || $credentials === []) {
            return false;
        }

        try {
            $response = match ($channel) {
                ChannelType::Telegram => Http::asJson()->timeout(10)->post(
                    rtrim((string) config('portal_chatbot.channels.telegram.api_base'), '/').'/bot'.($credentials['bot_token'] ?? '').'/sendMessage',
                    ['chat_id' => $session->external_identity, 'text' => mb_substr($text, 0, 4000)],
                ),
                default => Http::asJson()->timeout(10)->withToken((string) ($credentials['access_token'] ?? ''))->post(
                    rtrim((string) config('portal_chatbot.channels.whatsapp.api_base'), '/').'/'.($credentials['phone_number_id'] ?? '').'/messages',
                    ['messaging_product' => 'whatsapp', 'to' => $session->external_identity, 'type' => 'text', 'text' => ['body' => mb_substr($text, 0, 4000)]],
                ),
            };

            return $response->successful();
        } catch (Throwable $exception) {
            report($exception);

            return false;
        }
    }
}
