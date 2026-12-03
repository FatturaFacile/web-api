<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways;

use Illuminate\Http\Client\Response;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Gateways\Concerns\CallsProviderApi;
use Modules\OmnichannelMessaging\Gateways\Dto\GatewayResult;
use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;
use Modules\OmnichannelMessaging\Gateways\Dto\OutboundMessage;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Telegram Bot API: formatted messages, PDF documents and inline keyboards (callback buttons and links). Telegram reports no delivery receipts, so a
 * message the API accepted counts as delivered to the chat.
 */
final class TelegramBotGateway implements OmnichannelGatewayInterface
{
    use CallsProviderApi;

    private const int CAPTION_LIMIT = 1024;

    public function channels(): array
    {
        return [ChannelType::TelegramBot];
    }

    public function send(OmnichannelMessagingAccount $account, OutboundMessage $message): GatewayResult
    {
        $token = $account->credential('bot_token');

        if ($token === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $markup = $this->keyboard($message->buttons);
        $lastId = null;

        if ($message->documentUrl !== null) {
            $fits = mb_strlen($message->body) <= self::CAPTION_LIMIT;
            $result = $this->call($token, 'sendDocument', array_filter([
                'chat_id' => $message->recipient,
                'document' => $message->documentUrl,
                'caption' => $fits ? $message->body : null,
                'reply_markup' => $fits ? $markup : null,
            ]));

            if (! $result['ok']) {
                return $result['failure'];
            }

            $lastId = $result['id'];

            if ($fits) {
                return GatewayResult::accepted($lastId, DeliveryStatus::Delivered);
            }
        }

        $result = $this->call($token, 'sendMessage', array_filter(['chat_id' => $message->recipient, 'text' => $message->body, 'reply_markup' => $markup]));

        return $result['ok'] ? GatewayResult::accepted($result['id'], DeliveryStatus::Delivered) : $result['failure'];
    }

    public function testConnection(OmnichannelMessagingAccount $account): GatewayResult
    {
        $token = $account->credential('bot_token');

        if ($token === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $response = $this->attempt(fn (): Response => $this->http()->get($this->url($token, 'getMe')));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        return $response->successful() && $response->json('ok') === true ? GatewayResult::accepted((string) $response->json('result.username')) : $this->failureFrom($response);
    }

    /**
     * Points the bot at the callback URL of the account; Telegram then sends the secret token in X-Telegram-Bot-Api-Secret-Token.
     */
    public function registerWebhook(OmnichannelMessagingAccount $account, string $url): GatewayResult
    {
        $token = $account->credential('bot_token');

        if ($token === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $result = $this->call($token, 'setWebhook', array_filter(['url' => $url, 'secret_token' => $account->webhook_secret, 'allowed_updates' => ['message', 'callback_query']]));

        return $result['ok'] ? GatewayResult::accepted(null) : $result['failure'];
    }

    public function parseWebhook(OmnichannelMessagingAccount $account, array $payload): array
    {
        $callback = (array) ($payload['callback_query'] ?? []);

        if ($callback !== [] && isset($callback['data'])) {
            $chat = (string) ($callback['message']['chat']['id'] ?? $callback['from']['id'] ?? '');

            return [new InboundEvent(
                InboundEvent::Button,
                isset($callback['id']) ? 'cb:'.$callback['id'] : null,
                $chat === '' ? null : $chat,
                (string) $callback['data'],
                (string) $callback['data'],
                isset($callback['message']['message_id']) ? (string) $callback['message']['message_id'] : null,
            )];
        }

        $message = (array) ($payload['message'] ?? []);

        if ($message === [] || ! isset($message['chat']['id'])) {
            return [];
        }

        return [new InboundEvent(
            InboundEvent::Message,
            isset($message['message_id']) ? (string) $message['message_id'] : null,
            (string) $message['chat']['id'],
            (string) ($message['text'] ?? $message['caption'] ?? '['.($message['document']['mime_type'] ?? 'attachment').']'),
            timestamp: isset($message['date']) ? (int) $message['date'] : null,
        )];
    }

    private function url(string $token, string $method): string
    {
        return rtrim((string) config('omnichannel.telegram.base_url'), '/').'/bot'.$token.'/'.$method;
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array{ok: true, id: string|null}|array{ok: false, failure: GatewayResult}
     */
    private function call(string $token, string $method, array $payload): array
    {
        $response = $this->attempt(fn (): Response => $this->http()->post($this->url($token, $method), $payload));

        if ($response instanceof GatewayResult) {
            return ['ok' => false, 'failure' => $response];
        }

        if (! $response->successful() || $response->json('ok') !== true) {
            return ['ok' => false, 'failure' => $this->failureFrom($response)];
        }

        $id = $response->json('result.message_id');

        return ['ok' => true, 'id' => $id === null ? null : (string) $id];
    }

    /**
     * @param  list<array{id: string, type: string, label: string, url?: string}>  $buttons
     * @return array{inline_keyboard: list<list<array<string, string>>>}|null
     */
    private function keyboard(array $buttons): ?array
    {
        if ($buttons === []) {
            return null;
        }

        $row = [];

        foreach ($buttons as $button) {
            $row[] = $button['type'] === 'url' && isset($button['url'])
                ? ['text' => $button['label'], 'url' => $button['url']]
                : ['text' => $button['label'], 'callback_data' => mb_strcut($button['id'], 0, 64)];
        }

        return ['inline_keyboard' => array_map(static fn (array $button): array => [$button], $row)];
    }
}
