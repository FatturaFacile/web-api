<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\AttachmentKind;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Infrastructure\Storage\EnvelopeStore;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessageAttachment;

/**
 * Sends a certified reply through the account the act came in on (PEC / REM, IncaMail or PrivaSphere), optionally from a pre-approved template. The sent message
 * is kept as an outbound message: the acceptance and delivery receipts that come back are attached to it by the ingestion. The original act moves to `replied`.
 */
final class ReplyService
{
    public function __construct(
        private readonly ConnectorRegistry $connectors,
        private readonly EnvelopeStore $store,
        private readonly WorkflowService $workflow,
    ) {}

    /**
     * @param  list<string>  $to  recipients; the sender of the act when empty
     * @param  list<UploadedFile>  $files
     *
     * @throws CertifiedMailException when the account cannot send or the connector fails
     */
    public function reply(string $messageId, ?string $userId, string $subject, string $body, array $to, array $files): CertifiedMessage
    {
        $original = $this->workflow->find($messageId);
        $account = $original->account;

        if ($account === null || ! $account->is_active) {
            throw CertifiedMailException::invalid('account_inactive');
        }

        $recipients = array_values(array_unique(array_map('strtolower', $to !== [] ? $to : array_filter([(string) $original->from_address]))));

        if ($recipients === []) {
            throw CertifiedMailException::invalid('reply_no_recipient');
        }

        $attachments = array_map(static fn (UploadedFile $file): array => [
            'name' => $file->getClientOriginalName(),
            'mime' => $file->getMimeType() ?: 'application/octet-stream',
            'content' => (string) file_get_contents($file->getRealPath()),
        ], $files);

        $domain = Str::after($account->address, '@');
        $outbound = new OutboundMessage($account->address, $recipients, $subject, $body, $attachments, Str::uuid7()->toString().'@'.($domain !== '' ? $domain : 'fatturafacile.local'), $original->thread_id ?? $original->message_id);

        // The channel call comes first and outside any transaction: nothing is stored for a message that was not handed over.
        $sent = $this->connectors->for($account->provider_type)->send($account, $outbound);

        $id = (string) Str::uuid7();
        $tenantId = (string) $original->tenant_id;
        $eml = $this->store->put($tenantId, $id, 'message.eml', $sent->raw);
        $stored = array_map(fn (array $file): array => $file + ['stored' => $this->store->put($tenantId, $id, Str::uuid7().'-'.$file['name'], $file['content'])], $attachments);

        $message = DB::transaction(function () use ($original, $account, $userId, $subject, $body, $recipients, $sent, $id, $tenantId, $eml, $stored): CertifiedMessage {
            $message = new CertifiedMessage([
                'id' => $id,
                'tenant_id' => $tenantId,
                'certified_mail_account_id' => $account->getKey(),
                'message_id' => $sent->messageId,
                'thread_id' => $sent->messageId,
                'direction' => Direction::Outbound,
                'provider_type' => $account->provider_type,
                'subject' => $subject,
                'from_address' => $account->address,
                'to_addresses' => $recipients,
                'sent_at' => now(),
                'received_at' => now(),
                'body_text' => $body,
                'eml_path' => $eml['path'],
                'eml_sha256' => $eml['sha256'],
                'signature_status' => SignatureStatus::MissingSignature,
                'act_category' => ActCategory::OrdinaryCertifiedComm,
                'language' => $original->language,
                'case_reference' => $original->case_reference,
                'issuing_authority' => $original->issuing_authority,
                'analysis' => ['reply_to' => (string) $original->getKey(), 'provider_reference' => $sent->providerReference],
                'customer_id' => $original->customer_id,
                'supplier_id' => $original->supplier_id,
                'employee_id' => $original->employee_id,
                'legal_case_id' => $original->legal_case_id,
                'project_id' => $original->project_id,
                'link_method' => $original->link_method,
                'triage_status' => TriageStatus::Archived,
                'assigned_user_id' => $userId,
                'preservation_state' => $account->auto_archive ? PreservationState::Pending : PreservationState::None,
            ]);
            $message->save();

            foreach ($stored as $file) {
                (new CertifiedMessageAttachment([
                    'tenant_id' => $tenantId, 'certified_message_id' => $id, 'file_name' => $file['name'], 'mime_type' => $file['mime'], 'size_bytes' => $file['stored']['size'],
                    'sha256' => $file['stored']['sha256'], 'storage_path' => $file['stored']['path'], 'kind' => AttachmentKind::Attachment,
                ]))->save();
            }

            if ($original->triage_status->isOpen()) {
                $original->forceFill(['triage_status' => TriageStatus::Replied])->save();
            }

            return $message->refresh();
        });

        // Answering an act is taking charge of it: the escalation stops.
        if ($userId !== null) {
            $this->workflow->acknowledge((string) $original->getKey(), $userId);
        }

        return $message;
    }
}
