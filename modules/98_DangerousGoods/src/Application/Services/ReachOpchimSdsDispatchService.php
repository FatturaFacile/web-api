<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Domain\Enums\DeliveryStatus;
use Modules\DangerousGoods\Domain\Enums\DispatchChannel;
use Modules\DangerousGoods\Domain\Enums\SdsStatus;
use Modules\DangerousGoods\Domain\Enums\SdsTrigger;
use Modules\DangerousGoods\Jobs\DispatchCustomerSdsJob;
use Modules\DangerousGoods\Mail\SdsDeliveryMail;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;
use Modules\DangerousGoods\Models\SdsDocumentRevision;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Invoicing\Models\SalesDeliveryNoteItem;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use RuntimeException;
use Throwable;

/**
 * Lifecycle of the safety data sheets towards the customers (REACH art. 31, OPChim art. 53-55), with the evidentiary ledger:
 *  - first supply: a delivery note or an invoice with a dangerous product sends the active sheet of the customer's language when the customer never got it;
 *  - revision published: the new active revision goes to every B2B customer that bought the product in the last twelve months;
 *  - manual resend, always allowed.
 * Every dispatch writes an immutable ledger row (customer_sds_deliveries) with the SHA-256 of the file, before the mail leaves.
 */
final class ReachOpchimSdsDispatchService
{
    /** Fallback order of the language of the sheet when the customer's language has no active revision. */
    private const array LANGUAGE_FALLBACK = ['en', 'it', 'de', 'fr'];

    private const array COUNTRY_LANGUAGE = ['IT' => 'it', 'DE' => 'de', 'AT' => 'de', 'CH' => 'de', 'LI' => 'de', 'FR' => 'fr', 'LU' => 'fr', 'MC' => 'fr'];

