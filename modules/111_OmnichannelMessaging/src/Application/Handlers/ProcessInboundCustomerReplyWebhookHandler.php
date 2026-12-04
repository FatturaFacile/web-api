<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\OmnichannelMessaging\Application\Commands\ProcessInboundCustomerReplyWebhookCommand;
use Modules\OmnichannelMessaging\Application\Services\ConsentService;
use Modules\OmnichannelMessaging\Application\Services\ContactPhoneMatcher;
use Modules\OmnichannelMessaging\Application\Services\DeliveryStatusUpdater;
use Modules\OmnichannelMessaging\Application\Services\FallbackEngine;
use Modules\OmnichannelMessaging\Application\Services\InteractiveActionRouter;
use Modules\OmnichannelMessaging\Application\Services\OutboundMessageQueuer;
use Modules\OmnichannelMessaging\Application\Services\ThreadService;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;
use Modules\OmnichannelMessaging\Domain\Telecom\TelecomStrategyResolver;
use Modules\OmnichannelMessaging\Events\OmnichannelMessageReceivedEvent;
use Modules\OmnichannelMessaging\Gateways\Dto\InboundEvent;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Applies a verified provider callback to the ERP: delivery receipts move the status of the outbound messages (and trigger the SMS fallback on a
 * failure), a text from the customer lands in the thread (a STOP keyword opts the number out), a button tap runs its action on the linked record.
 * Every new message is broadcast to the open inboxes. Must run inside the tenant context of the account.
 */
final class ProcessInboundCustomerReplyWebhookHandler
{
    public function __construct(
        private readonly TenantContext $tenant,
        private readonly E164PhoneNumberNormalizer $phones,
        private readonly TelecomStrategyResolver $strategies,
        private readonly ThreadService $threads,
        private readonly ConsentService $consents,
        private readonly ContactPhoneMatcher $contacts,
        private readonly DeliveryStatusUpdater $status,
        private readonly FallbackEngine $fallback,
        private readonly InteractiveActionRouter $router,
        private readonly OutboundMessageQueuer $queuer,
    ) {}

    /**
     * @return int number of events that changed something
     */
    public function handle(ProcessInboundCustomerReplyWebhookCommand $command): int
    {
        $account = OmnichannelMessagingAccount::query()->findOrFail($command->accountId);
        $handled = 0;

        foreach ($command->events as $event) {
            $changed = match ($event->kind) {
                InboundEvent::Status => $this->onStatus($account, $event),
                InboundEvent::Message => $this->onMessage($account, $event),
                InboundEvent::Button => $this->onButton($account, $event),
                default => false,
            };

            $handled += $changed ? 1 : 0;
        }

        return $handled;
    }

    private function onStatus(OmnichannelMessagingAccount $account, InboundEvent $event): bool
    {
        if ($event->externalMessageId === null || $event->status === null) {
            return false;
        }

        $log = MessageDeliveryLog::query()
            ->where('account_id', $account->id)
            ->where('external_message_id', $event->externalMessageId)
            ->where('direction', MessageDirection::Outbound->value)
            ->first();

        if ($log === null) {
            return false;
        }

        $at = $event->timestamp === null ? null : CarbonImmutable::createFromTimestamp($event->timestamp);
        $changed = $this->status->apply($log, $event->status, $at, $event->failureReason);

        if ($changed && $event->status === DeliveryStatus::Failed) {
            $this->fallback->evaluate($log->refresh());
        }

        return $changed;
    }

    private function onMessage(OmnichannelMessagingAccount $account, InboundEvent $event): bool
    {
        if ($this->isDuplicate($account, $event)) {
            return false;
        }

        [$phone, $chatId] = $this->identify($account, $event);

        if ($phone === null && $chatId === null) {
            return false;
        }

        $text = trim((string) $event->text);

        DB::transaction(function () use ($account, $event, $phone, $chatId, $text): void {
            $thread = $this->thread($account, $phone, $chatId);
            $log = $this->recordInbound($thread, $account, $event, $text, null);

            if ($this->isOptOut($account, $phone, $text)) {
                $this->consents->optOut($phone ?? 'tg:'.$chatId, $account->channel_type->family(), $text, 'inbound_keyword', $thread->contact_id);
                $this->queuer->recordSystemMessage($thread, __('omnichannel_messages.system.opted_out', ['keyword' => mb_strtoupper($text)]), ['action' => 'opted_out']);
            }

            $this->markReplied($thread);
            $this->broadcast($log, $thread);
        });

        return true;
    }

