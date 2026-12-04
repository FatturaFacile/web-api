<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Gateways\Dto\OutboundMessage;
use Modules\OmnichannelMessaging\Gateways\GatewayResolver;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Hands one queued message to its gateway and records the answer. Compliance is checked once more here: a STOP that arrived while the message waited
 * in the queue still blocks it.
 */
final class MessageSender
{
    public const string Sent = 'sent';

    public const string Retry = 'retry';

    public const string Failed = 'failed';

    public function __construct(
        private readonly GatewayResolver $gateways,
        private readonly ComplianceChecker $compliance,
        private readonly DocumentAttachmentService $attachments,
        private readonly DeliveryStatusUpdater $status,
    ) {}

    /**
     * @return self::Sent|self::Retry|self::Failed
     */
    public function send(MessageDeliveryLog $log): string
    {
        if ($log->delivery_status !== DeliveryStatus::Queued) {
            return self::Sent;
        }

        $account = $log->account;
        $thread = $log->thread;

        if ($account === null || ! $account->is_active) {
            return $this->fail($log, 'account_inactive');
        }

        $phone = $thread->recipient_phone_e164;
        $recipient = $account->channel_type->isTelegram() ? $thread->recipient_telegram_chat_id : $phone;

        if ($recipient === null) {
            return $this->fail($log, 'no_recipient');
        }

        $report = $this->compliance->check($account, $account->channel_type->isTelegram() ? null : $phone, $log->category ?? MessageCategory::Utility, true, $this->compliance->consentKey($phone, $thread->recipient_telegram_chat_id));

        if (! $report->allowed()) {
            return $this->fail($log, 'compliance:'.$report->decision->reason);
        }

        $payload = (array) $log->interactive_payload;
        $sender = $report->decision->senderOverride ?? ($account->channel_type->isSms() ? $account->alphanumeric_sender_id : null);

        $message = new OutboundMessage(
            $recipient,
            $log->message_body,
            isset($payload['external_template_name']) ? (string) $payload['external_template_name'] : null,
            (string) ($payload['language'] ?? 'en'),
            array_values(array_map('strval', (array) ($payload['template_parameters'] ?? []))),
            array_values((array) ($payload['buttons'] ?? [])),
            $this->attachments->exists($log) ? $this->attachments->signedUrl($log) : null,
            $this->attachments->filename($log),
            $sender,
            $account->channel_type->isSms() ? route('omnichannel.webhooks.sms', ['accountId' => $account->id]) : null,
        );

        $result = $this->gateways->for($account->channel_type)->send($account, $message);

        if (! $result->ok) {
            return $result->retryable ? self::Retry : $this->fail($log, (string) $result->error);
        }

        $log->forceFill([
            'external_message_id' => $result->externalMessageId,
            'sender_identifier' => $sender ?? ($account->channel_type->isWhatsApp() ? $account->waba_phone_number_id : $account->telegram_bot_username),
            'recipient_identifier' => $recipient,
            'cost_credits_used' => $result->credits,
        ])->save();

        $this->status->apply($log, $result->status);

        return self::Sent;
    }

    public function fail(MessageDeliveryLog $log, string $reason): string
    {
        $this->status->apply($log, DeliveryStatus::Failed, null, $reason);

        return self::Failed;
    }
}
