<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways;

use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Telecom\SmsSegmentCalculator;
use Modules\OmnichannelMessaging\Gateways\Concerns\CallsProviderApi;
use Modules\OmnichannelMessaging\Gateways\Dto\GatewayResult;
use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;
use Modules\OmnichannelMessaging\Gateways\Dto\OutboundMessage;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Pluggable SMS driver for Swisscom, Skebby and Twilio: alphanumeric or numeric sender, long texts (the segments are counted for the cost, the
 * provider concatenates them) and the delivery report and inbound callbacks of each provider.
 */
final class SmsGatewayAdapter implements OmnichannelGatewayInterface
{
    use CallsProviderApi;

    public function __construct(private readonly SmsSegmentCalculator $segments) {}

    public function channels(): array
    {
        return ChannelType::smsTypes();
    }

    public function send(OmnichannelMessagingAccount $account, OutboundMessage $message): GatewayResult
    {
        $segments = $this->segments->segments($message->body);
        $credits = bcmul((string) $segments, (string) config('omnichannel.sms.credits_per_segment', '1'), 4);
        $sender = $message->sender ?? $account->alphanumeric_sender_id ?? $account->credential('numeric_sender');

        $result = match ($account->channel_type) {
            ChannelType::SmsTwilio => $this->sendTwilio($account, $message, $sender),
            ChannelType::SmsSkebby => $this->sendSkebby($account, $message, $sender),
            ChannelType::SmsSwisscom => $this->sendSwisscom($account, $message, $sender),
            default => GatewayResult::failed('unsupported_channel'),
        };

        return $result->ok ? GatewayResult::accepted($result->externalMessageId, DeliveryStatus::Sent, $credits) : $result;
    }

