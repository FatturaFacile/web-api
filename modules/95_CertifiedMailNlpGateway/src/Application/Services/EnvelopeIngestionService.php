<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\NlpEnhancer;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\SignatureVerifier;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\AttachmentKind;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Services\DaticertParser;
use Modules\CertifiedMailNlpGateway\Domain\Services\LegalActNlpAnalyzer;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\ParsedDaticert;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\SignatureVerification;
use Modules\CertifiedMailNlpGateway\Events\CertifiedMessageReceived;
use Modules\CertifiedMailNlpGateway\Infrastructure\Mime\AttachmentTextExtractor;
use Modules\CertifiedMailNlpGateway\Infrastructure\Mime\MimeEnvelopeParser;
use Modules\CertifiedMailNlpGateway\Infrastructure\Mime\ParsedEnvelope;
use Modules\CertifiedMailNlpGateway\Infrastructure\Storage\EnvelopeStore;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessageAttachment;
use Throwable;

/**
 * Turns a raw certified message into the ERP record: preserves the envelope files with their SHA-256, verifies the S/MIME signature, takes the attachments
 * apart, reads the act (NLP), matches the ERP records, records the legal delivery receipt, computes the peremptory deadlines from it and opens the tasks.
 * A receipt that answers an outbound message is attached to that message instead. A message already stored is skipped (same Message-ID in the account).
 */
final class EnvelopeIngestionService
{
    public const string CREATED = 'created';

    public const string DUPLICATE = 'duplicate';

    public const string RECEIPT = 'receipt';

    public const string ORPHAN_RECEIPT = 'orphan_receipt';

    public const string SKIPPED = 'skipped';