    private function onButton(OmnichannelMessagingAccount $account, InboundEvent $event): bool
    {
        if ($event->buttonId === null || $event->buttonId === '' || $this->isDuplicate($account, $event)) {
            return false;
        }

        [$phone, $chatId] = $this->identify($account, $event);

        if ($phone === null && $chatId === null) {
            return false;
        }

        DB::transaction(function () use ($account, $event, $phone, $chatId): void {
            $thread = $this->thread($account, $phone, $chatId);
            $payload = ['button_id' => $event->buttonId, 'button_title' => $event->text];
            $log = $this->recordInbound($thread, $account, $event, (string) ($event->text ?: $event->buttonId), $payload);

            $this->router->route((string) $event->buttonId, $thread->refresh(), $account);
            $this->markReplied($thread);
            $this->broadcast($log, $thread->refresh());
        });

        return true;
    }

    private function isDuplicate(OmnichannelMessagingAccount $account, InboundEvent $event): bool
    {
        return $event->externalMessageId !== null
            && MessageDeliveryLog::query()->where('account_id', $account->id)->where('external_message_id', $event->externalMessageId)->where('direction', MessageDirection::Inbound->value)->exists();
    }

    /**
     * @return array{0: string|null, 1: string|null} E.164 phone, Telegram chat id
     */
    private function identify(OmnichannelMessagingAccount $account, InboundEvent $event): array
    {
        if ($event->from === null || $event->from === '') {
            return [null, null];
        }

        if ($account->channel_type->isTelegram()) {
            return [null, $event->from];
        }

        $country = (string) ($this->tenant->getTenant()?->country ?: 'CH');
        $phone = $this->phones->normalize($event->from, $country) ?? $this->phones->normalize('+'.ltrim($event->from, '+'), $country);

        return [$phone, null];
    }

    private function thread(OmnichannelMessagingAccount $account, ?string $phone, ?string $chatId): ConversationThread
    {
        $contact = $phone === null ? null : $this->contacts->find($phone, (string) ($this->tenant->getTenant()?->country ?: 'CH'));

        return $this->threads->findOrCreate($account->channel_type, $phone, $chatId, $contact?->id, null, null, $account);
    }

    /**
     * @param  array<string, mixed>|null  $payload
     */
    private function recordInbound(ConversationThread $thread, OmnichannelMessagingAccount $account, InboundEvent $event, string $body, ?array $payload): MessageDeliveryLog
    {
        $at = $event->timestamp === null ? now() : CarbonImmutable::createFromTimestamp($event->timestamp);

        $log = MessageDeliveryLog::query()->create([
            'thread_id' => $thread->id,
            'account_id' => $account->id,
            'channel_type' => $account->channel_type->value,
            'direction' => MessageDirection::Inbound->value,
            'external_message_id' => $event->externalMessageId,
            'sender_identifier' => $thread->recipient_phone_e164 ?? $thread->recipient_telegram_chat_id,
            'recipient_identifier' => $account->waba_phone_number_id ?? $account->telegram_bot_username ?? $account->alphanumeric_sender_id,
            'message_body' => $body,
            'interactive_payload' => $payload,
            'delivery_status' => DeliveryStatus::Delivered->value,
            'queued_at' => $at,
            'sent_at' => $at,
            'delivered_at' => $at,
        ]);

        $this->threads->registerInbound($thread, $at);

        return $log;
    }

    private function isOptOut(OmnichannelMessagingAccount $account, ?string $phone, string $text): bool
    {
        $strategy = $this->strategies->resolve($phone, (string) $this->tenant->getTenant()?->country);

        return $strategy->isOptOutKeyword($text, $account->effectiveOptOutKeywords());
    }

    /**
     * The customer answered: the last outbound message of the thread becomes "replied".
     */
    private function markReplied(ConversationThread $thread): void
    {
        $last = MessageDeliveryLog::query()
            ->where('thread_id', $thread->id)
            ->where('direction', MessageDirection::Outbound->value)
            ->where('is_system', false)
            ->whereNotIn('delivery_status', [DeliveryStatus::Failed->value, DeliveryStatus::Queued->value])
            ->latest('created_at')
            ->first();

        if ($last !== null) {
            $this->status->apply($last, DeliveryStatus::Replied);
        }
    }

    private function broadcast(MessageDeliveryLog $log, ConversationThread $thread): void
    {
        event(OmnichannelMessageReceivedEvent::for($log, $thread->refresh()->unread_count));
    }
}