    public function testConnection(OmnichannelMessagingAccount $account): GatewayResult
    {
        // Swisscom has no read-only endpoint: the credentials are only checked for presence.
        if ($account->channel_type === ChannelType::SmsSwisscom) {
            return $this->swisscomClient($account) === null ? GatewayResult::failed('missing_credentials') : GatewayResult::accepted(null);
        }

        $client = $account->channel_type === ChannelType::SmsTwilio ? $this->twilioClient($account) : $this->skebbyClient($account);

        if ($client === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $url = $account->channel_type === ChannelType::SmsTwilio ? $this->twilioUrl($account, '.json') : $this->skebbyUrl('status');
        $response = $this->attempt(fn (): Response => $client->get($url));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        return $response->successful() ? GatewayResult::accepted(null) : $this->failureFrom($response);
    }

    public function parseWebhook(OmnichannelMessagingAccount $account, array $payload): array
    {
        if ($account->channel_type === ChannelType::SmsTwilio) {
            return $this->parseTwilio($payload);
        }

        return $this->parseJson($payload);
    }

    private function sendTwilio(OmnichannelMessagingAccount $account, OutboundMessage $message, ?string $sender): GatewayResult
    {
        $client = $this->twilioClient($account);

        if ($client === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $form = array_filter([
            'To' => $message->recipient,
            'Body' => $message->body,
            'StatusCallback' => $message->statusCallbackUrl,
            ($account->credential('messaging_service_sid') !== null ? 'MessagingServiceSid' : 'From') => $account->credential('messaging_service_sid') ?? $sender,
        ]);
        $response = $this->attempt(fn (): Response => $client->asForm()->post($this->twilioUrl($account, '/Messages.json'), $form));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        return $response->successful() ? GatewayResult::accepted($response->json('sid')) : $this->failureFrom($response);
    }

    private function sendSkebby(OmnichannelMessagingAccount $account, OutboundMessage $message, ?string $sender): GatewayResult
    {
        $client = $this->skebbyClient($account);

        if ($client === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $payload = array_filter([
            'message_type' => 'GP',
            'message' => $message->body,
            'recipient' => [$message->recipient],
            'sender' => $sender,
            'returnCredits' => true,
        ]);
        $response = $this->attempt(fn (): Response => $client->post($this->skebbyUrl('sms'), $payload));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        if (! $response->successful() || $response->json('result') === 'ERROR') {
            return $this->failureFrom($response);
        }

        return GatewayResult::accepted((string) ($response->json('order_id') ?? $response->json('internal_order_id')));
    }

    private function sendSwisscom(OmnichannelMessagingAccount $account, OutboundMessage $message, ?string $sender): GatewayResult
    {
        $client = $this->swisscomClient($account);

        if ($client === null) {
            return GatewayResult::failed('missing_credentials');
        }

        $response = $this->attempt(fn (): Response => $client->post((string) config('omnichannel.sms.swisscom_base_url'), array_filter([
            'from' => $sender,
            'to' => $message->recipient,
            'text' => $message->body,
            'callback_url' => $message->statusCallbackUrl,
        ])));

        if ($response instanceof GatewayResult) {
            return $response;
        }

        return $response->successful() ? GatewayResult::accepted((string) ($response->json('id') ?? $response->json('message_id'))) : $this->failureFrom($response);
    }

    private function twilioClient(OmnichannelMessagingAccount $account): ?PendingRequest
    {
        $sid = $account->credential('account_sid');
        $token = $account->credential('auth_token');

        return $sid === null || $token === null ? null : $this->http()->withBasicAuth($sid, $token);
    }

    private function skebbyClient(OmnichannelMessagingAccount $account): ?PendingRequest
    {
        $userKey = $account->credential('user_key');
        $token = $account->credential('access_token');

        return $userKey === null || $token === null ? null : $this->http()->withHeaders(['user_key' => $userKey, 'Access_token' => $token]);
    }

    private function swisscomClient(OmnichannelMessagingAccount $account): ?PendingRequest
    {
        $clientId = $account->credential('api_key');
        $secret = $account->credential('api_secret');

        return $clientId === null || $secret === null ? null : $this->http()->withHeaders(['client_id' => $clientId, 'SCS-Version' => '2'])->withToken($secret);
    }

    private function twilioUrl(OmnichannelMessagingAccount $account, string $suffix): string
    {
        return rtrim((string) config('omnichannel.sms.twilio_base_url'), '/').'/2010-04-01/Accounts/'.$account->credential('account_sid').$suffix;
    }

    private function skebbyUrl(string $path): string
    {
        return rtrim((string) config('omnichannel.sms.skebby_base_url'), '/').'/'.$path;
    }

    /**
     * Twilio posts form fields: MessageSid and MessageStatus for a delivery report, From and Body for an inbound text.
     *
     * @param  array<string, mixed>  $payload
     * @return list<InboundEvent>
     */
    private function parseTwilio(array $payload): array
    {
        $sid = isset($payload['MessageSid']) ? (string) $payload['MessageSid'] : (isset($payload['SmsSid']) ? (string) $payload['SmsSid'] : null);
        $state = strtolower((string) ($payload['MessageStatus'] ?? $payload['SmsStatus'] ?? ''));

        if ($state !== '' && $state !== 'received') {
            $status = match ($state) {
                'sent' => DeliveryStatus::Sent,
                'delivered' => DeliveryStatus::Delivered,
                'read' => DeliveryStatus::Read,
                'failed', 'undelivered' => DeliveryStatus::Failed,
                default => null,
            };

            return $status === null ? [] : [new InboundEvent(InboundEvent::Status, $sid, null, status: $status, failureReason: $status === DeliveryStatus::Failed ? trim('Twilio '.($payload['ErrorCode'] ?? '').' '.($payload['ErrorMessage'] ?? '')) : null)];
        }

        if (isset($payload['From'], $payload['Body'])) {
            return [new InboundEvent(InboundEvent::Message, $sid, (string) $payload['From'], (string) $payload['Body'])];
        }

        return [];
    }

    /**
     * Swisscom and Skebby callbacks as JSON: {"type": "dlr", "id", "status", "reason"} and {"type": "mo", "id", "from", "text"}.
     *
     * @param  array<string, mixed>  $payload
     * @return list<InboundEvent>
     */
    private function parseJson(array $payload): array
    {
        $id = $payload['id'] ?? $payload['order_id'] ?? $payload['message_id'] ?? null;
        $id = $id === null ? null : (string) $id;
        $type = strtolower((string) ($payload['type'] ?? (isset($payload['status']) ? 'dlr' : 'mo')));

        if ($type === 'dlr') {
            $status = match (strtolower((string) ($payload['status'] ?? ''))) {
                'sent', 'accepted' => DeliveryStatus::Sent,
                'delivered', 'delivrd' => DeliveryStatus::Delivered,
                'failed', 'undelivered', 'rejected', 'expired' => DeliveryStatus::Failed,
                default => null,
            };

            return $status === null ? [] : [new InboundEvent(InboundEvent::Status, $id, isset($payload['recipient']) ? (string) $payload['recipient'] : null, status: $status, failureReason: $status === DeliveryStatus::Failed ? (string) ($payload['reason'] ?? $payload['status']) : null)];
        }

        $from = $payload['from'] ?? $payload['sender'] ?? null;
        $text = $payload['text'] ?? $payload['message'] ?? null;

        return $from === null || $text === null ? [] : [new InboundEvent(InboundEvent::Message, $id, (string) $from, (string) $text)];
    }
}