    public function __construct(
        private readonly MimeEnvelopeParser $parser,
        private readonly DaticertParser $daticerts,
        private readonly SignatureVerifier $verifier,
        private readonly LegalActNlpAnalyzer $analyzer,
        private readonly NlpEnhancer $enhancer,
        private readonly AttachmentTextExtractor $extractor,
        private readonly EnvelopeStore $store,
        private readonly EntityMatcher $matcher,
        private readonly DeadlineService $deadlines,
        private readonly ReceiptService $receipts,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{outcome: string, message: ?CertifiedMessage}
     */
    public function ingest(CertifiedMailAccount $account, FetchedMessage $fetched): array
    {
        if ($fetched->raw === '') {
            return $this->platformReceipts($account, $fetched);
        }

        if (strlen($fetched->raw) > (int) config('certified_mail.max_message_bytes', 60 * 1024 * 1024)) {
            return ['outcome' => self::SKIPPED, 'message' => null];
        }

        $envelope = $this->parser->parse($fetched->raw);
        $daticert = $envelope->daticertXml === null ? null : $this->daticerts->parse($envelope->daticertXml);

        if ($this->isReceiptOfSentMessage($envelope, $daticert)) {
            return $this->pecReceipt($account, $fetched, $envelope, $daticert);
        }

        $messageId = $envelope->messageId ?? ('sha256-'.hash('sha256', $fetched->raw));

        if (CertifiedMessage::query()->where('certified_mail_account_id', $account->getKey())->where('message_id', $messageId)->exists()) {
            return ['outcome' => self::DUPLICATE, 'message' => null];
        }

        $message = $this->store($account, $fetched, $envelope, $daticert, $messageId);

        $this->platformReceipts($account, $fetched, $message);
        CertifiedMessageReceived::dispatch($message);

        return ['outcome' => self::CREATED, 'message' => $message];
    }

    private function isReceiptOfSentMessage(ParsedEnvelope $envelope, ?ParsedDaticert $daticert): bool
    {
        if ($daticert === null) {
            return $envelope->receiptHeader !== null && $envelope->receiptHeader !== '';
        }

        return $daticert->type !== 'posta-certificata' && ReceiptType::fromDaticert($daticert->type) !== null;
    }

    /**
     * A PEC receipt (acceptance, delivery, ...) is attached to the outbound message it refers to.
     *
     * @return array{outcome: string, message: ?CertifiedMessage}
     */
    private function pecReceipt(CertifiedMailAccount $account, FetchedMessage $fetched, ParsedEnvelope $envelope, ?ParsedDaticert $daticert): array
    {
        $reference = $envelope->referencedMessageId ?? ($daticert?->messageId !== null ? trim($daticert->messageId, '<> ') : null);
        $type = $daticert !== null ? ReceiptType::fromDaticert($daticert->type, $daticert->error) : ReceiptType::tryFrom(str_replace('-', '_', (string) $envelope->receiptHeader));
        $target = $reference === null ? null : CertifiedMessage::query()->where('certified_mail_account_id', $account->getKey())->where('direction', Direction::Outbound->value)
            ->where(static function ($query) use ($reference): void {
                $query->where('message_id', $reference)->orWhere('thread_id', $reference);
            })->first();

        if ($target === null || $type === null) {
            return ['outcome' => self::ORPHAN_RECEIPT, 'message' => null];
        }

        $issuedAt = $daticert === null ? $envelope->date : ($daticert->issuedAt ?? $envelope->date);
        $signature = $envelope->signed ? $this->verifier->verifyMessage($fetched->raw, $issuedAt) : SignatureVerification::missing(now()->toIso8601String());
        $stored = $this->store->put((string) $target->tenant_id, (string) $target->getKey(), 'receipt-'.$type->value.'-'.substr(hash('sha256', $fetched->raw), 0, 12).'.eml', $fetched->raw);
        $attributes = $daticert !== null ? ($this->receipts->fromDaticert($daticert)['attributes'] ?? []) : [];

        $this->receipts->record($target, $type, $issuedAt, $signature, $attributes + ['receipt_message_id' => $envelope->messageId, 'raw_path' => $stored['path'], 'raw_sha256' => $stored['sha256']]);

        return ['outcome' => self::RECEIPT, 'message' => $target];
    }

    /**
     * Receipts the Swiss platforms report next to a message (or alone, for an outbound message): attached to the message they refer to.
     *
     * @return array{outcome: string, message: ?CertifiedMessage}
     */
    private function platformReceipts(CertifiedMailAccount $account, FetchedMessage $fetched, ?CertifiedMessage $own = null): array
    {
        $attached = null;

        foreach ($fetched->receipts as $item) {
            $type = ReceiptType::tryFrom($item['type']);
            $target = $own;

            if ($type === null) {
                continue;
            }

            if ($target === null && $item['reference'] !== null) {
                $target = CertifiedMessage::query()->where('certified_mail_account_id', $account->getKey())->where(static function ($query) use ($item): void {
                    $query->where('message_id', $item['reference'])->orWhere('thread_id', $item['reference']);
                })->first();
            }

            if ($target === null) {
                continue;
            }

            $this->receipts->record($target, $type, $this->date($item['issued_at']), null, ['proof_token' => $item['token'], 'issuer' => $account->provider_type->value]);
            $attached = $target;
        }

        return ['outcome' => $own !== null ? self::CREATED : ($attached !== null ? self::RECEIPT : self::ORPHAN_RECEIPT), 'message' => $own ?? $attached];
    }

    private function store(CertifiedMailAccount $account, FetchedMessage $fetched, ParsedEnvelope $envelope, ?ParsedDaticert $daticert, string $messageId): CertifiedMessage
    {
        $tenantId = (string) $this->tenantContext->getTenantId();
        $id = (string) Str::uuid7();
        $deliveredAt = ($daticert === null ? null : $daticert->issuedAt) ?? $envelope->date ?? new DateTimeImmutable;
        $signature = $envelope->signed ? $this->verifier->verifyMessage($fetched->raw, $deliveredAt) : SignatureVerification::missing(now()->toIso8601String());

        // Files first: a failed database write leaves only unreferenced files under the folder of a message that does not exist.
        $eml = $this->store->put($tenantId, $id, 'message.eml', $fetched->raw);
        $postacert = $envelope->postacert === null ? null : $this->store->put($tenantId, $id, 'postacert.eml', $envelope->postacert);
        $daticertFile = $envelope->daticertXml === null ? null : $this->store->put($tenantId, $id, 'daticert.xml', $envelope->daticertXml);
        $signatureFile = $envelope->signature === null ? null : $this->store->put($tenantId, $id, 'smime.p7s', $envelope->signature);

        $files = [];
        $texts = [];

        foreach ($envelope->attachments as $attachment) {
            $stored = $this->store->put($tenantId, $id, Str::uuid7().'-'.$attachment['name'], $attachment['content']);
            $text = $this->extractor->extract($attachment['name'], $attachment['mime'], $attachment['content']);
            $texts[] = (string) $text;
            $files[] = [
                'name' => $attachment['name'], 'mime' => $attachment['mime'], 'stored' => $stored, 'text' => $text,
                'kind' => $attachment['inline'] ? AttachmentKind::Inline : AttachmentKind::Attachment,
            ];
        }

        $analysis = $this->enhancer->enhance(
            $this->analyzer->analyze(mb_substr(trim($envelope->bodyText."\n".implode("\n", $texts)), 0, 400000), $envelope->subject, $account->provider_type->jurisdiction()),
            $envelope->bodyText,
        );
        $sender = ($daticert === null ? null : $daticert->sender) ?? $envelope->from;
        $recipients = $daticert !== null && $daticert->recipients !== [] ? $daticert->recipients : $envelope->to;
        $links = $this->matcher->match($analysis, array_merge([(string) $sender], $recipients));
        $assigned = $account->default_assignee_user_id;

        $message = DB::transaction(function () use ($account, $fetched, $envelope, $daticert, $messageId, $tenantId, $id, $deliveredAt, $signature, $eml, $postacert, $daticertFile, $signatureFile, $files, $analysis, $sender, $recipients, $links, $assigned): CertifiedMessage {
            $message = new CertifiedMessage([
                'id' => $id,
                'tenant_id' => $tenantId,
                'certified_mail_account_id' => $account->getKey(),
                'message_id' => $messageId,
                'pec_message_id' => $daticert?->identifier,
                'thread_id' => trim((string) ($envelope->innerHeaders['message-id'] ?? $envelope->headers['in-reply-to'] ?? $messageId), " \t<>"),
                'direction' => Direction::Inbound,
                'provider_type' => $account->provider_type,
                'subject' => $envelope->subject,
                'from_address' => $sender,
                'to_addresses' => $recipients,
                'sent_at' => $this->stored($this->date($envelope->innerHeaders['date'] ?? null)),
                'received_at' => $this->stored($deliveredAt),
                'headers' => $envelope->headers,
                'body_text' => $envelope->bodyText,
                'imap_uid' => $fetched->uid,
                'eml_path' => $eml['path'], 'eml_sha256' => $eml['sha256'],
                'postacert_path' => $postacert['path'] ?? null, 'postacert_sha256' => $postacert['sha256'] ?? null,
                'daticert_path' => $daticertFile['path'] ?? null, 'daticert_sha256' => $daticertFile['sha256'] ?? null,
                'daticert' => $daticert?->toArray(),
                'signature_path' => $signatureFile['path'] ?? null, 'signature_sha256' => $signatureFile['sha256'] ?? null,
                'signature_status' => $signature->status,
                'signature_details' => $signature->toArray(),
                'language' => $analysis->language,
                'act_category' => $analysis->category,
                'confidence' => $analysis->confidence,
                'issuing_authority' => $analysis->authority,
                'tax_id' => $analysis->taxId,
                'case_reference' => $analysis->caseReference,
                'amount' => $analysis->amount,
                'currency' => $analysis->currency,
                'summary' => $analysis->summary,
                'analysis' => $analysis->toArray(),
                'link_method' => array_filter($links) === [] ? null : 'auto',
                'triage_status' => $assigned !== null ? TriageStatus::Assigned : TriageStatus::Unassigned,
                'assigned_user_id' => $assigned,
                'assigned_role' => $account->default_assignee_role,
                'preservation_state' => $account->auto_archive ? PreservationState::Pending : PreservationState::None,
            ] + $links);
            $message->save();

            foreach ($files as $file) {
                (new CertifiedMessageAttachment([
                    'tenant_id' => $tenantId, 'certified_message_id' => $id, 'file_name' => $file['name'], 'mime_type' => $file['mime'], 'size_bytes' => $file['stored']['size'],
                    'sha256' => $file['stored']['sha256'], 'storage_path' => $file['stored']['path'], 'extracted_text' => $file['text'], 'kind' => $file['kind'],
                ]))->save();
            }

            $this->recordDelivery($message, $daticert, $signature, $deliveredAt);

            if ($analysis->category !== ActCategory::OrdinaryCertifiedComm) {
                $this->deadlines->createFromClauses($message, $analysis->clauses, $deliveredAt);
            }

            return $message->refresh();
        });

        return $message;
    }

    /**
     * The inbound message is the legal notification: PEC delivery (avvenuta consegna) or the delivery proof of the Swiss platform, dated by the provider.
     */
    private function recordDelivery(CertifiedMessage $message, ?ParsedDaticert $daticert, SignatureVerification $signature, DateTimeImmutable $deliveredAt): void
    {
        $swiss = $message->provider_type->isSwissPlatform();

        $this->receipts->record(
            $message,
            $swiss ? ReceiptType::DeliveryReceipt : ReceiptType::AvvenutaConsegna,
            $deliveredAt,
            $signature->status === SignatureStatus::MissingSignature ? null : $signature,
            ['identifier' => $daticert?->identifier, 'issuer' => $daticert?->issuer, 'daticert' => $daticert?->toArray(), 'receipt_message_id' => $message->message_id],
        );
    }

    /**
     * Instants are stored in the application time zone: a datetime value is written as its wall clock.
     */
    private function stored(?DateTimeImmutable $moment): ?Carbon
    {
        return $moment === null ? null : Carbon::instance($moment)->setTimezone((string) config('app.timezone', 'UTC'));
    }

    private function date(?string $value): ?DateTimeImmutable
    {
        if ($value === null || trim($value) === '') {
            return null;
        }

        try {
            return new DateTimeImmutable($value);
        } catch (Throwable) {
            return null;
        }
    }
}
