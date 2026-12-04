<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;
use Modules\OmnichannelMessaging\Jobs\EvaluateOmnichannelFallbackJob;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * The cascade fallback: a transactional message (utility, authentication) that went out on WhatsApp or Telegram and failed, or is still not delivered
 * after the delay of the account, is repeated as an SMS through the active SMS gateway, respecting the telecom rules of the destination. The SMS points
 * to the message it replaces through parent_message_id and the original is marked "fallback triggered".
 */
final class FallbackEngine
{
    public function __construct(
        private readonly ComplianceChecker $compliance,
        private readonly DocumentAttachmentService $attachments,
        private readonly DeliveryStatusUpdater $status,
        private readonly TenantContext $tenant,
    ) {}

    /**
     * Queues the delayed check for a freshly queued message when it is eligible.
     */
    public function schedule(MessageDeliveryLog $log, OmnichannelMessagingAccount $account): void
    {
        if (! $this->eligible($log)) {
            return;
        }

        $delay = max((int) config('omnichannel.fallback.min_delay_minutes', 1), min((int) config('omnichannel.fallback.max_delay_minutes', 1440), $account->fallback_delay_minutes));

        EvaluateOmnichannelFallbackJob::dispatch((string) $this->tenant->getTenantId(), $log->id)->delay(now()->addMinutes($delay));
    }

    /**
     * Sends the SMS when the primary message needs it; returns the new SMS log, or null when nothing was (or could be) sent.
     */
    public function evaluate(MessageDeliveryLog $primary): ?MessageDeliveryLog
    {
        if (! $this->eligible($primary) || $primary->delivery_status->isDeliveredOrBeyond() || $primary->delivery_status === DeliveryStatus::FallbackTriggered) {
            return null;
        }

        if ($primary->fallbacks()->exists()) {
            return null;
        }

        $thread = $primary->thread;
        $phone = $thread->recipient_phone_e164;

        if ($phone === null) {
            return null;
        }

        $sms = OmnichannelMessagingAccount::query()
            ->where('is_active', true)
            ->whereIn('channel_type', ChannelType::smsValues())
            ->orderByDesc('is_default_for_channel')
            ->orderBy('created_at')
            ->first();

        if ($sms === null) {
            Log::info('omnichannel.fallback.no_sms_gateway', ['message' => $primary->id]);

            return null;
        }

        $report = $this->compliance->check($sms, $phone, $primary->category ?? MessageCategory::Utility, true);

        if (! $report->allowed()) {
            Log::warning('omnichannel.fallback.blocked', ['message' => $primary->id, 'reason' => $report->decision->reason]);

            return null;
        }

        $fallback = DB::transaction(function () use ($primary, $sms, $phone): MessageDeliveryLog {
            $log = MessageDeliveryLog::query()->create([
                'thread_id' => $primary->thread_id,
                'account_id' => $sms->id,
                'channel_type' => $sms->channel_type->value,
                'direction' => MessageDirection::Outbound->value,
                'recipient_identifier' => $phone,
                'message_body' => $this->smsBody($primary),
                'attachment_document_type' => $primary->attachment_document_type,
                'attachment_storage_path' => $primary->attachment_storage_path,
                'payment_link_url' => $primary->payment_link_url,
                'category' => $primary->category?->value,
                'delivery_status' => DeliveryStatus::Queued->value,
                'is_fallback_attempt' => true,
                'parent_message_id' => $primary->id,
                'queued_at' => now(),
                'created_by' => $primary->created_by,
            ]);

            $this->status->apply($primary, DeliveryStatus::FallbackTriggered, null, $primary->failure_reason);

            return $log;
        });

        SendOmnichannelMessageJob::dispatch((string) $this->tenant->getTenantId(), $fallback->id);

        return $fallback;
    }

    private function eligible(MessageDeliveryLog $log): bool
    {
        return $log->direction === MessageDirection::Outbound
            && ! $log->is_system
            && ! $log->is_fallback_attempt
            && ! $log->channel_type->isSms()
            && ($log->category ?? MessageCategory::Utility)->isTransactional();
    }

    /**
     * An SMS cannot carry a document or buttons, so the PDF and the payment link travel as links (the document link lives seven days).
     */
    private function smsBody(MessageDeliveryLog $primary): string
    {
        $lines = [$primary->message_body];
        $document = $this->attachments->signedUrl($primary, 60 * 24 * 7);

        if ($document !== null && ! str_contains($primary->message_body, $document)) {
            $lines[] = $document;
        }

        if ($primary->payment_link_url !== null && ! str_contains($primary->message_body, $primary->payment_link_url)) {
            $lines[] = $primary->payment_link_url;
        }

        return implode("\n", $lines);
    }
}
