<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Carbon\CarbonInterface;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Finds or opens the conversation of a recipient and keeps its counters and status in step with the messages.
 */
final class ThreadService
{
    public function findOrCreate(
        ChannelType $channel,
        ?string $phoneE164,
        ?string $telegramChatId,
        ?string $contactId,
        ?LinkedEntityType $entityType,
        ?string $entityId,
        ?OmnichannelMessagingAccount $account,
    ): ConversationThread {
        $query = ConversationThread::query()->where('status', '!=', ThreadStatus::Archived->value);

        $channel->isTelegram() ? $query->where('recipient_telegram_chat_id', $telegramChatId) : $query->where('recipient_phone_e164', $phoneE164);

        if ($entityType !== null && $entityId !== null) {
            $query->where('linked_entity_type', $entityType->value)->where('linked_entity_id', $entityId);
        }

        $thread = $query->orderByDesc('last_message_at')->first();

        if ($thread !== null) {
            $thread->fill(['contact_id' => $thread->contact_id ?? $contactId, 'account_id' => $account->id ?? $thread->account_id])->save();

            return $thread;
        }

        return ConversationThread::query()->create([
            'contact_id' => $contactId,
            'account_id' => $account?->id,
            'recipient_phone_e164' => $channel->isTelegram() ? null : $phoneE164,
            'recipient_telegram_chat_id' => $channel->isTelegram() ? $telegramChatId : null,
            'linked_entity_type' => $entityType?->value,
            'linked_entity_id' => $entityId,
            'preferred_channel' => $channel->value,
            'status' => ThreadStatus::Open->value,
            'unread_count' => 0,
        ]);
    }

    /**
     * An outbound message waits for the customer: the thread leaves "resolved" and is no longer "open" for the operators.
     */
    public function touchOutbound(ConversationThread $thread, ChannelType $channel, ?OmnichannelMessagingAccount $account): void
    {
        $thread->forceFill([
            'last_message_at' => now(),
            'preferred_channel' => $channel->value,
            'account_id' => $account->id ?? $thread->account_id,
            'status' => ThreadStatus::PendingCustomer->value,
        ])->save();
    }

    public function registerInbound(ConversationThread $thread, ?CarbonInterface $at = null): void
    {
        $thread->forceFill([
            'unread_count' => $thread->unread_count + 1,
            'last_message_at' => $at ?? now(),
            'last_inbound_at' => $at ?? now(),
            'status' => ThreadStatus::Open->value,
        ])->save();
    }

    public function assign(ConversationThread $thread, ?string $userId): ConversationThread
    {
        $thread->forceFill(['assigned_user_id' => $userId])->save();

        return $thread;
    }

    public function changeStatus(ConversationThread $thread, ThreadStatus $status): ConversationThread
    {
        $thread->forceFill(['status' => $status->value])->save();

        return $thread;
    }

    public function markRead(ConversationThread $thread): ConversationThread
    {
        $thread->forceFill(['unread_count' => 0])->save();

        return $thread;
    }
}
