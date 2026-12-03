<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Handlers;

use App\Models\Contact;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\OmnichannelMessaging\Application\Commands\DispatchOmnichannelTemplateMessageCommand;
use Modules\OmnichannelMessaging\Application\Services\ComplianceChecker;
use Modules\OmnichannelMessaging\Application\Services\DocumentAttachmentService;
use Modules\OmnichannelMessaging\Application\Services\FallbackEngine;
use Modules\OmnichannelMessaging\Application\Services\LinkedEntityResolver;
use Modules\OmnichannelMessaging\Application\Services\PaymentLinkProvider;
use Modules\OmnichannelMessaging\Application\Services\TemplateRenderer;
use Modules\OmnichannelMessaging\Application\Services\ThreadService;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\HeaderMediaType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;
use Modules\OmnichannelMessaging\Gateways\WhatsAppCloudApiGateway;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Queues a template message: checks the template and the telecom and privacy rules of the destination, renders the body from the ERP record, renders
 * the PDF and the payment link when asked (outside the transaction), opens or reuses the conversation thread, stores the message as queued and hands it
 * to the queue, together with the delayed check of the cascade fallback.
 */
final class DispatchOmnichannelTemplateMessageHandler
{
    public function __construct(
        private readonly LinkedEntityResolver $entities,
        private readonly ComplianceChecker $compliance,
        private readonly TemplateRenderer $renderer,
        private readonly DocumentAttachmentService $attachments,
        private readonly PaymentLinkProvider $paymentLinks,
        private readonly ThreadService $threads,
        private readonly FallbackEngine $fallback,
    ) {}

    public function handle(DispatchOmnichannelTemplateMessageCommand $command): MessageDeliveryLog
    {
        $template = ApprovedMessageTemplate::query()->find($command->templateId)
            ?? throw ValidationException::withMessages(['template_id' => __('omnichannel_errors.template_not_found')]);

        if (! $template->isUsable()) {
            throw ValidationException::withMessages(['template_id' => __('omnichannel_errors.template_not_approved')]);
        }

        $account = $this->account($template, $command->accountId);
        $entity = $this->entities->resolve($command->entityType, $command->entityId);
        [$phone, $chatId] = $this->recipient($account, $entity, $command->recipientPhone);

        $report = $this->compliance->check($account, $phone, $template->category, true, $this->compliance->consentKey($phone, $chatId));
        $this->compliance->assertAllowed($report);

        $paymentLink = null;

        if ($command->includePaymentLink) {
            $paymentLink = $this->paymentLinks->linkFor($entity)
                ?? throw ValidationException::withMessages(['include_payment_link' => __('omnichannel_errors.payment_link_unavailable')]);
        }

        $values = $this->renderer->resolveValues($template, $entity, $command->variables, $paymentLink);

        if ($this->renderer->missing($template, $values) !== []) {
            throw ValidationException::withMessages(['variables' => __('omnichannel_errors.variables_missing')]);
        }

        $body = $this->renderer->render($template->body_text, $values);

        if ($paymentLink !== null && ! str_contains($body, $paymentLink)) {
            $body .= "\n".$paymentLink;
        }

        $attachment = $command->attachPdf || $template->header_media_type === HeaderMediaType::DocumentPdf ? $this->attachments->store($entity) : null;

        $log = DB::transaction(function () use ($command, $template, $account, $entity, $phone, $chatId, $body, $values, $paymentLink, $attachment): MessageDeliveryLog {
            $thread = $this->threads->findOrCreate($account->channel_type, $phone, $chatId, $entity->contact?->id, $command->entityType, $command->entityId, $account);

            $log = $this->createLog($thread, $template, $account, $body, $values, $paymentLink, $attachment, $command->userId, $phone ?? $chatId);
            $this->threads->touchOutbound($thread, $account->channel_type, $account);

            return $log;
        });

        SendOmnichannelMessageJob::dispatch((string) $log->tenant_id, $log->id);
        $this->fallback->schedule($log, $account);

        return $log->load(['thread', 'account']);
    }

    private function account(ApprovedMessageTemplate $template, ?string $accountId): OmnichannelMessagingAccount
    {
        $account = $accountId === null || $accountId === $template->account_id
            ? $template->account
            : OmnichannelMessagingAccount::query()->find($accountId);

        if ($account === null || ! $account->is_active) {
            throw ValidationException::withMessages(['account_id' => __('omnichannel_errors.account_inactive')]);
        }

        if ($account->channel_type !== $template->account?->channel_type) {
            throw ValidationException::withMessages(['account_id' => __('omnichannel_errors.account_channel_mismatch')]);
        }

        return $account;
    }

    /**
     * @return array{0: string|null, 1: string|null} E.164 phone, Telegram chat id
     */
    private function recipient(OmnichannelMessagingAccount $account, ResolvedEntity $entity, ?string $typedPhone): array
    {
        if ($account->channel_type->isTelegram()) {
            $contactId = $entity->contact instanceof Contact ? $entity->contact->id : null;
            $thread = $contactId === null ? null : ConversationThread::query()->where('contact_id', $contactId)->whereNotNull('recipient_telegram_chat_id')->latest('last_message_at')->first();

            if ($thread === null) {
                throw ValidationException::withMessages(['recipient_phone' => __('omnichannel_errors.telegram_chat_unknown')]);
            }

            return [null, $thread->recipient_telegram_chat_id];
        }

        $phone = $this->compliance->normalizePhone($typedPhone ?? $entity->phone);

        if ($phone === null) {
            throw ValidationException::withMessages(['recipient_phone' => __('omnichannel_errors.recipient_phone_invalid')]);
        }

        return [$phone, null];
    }

    /**
     * @param  array<int, string>  $values
     * @param  array{path: string, type: string, filename: string}|null  $attachment
     */
    private function createLog(
        ConversationThread $thread,
        ApprovedMessageTemplate $template,
        OmnichannelMessagingAccount $account,
        string $body,
        array $values,
        ?string $paymentLink,
        ?array $attachment,
        ?string $userId,
        ?string $recipient,
    ): MessageDeliveryLog {
        return MessageDeliveryLog::query()->create([
            'thread_id' => $thread->id,
            'account_id' => $account->id,
            'template_id' => $template->id,
            'channel_type' => $account->channel_type->value,
            'direction' => MessageDirection::Outbound->value,
            'recipient_identifier' => $recipient,
            'message_body' => $body,
            'attachment_document_type' => $attachment['type'] ?? null,
            'attachment_storage_path' => $attachment['path'] ?? null,
            'payment_link_url' => $paymentLink,
            'category' => $template->category->value,
            'interactive_payload' => [
                'template_code' => $template->template_code,
                'external_template_name' => $template->external_template_name ?? $template->template_code,
                'language' => WhatsAppCloudApiGateway::languageOf($template->locale_code),
                'template_parameters' => $this->renderer->parameters($template, $values),
                'buttons' => $template->interactive_buttons ?? [],
            ],
            'delivery_status' => DeliveryStatus::Queued->value,
            'queued_at' => now(),
            'created_by' => $userId,
        ]);
    }
}
