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
 * WhatsApp Business through the Meta Graph (Cloud) API: approved template messages with a PDF document header, body variables and quick reply
 * buttons, free-form replies inside the 24 hour customer service window, and the webhook payloads of Meta (statuses, texts, button taps).
 */
final class WhatsAppCloudApiGateway implements OmnichannelGatewayInterface
{
    use CallsProviderApi;

    public function channels(): array
    {
        return [ChannelType::WhatsAppCloudApiMeta];
    }

    public function send(OmnichannelMessagingAccount $account, OutboundMessage $message): GatewayResult
    {
        $token = $account->credential('access_token');

        if ($token === null || $account->waba_phone_number_id === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $payload = $message->isTemplate() ? $this->templatePayload($message) : $this->sessionPayload($message);
        $response = $this->attempt(fn (): Response => $this->http()->withToken($token)->post($this->url($account->waba_phone_number_id.'/messages'), $payload));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        if (! $response->successful()) {
            return $this->failureFrom($response);
        }

        return GatewayResult::accepted($response->json('messages.0.id'));
    }

    public function testConnection(OmnichannelMessagingAccount $account): GatewayResult
    {
        $token = $account->credential('access_token');

        if ($token === null || $account->waba_phone_number_id === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $response = $this->attempt(fn (): Response => $this->http()->withToken($token)->get($this->url($account->waba_phone_number_id), ['fields' => 'id,display_phone_number,verified_name']));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        return $response->successful() ? GatewayResult::accepted((string) $response->json('display_phone_number')) : $this->failureFrom($response);
    }

    public function parseWebhook(OmnichannelMessagingAccount $account, array $payload): array
    {
        $events = [];

        foreach ((array) ($payload['entry'] ?? []) as $entry) {
            foreach ((array) ($entry['changes'] ?? []) as $change) {
                $value = (array) ($change['value'] ?? []);

                foreach ((array) ($value['statuses'] ?? []) as $status) {
                    $events[] = $this->statusEvent((array) $status);
                }

                foreach ((array) ($value['messages'] ?? []) as $message) {
                    $events[] = $this->messageEvent((array) $message);
                }
            }
        }

        return array_values(array_filter($events));
    }

    /**
     * Meta wants the primary language subtag it approved the template under (it, de, fr, en).
     */
    public static function languageOf(string $localeCode): string
    {
        return strtolower(explode('-', str_replace('_', '-', $localeCode))[0]);
    }

    private function url(string $path): string
    {
        return rtrim((string) config('omnichannel.whatsapp.base_url'), '/').'/'.trim((string) config('omnichannel.whatsapp.api_version'), '/').'/'.ltrim($path, '/');
    }

    /**
     * @return array<string, mixed>
     */
    private function templatePayload(OutboundMessage $message): array
    {
        $components = [];

        if ($message->documentUrl !== null) {
            $components[] = ['type' => 'header', 'parameters' => [['type' => 'document', 'document' => array_filter(['link' => $message->documentUrl, 'filename' => $message->documentFilename])]]];
        }

        if ($message->templateParameters !== []) {
            $components[] = ['type' => 'body', 'parameters' => array_map(static fn (string $value): array => ['type' => 'text', 'text' => $value], $message->templateParameters)];
        }

        $index = 0;

        foreach ($message->buttons as $button) {
            if ($button['type'] === 'quick_reply') {
                $components[] = ['type' => 'button', 'sub_type' => 'quick_reply', 'index' => (string) $index, 'parameters' => [['type' => 'payload', 'payload' => $button['id']]]];
            }

            $index++;
        }

        return [
            'messaging_product' => 'whatsapp',
            'to' => ltrim($message->recipient, '+'),
            'type' => 'template',
            'template' => ['name' => $message->templateName, 'language' => ['code' => $message->languageCode], 'components' => $components],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function sessionPayload(OutboundMessage $message): array
    {
        $base = ['messaging_product' => 'whatsapp', 'to' => ltrim($message->recipient, '+')];
        $replies = array_values(array_filter($message->buttons, static fn (array $button): bool => $button['type'] === 'quick_reply'));

        if ($message->documentUrl !== null) {
            return $base + ['type' => 'document', 'document' => array_filter(['link' => $message->documentUrl, 'filename' => $message->documentFilename, 'caption' => mb_substr($message->body, 0, 1024)])];
        }

        if ($replies !== []) {
            return $base + ['type' => 'interactive', 'interactive' => [
                'type' => 'button',
                'body' => ['text' => $message->body],
                'action' => ['buttons' => array_map(static fn (array $button): array => ['type' => 'reply', 'reply' => ['id' => $button['id'], 'title' => mb_substr($button['label'], 0, 20)]], array_slice($replies, 0, 3))],
            ]];
        }

        return $base + ['type' => 'text', 'text' => ['body' => $message->body, 'preview_url' => true]];
    }

    /**
     * @param  array<string, mixed>  $status
     */
    private function statusEvent(array $status): ?InboundEvent
    {
        $mapped = match ((string) ($status['status'] ?? '')) {
            'sent' => DeliveryStatus::Sent,
            'delivered' => DeliveryStatus::Delivered,
            'read' => DeliveryStatus::Read,
            'failed' => DeliveryStatus::Failed,
            default => null,
        };

        if ($mapped === null || ! isset($status['id'])) {
            return null;
        }

        $error = (array) ($status['errors'][0] ?? []);
        $reason = $mapped === DeliveryStatus::Failed ? trim(($error['code'] ?? '').' '.($error['title'] ?? $error['message'] ?? '')) : null;

        return new InboundEvent(InboundEvent::Status, (string) $status['id'], isset($status['recipient_id']) ? '+'.$status['recipient_id'] : null, status: $mapped, failureReason: $reason === '' ? null : $reason, timestamp: isset($status['timestamp']) ? (int) $status['timestamp'] : null);
    }

    /**
     * @param  array<string, mixed>  $message
     */
    private function messageEvent(array $message): ?InboundEvent
    {
        if (! isset($message['from'])) {
            return null;
        }

        $from = '+'.ltrim((string) $message['from'], '+');
        $id = isset($message['id']) ? (string) $message['id'] : null;
        $context = isset($message['context']['id']) ? (string) $message['context']['id'] : null;
        $timestamp = isset($message['timestamp']) ? (int) $message['timestamp'] : null;
        $type = (string) ($message['type'] ?? 'text');

        if ($type === 'button') {
            return new InboundEvent(InboundEvent::Button, $id, $from, (string) ($message['button']['text'] ?? ''), (string) ($message['button']['payload'] ?? ''), $context, timestamp: $timestamp);
        }

        if ($type === 'interactive') {
            $reply = (array) ($message['interactive']['button_reply'] ?? $message['interactive']['list_reply'] ?? []);

            return new InboundEvent(InboundEvent::Button, $id, $from, (string) ($reply['title'] ?? ''), (string) ($reply['id'] ?? ''), $context, timestamp: $timestamp);
        }

        $text = $type === 'text' ? (string) ($message['text']['body'] ?? '') : '['.$type.']';

        return new InboundEvent(InboundEvent::Message, $id, $from, $text, referencedExternalId: $context, timestamp: $timestamp);
    }
}
