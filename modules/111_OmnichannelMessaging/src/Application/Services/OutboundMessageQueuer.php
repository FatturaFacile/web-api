<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Queues a free-form message of a thread (operator reply, automatic answer to a button) and the system lines that document what happened.
 */
final class OutboundMessageQueuer
{
    public function __construct(private readonly ThreadService $threads, private readonly TenantContext $tenant) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function queueFreeform(ConversationThread $thread, OmnichannelMessagingAccount $account, string $body, MessageCategory $category, ?string $userId, array $payload = []): MessageDeliveryLog
    {
        $log = DB::transaction(function () use ($thread, $account, $body, $category, $userId, $payload): MessageDeliveryLog {
            $log = MessageDeliveryLog::query()->create([
                'thread_id' => $thread->id,
                'account_id' => $account->id,
                'channel_type' => $account->channel_type->value,
                'direction' => MessageDirection::Outbound->value,
                'recipient_identifier' => $account->channel_type->isTelegram() ? $thread->recipient_telegram_chat_id : $thread->recipient_phone_e164,
                'message_body' => $body,
                'category' => $category->value,
                'interactive_payload' => $payload === [] ? null : $payload,
                'delivery_status' => DeliveryStatus::Queued->value,
                'queued_at' => now(),
                'created_by' => $userId,
            ]);

            $this->threads->touchOutbound($thread, $account->channel_type, $account);

            return $log;
        });

        SendOmnichannelMessageJob::dispatch((string) $this->tenant->getTenantId(), $log->id);

        return $log;
    }

    /**
     * An internal audit line in the timeline of the thread ("the customer confirmed the appointment"); it never leaves the ERP.
     *
     * @param  array<string, mixed>  $payload
     */
    public function recordSystemMessage(ConversationThread $thread, string $body, array $payload = []): MessageDeliveryLog
    {
        return MessageDeliveryLog::query()->create([
            'thread_id' => $thread->id,
            'account_id' => $thread->account_id,
            'channel_type' => $thread->preferred_channel->value,
            'direction' => MessageDirection::Outbound->value,
            'sender_identifier' => 'system',
            'message_body' => $body,
            'interactive_payload' => $payload === [] ? null : $payload,
            'delivery_status' => DeliveryStatus::Delivered->value,
            'is_system' => true,
            'queued_at' => now(),
            'sent_at' => now(),
            'delivered_at' => now(),
        ]);
    }
}
