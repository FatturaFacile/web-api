<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Handlers;

use Illuminate\Validation\ValidationException;
use Modules\OmnichannelMessaging\Application\Commands\SendOmnichannelFreeformReplyCommand;
use Modules\OmnichannelMessaging\Application\Services\ComplianceChecker;
use Modules\OmnichannelMessaging\Application\Services\OutboundMessageQueuer;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Queues a free-form reply of an operator. WhatsApp only accepts free text inside the 24 hour window that opens with every message of the customer;
 * outside it an approved template is required.
 */
final class SendOmnichannelFreeformReplyHandler
{
    public function __construct(private readonly ComplianceChecker $compliance, private readonly OutboundMessageQueuer $queuer) {}

    public function handle(SendOmnichannelFreeformReplyCommand $command): MessageDeliveryLog
    {
        $thread = ConversationThread::query()->with('account')->findOrFail($command->threadId);
        $account = $thread->account;

        if ($account === null || ! $account->is_active) {
            throw ValidationException::withMessages(['thread' => __('omnichannel_errors.account_inactive')]);
        }

        if ($account->channel_type->isWhatsApp()) {
            $window = (int) config('omnichannel.whatsapp.session_window_hours', 24);

            if ($thread->last_inbound_at === null || $thread->last_inbound_at->lt(now()->subHours($window))) {
                throw ValidationException::withMessages(['body' => __('omnichannel_errors.whatsapp_window_closed', ['hours' => $window])]);
            }
        }

        $phone = $account->channel_type->isTelegram() ? null : $thread->recipient_phone_e164;
        $key = $this->compliance->consentKey($thread->recipient_phone_e164, $thread->recipient_telegram_chat_id);
        $this->compliance->assertAllowed($this->compliance->check($account, $phone, MessageCategory::Utility, true, $key), 'body');

        return $this->queuer->queueFreeform($thread, $account, $command->body, MessageCategory::Utility, $command->userId)->load(['thread', 'account']);
    }
}