    public function __construct(
        private readonly AdrDictionary $dictionary,
        private readonly SdsAudienceResolver $audience,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return list<array{product_id: string, status: string, delivery_id: string|null}>
     */
    public function dispatchForDeliveryNote(string $deliveryNoteId): array
    {
        $note = SalesDeliveryNote::query()->find($deliveryNoteId);

        if ($note === null || $note->contact_id === null) {
            return [];
        }

        $productIds = SalesDeliveryNoteItem::query()->where('delivery_note_id', $note->id)->whereNotNull('product_id')->pluck('product_id')->map(static fn (mixed $id): string => (string) $id)->unique()->all();

        return $this->forDocument((string) $note->contact_id, $productIds, SdsTrigger::FirstSupplyDdt, 'ddt', (string) $note->id);
    }

    /**
     * @return list<array{product_id: string, status: string, delivery_id: string|null}>
     */
    public function dispatchForInvoice(string $invoiceId): array
    {
        $invoice = SalesInvoice::query()->find($invoiceId);

        if ($invoice === null || $invoice->contact_id === null) {
            return [];
        }

        $productIds = SalesInvoiceItem::query()->where('invoice_id', $invoice->id)->whereNotNull('product_id')->pluck('product_id')->map(static fn (mixed $id): string => (string) $id)->unique()->all();

        return $this->forDocument((string) $invoice->contact_id, $productIds, SdsTrigger::FirstSupplyInvoice, 'invoice', (string) $invoice->id);
    }

    /**
     * The customers a revision reaches once it is active: the buyers of the last twelve months whose language resolves to this revision and that do not
     * hold it already.
     *
     * @return list<string> customer ids
     */
    public function audienceOf(SdsDocumentRevision $revision): array
    {
        $reached = [];

        foreach ($this->audience->customersWhoBought($revision->product_id) as $customerId) {
            $customer = Contact::query()->find($customerId);

            if ($customer === null || $this->resolveRevision($customer, $revision->product_id, $revision)?->id !== $revision->id) {
                continue;
            }

            if (! $this->alreadyDelivered($customerId, $revision->product_id, (string) $revision->id)) {
                $reached[] = $customerId;
            }
        }

        return $reached;
    }

    /**
     * Sends a freshly activated revision to its audience (trigger revision_update_12m).
     *
     * @return array{dispatched: int, skipped: int}
     */
    public function redispatchRevision(SdsDocumentRevision $revision): array
    {
        $dispatched = 0;
        $skipped = 0;

        foreach ($this->audienceOf($revision) as $customerId) {
            $result = $this->deliver($customerId, $revision->product_id, SdsTrigger::RevisionUpdate12m, null, null, null, false, (string) $revision->id);

            if (in_array($result['status'], ['queued', 'failed'], true)) {
                $dispatched++;
            } else {
                $skipped++;
            }
        }

        return ['dispatched' => $dispatched, 'skipped' => $skipped];
    }

    /**
     * Manual resend: always allowed, to the language and the revision asked for (the active one of the customer's language by default).
     *
     * @return array{status: string, delivery_id: string|null}
     */
    public function manualSend(string $customerId, string $productId, ?string $userId, ?string $revisionId = null, ?string $language = null): array
    {
        $result = $this->deliver($customerId, $productId, SdsTrigger::ManualResend, null, null, $userId, true, $revisionId, $language);

        if ($result['status'] === 'no_active_revision') {
            throw DangerousGoodsException::because('SDS_NO_ACTIVE_REVISION');
        }

        if ($result['status'] === 'customer_not_found') {
            throw DangerousGoodsException::because('CUSTOMER_NOT_FOUND', [], 404);
        }

        return $result;
    }

    /**
     * The active revision a customer gets: the sheet of the customer's language, else English, Italian, German, French. $assume replaces the active
     * revision of its language (used to preview the audience of a revision that is not active yet).
     */
    public function resolveRevision(Contact $customer, string $productId, ?SdsDocumentRevision $assume = null, ?string $language = null): ?SdsDocumentRevision
    {
        $byLanguage = SdsDocumentRevision::query()->where('product_id', $productId)->where('status', SdsStatus::Active->value)->get()->keyBy('language');

        if ($assume !== null) {
            $byLanguage->put($assume->language, $assume);
        }

        $wanted = $language ?? $this->customerLanguage($customer);

        foreach (array_unique([$wanted, ...self::LANGUAGE_FALLBACK]) as $candidate) {
            if ($byLanguage->has($candidate)) {
                if ($candidate !== $wanted) {
                    Log::warning('SDS dispatched in a fallback language.', ['customer_id' => $customer->id, 'product_id' => $productId, 'wanted' => $wanted, 'used' => $candidate]);
                }

                return $byLanguage->get($candidate);
            }
        }

        return null;
    }

    /** Preferred document language of the customer, else the language of its country, else English. */
    public function customerLanguage(Contact $customer): string
    {
        $preferred = strtolower(substr((string) ($customer->document_language ?? ''), 0, 2));

        if (in_array($preferred, (array) config('dangerous_goods.languages', []), true)) {
            return $preferred;
        }

        return self::COUNTRY_LANGUAGE[strtoupper((string) $customer->country)] ?? 'en';
    }

    /**
     * Writes the ledger row and queues the mail.
     *
     * @return array{status: string, delivery_id: string|null}
     */
    public function deliver(
        string $customerId,
        string $productId,
        SdsTrigger $trigger,
        ?string $sourceType,
        ?string $sourceId,
        ?string $userId = null,
        bool $force = false,
        ?string $revisionId = null,
        ?string $language = null,
    ): array {
        $customer = Contact::query()->find($customerId);

        if ($customer === null) {
            return ['status' => 'customer_not_found', 'delivery_id' => null];
        }

        $revision = $revisionId !== null
            ? SdsDocumentRevision::query()->where('product_id', $productId)->find($revisionId)
            : $this->resolveRevision($customer, $productId, null, $language);

        if ($revision === null) {
            Log::warning('No active safety data sheet to send.', ['customer_id' => $customerId, 'product_id' => $productId, 'trigger' => $trigger->value]);

            return ['status' => 'no_active_revision', 'delivery_id' => null];
        }

        if (! $force && $this->alreadyDelivered($customerId, $productId, (string) $revision->id)) {
            return ['status' => 'already_delivered', 'delivery_id' => null];
        }

        [$channel, $email, $pec] = $this->recipient($customer);
        $recipient = $channel === DispatchChannel::Pec ? $pec : $email;

        $delivery = CustomerSdsDelivery::query()->create([
            'customer_id' => $customerId,
            'product_id' => $productId,
            'sds_document_revision_id' => $revision->id,
            'trigger_type' => $trigger,
            'source_document_type' => $sourceType,
            'source_document_id' => $sourceId,
            'recipient_email' => $email,
            'recipient_pec' => $pec,
            'dispatch_channel' => $channel,
            'language_sent' => $revision->language,
            'sds_sha256_snapshot' => $revision->file_hash_sha256,
            'delivery_status' => $recipient === null ? DeliveryStatus::Failed : DeliveryStatus::Queued,
            'error_message' => $recipient === null ? 'NO_RECIPIENT' : null,
            'created_by' => $userId,
        ]);

        if ($recipient !== null) {
            DispatchCustomerSdsJob::dispatch((string) $delivery->id, (string) $this->tenantContext->getTenantId())->onQueue(config('dangerous_goods.sds.queue'));
        }

        return ['status' => $recipient === null ? 'failed' : 'queued', 'delivery_id' => (string) $delivery->id];
    }

    /**
     * Sends the mail of a queued ledger row: the stored file is checked against the fingerprint of the revision before it leaves.
     */
    public function send(CustomerSdsDelivery $delivery): void
    {
        if ($delivery->delivery_status !== DeliveryStatus::Queued) {
            return;
        }

        $revision = SdsDocumentRevision::query()->find($delivery->sds_document_revision_id);
        $product = Product::query()->find($delivery->product_id);
        $to = $delivery->dispatch_channel === DispatchChannel::Pec ? $delivery->recipient_pec : $delivery->recipient_email;

        try {
            if ($revision === null || $to === null) {
                throw new RuntimeException('SDS_REVISION_OR_RECIPIENT_MISSING');
            }

            $disk = Storage::disk($revision->disk);

            if (! $disk->exists($revision->file_path)) {
                throw new RuntimeException('SDS_FILE_MISSING');
            }

            $content = (string) $disk->get($revision->file_path);

            if (! hash_equals($revision->file_hash_sha256, hash('sha256', $content))) {
                throw new RuntimeException('SDS_INTEGRITY_MISMATCH');
            }

            $language = $delivery->language_sent;
            $sent = Mail::to($to)->send(new SdsDeliveryMail(
                subjectLine: $this->dictionary->text($language, 'ADR.MAIL.SUBJECT', ['product' => (string) $product?->name, 'version' => $revision->version_number]),
                bodyText: $this->dictionary->text($language, 'ADR.MAIL.BODY', ['product' => (string) $product?->name, 'version' => $revision->version_number, 'date' => $revision->revision_date->toDateString()]),
                fileName: $revision->file_name,
                content: $content,
            ));

            $delivery->forceFill([
                'delivery_status' => DeliveryStatus::Sent,
                'sent_at' => now(),
                'provider_message_id' => $sent?->getMessageId(),
                'error_message' => null,
            ])->save();
        } catch (Throwable $e) {
            Log::warning('Safety data sheet not sent.', ['delivery_id' => $delivery->id, 'reason' => $e->getMessage()]);
            $delivery->forceFill(['delivery_status' => DeliveryStatus::Failed, 'error_message' => mb_substr($e->getMessage(), 0, 500)])->save();
        }
    }

    /**
     * @param  list<string>  $productIds
     * @return list<array{product_id: string, status: string, delivery_id: string|null}>
     */
    private function forDocument(string $customerId, array $productIds, SdsTrigger $trigger, string $type, string $documentId): array
    {
        $results = [];

        foreach ($this->audience->dangerousProductIds($productIds) as $productId) {
            $results[] = ['product_id' => $productId] + $this->deliver($customerId, $productId, $trigger, $type, $documentId);
        }

        return $results;
    }

    private function alreadyDelivered(string $customerId, string $productId, string $revisionId): bool
    {
        return CustomerSdsDelivery::query()
            ->where('customer_id', $customerId)->where('product_id', $productId)->where('sds_document_revision_id', $revisionId)
            ->whereIn('delivery_status', [DeliveryStatus::Queued->value, DeliveryStatus::Sent->value, DeliveryStatus::Delivered->value])
            ->exists();
    }

    /**
     * The PEC address for the Italian companies that have one, the compliance e-mail otherwise.
     *
     * @return array{0: DispatchChannel, 1: string|null, 2: string|null}
     */
    private function recipient(Contact $customer): array
    {
        $email = $customer->email !== null && $customer->email !== '' ? (string) $customer->email : null;
        $pec = $customer->pec !== null && $customer->pec !== '' ? (string) $customer->pec : null;
        $usesPec = $pec !== null && in_array(strtoupper((string) $customer->country), (array) config('dangerous_goods.sds.pec_countries', []), true);

        return [$usesPec ? DispatchChannel::Pec : DispatchChannel::Email, $email, $usesPec ? $pec : null];
    }
}
