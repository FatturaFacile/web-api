<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\OpenApiInvoice\Application\Dto\InvoiceRecord;
use Modules\OpenApiInvoice\Domain\Enums\InvoiceState;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Domain\Support\FatturaXmlInspector;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Infrastructure\Jobs\DownloadAttachmentsJob;
use Modules\OpenApiInvoice\Infrastructure\Jobs\TransmitInvoiceJob;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Throwable;

/**
 * Electronic invoices through OpenAPI.com: Italian SDI (XML validation, transmission, import, supplier simulation), EU and
 * worldwide transmissions (FR, DE, BE, WW), the French buyer lifecycle response, synchronisation of the remote list and the
 * status timeline. Transmissions run in queued jobs: a QUEUED invoice is written first, so nothing is lost while the API is down.
 */
final class InvoiceService
{
    public function __construct(
        private readonly SettingsService $settings,
        private readonly FatturaXmlInspector $inspector,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * POST /IT-invoices_validate. A refused document is a result (valid = false), not an error.
     *
     * @return array{valid: bool, message: string|null, details: mixed, document: array<string, mixed>|null}
     */
    public function validateXml(string $xml): array
    {
        $document = $this->inspector->inspect($xml);

        try {
            $data = $this->settings->gateway()->validateItalianInvoice($xml)->record();

            return ['valid' => (bool) ($data['valid'] ?? true), 'message' => isset($data['message']) ? (string) $data['message'] : null, 'details' => null, 'document' => $document];
        } catch (OpenApiGatewayException $e) {
            if ($e->isTransient() || ! in_array($e->remoteStatus, [400, 422], true)) {
                throw $e;
            }

            return ['valid' => false, 'message' => $e->remoteMessage, 'details' => $e->payload['data'] ?? null, 'document' => $document];
        }
    }

    /**
     * Records the invoice as QUEUED and hands the transmission to a job.
     */
    public function queueItalian(string $xml, ?string $localInvoiceId = null): OaiInvoice
    {
        $invoice = $this->createQueuedItalian($xml, $localInvoiceId);
        $this->dispatchTransmission($invoice);

        return $invoice;
    }

    /**
     * Transmits at once (needed when the signature service credentials travel with the call: they are never queued or stored).
     */
    public function sendItalianNow(string $xml, ?string $localInvoiceId, ?string $signatureUser, ?string $signaturePassword): OaiInvoice
    {
        return $this->transmit($this->createQueuedItalian($xml, $localInvoiceId), $signatureUser, $signaturePassword);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public function queueForeign(OpenApiCountry $country, array $payload, ?string $localInvoiceId = null): OaiInvoice
    {
        if ($country === OpenApiCountry::Italy) {
            throw new OpenApiInvoiceException('italian_invoice_requires_xml', 'Italian invoices are sent as FatturaPA XML.', 422);
        }

        $invoice = new OaiInvoice([
            'country' => $country->value,
            'direction' => 'outgoing',
            'state' => InvoiceState::Queued->value,
            'fiscal_id' => $payload['sender']['fiscal_id'] ?? $payload['sender']['vat_id'] ?? $payload['sender']['vat_number'] ?? null,
            'document_type' => isset($payload['type']) ? (string) $payload['type'] : null,
            'document_number' => $payload['document_number'] ?? null,
            'issue_date' => $payload['issue_date'] ?? null,
            'currency' => $payload['currency'] ?? 'EUR',
            'total_amount_excluding_tax' => $payload['total_amount_excluding_tax'] ?? $payload['amount_excluding_tax'] ?? null,
            'total_tax_amount' => $payload['total_tax_amount'] ?? $payload['tax_amount'] ?? null,
            'total_amount_including_tax' => $payload['total_amount_including_tax'] ?? null,
            'sender' => $payload['sender'] ?? null,
            'recipient' => $payload['recipient'] ?? null,
            'request_payload' => $payload,
            'local_invoice_id' => $localInvoiceId,
        ]);
        $invoice->save();
        $this->event($invoice, 'local', InvoiceState::Queued->value, null, 'queued');
        $this->dispatchTransmission($invoice);

        return $invoice;
    }

    /**
     * Sends one QUEUED invoice. A transient failure is rethrown for the job to retry; a final refusal marks the invoice FAILED.
     * An invoice that already has a remote id was transmitted: it is refreshed instead of being sent twice.
     */
    public function transmit(OaiInvoice $invoice, ?string $signatureUser = null, ?string $signaturePassword = null): OaiInvoice
    {
        if ($invoice->remote_id !== null) {
            return $invoice;
        }

        $country = OpenApiCountry::from($invoice->country);
        $gateway = $this->settings->gateway();
        $invoice->forceFill(['attempts' => $invoice->attempts + 1])->save();

        try {
            $response = $country === OpenApiCountry::Italy
                ? $gateway->sendItalianInvoice((string) $invoice->xml_payload, $signatureUser, $signaturePassword)
                : $gateway->sendInvoice($country, (array) $invoice->request_payload);
        } catch (OpenApiGatewayException $e) {
            $invoice->forceFill(['error_code' => $e->errorCode(), 'error_message' => $e->remoteMessage])->save();

            if (! $e->isTransient()) {
                $this->markFailed($invoice, $e->errorCode(), $e->remoteMessage);
            }

            throw $e;
        }

        $record = InvoiceRecord::fromApi($response->record(), $country);
        $invoice->forceFill(['transmitted_at' => now(), 'error_code' => null, 'error_message' => null])->save();

        return $this->apply($invoice, $record, 'api', $response->record());
    }

    public function markFailed(OaiInvoice $invoice, string $code, string $message): void
    {
        $invoice->forceFill(['state' => InvoiceState::Failed->value, 'error_code' => $code, 'error_message' => $message])->save();
        $this->event($invoice, 'local', InvoiceState::Failed->value, null, $message);
    }

    /**
     * Puts a FAILED or ERROR transmission back in the queue (a final ERROR of the API needs a corrected document: new send).
     */
    public function retry(OaiInvoice $invoice): OaiInvoice
    {
        if ($invoice->remote_id !== null || $invoice->state !== InvoiceState::Failed) {
            throw new OpenApiInvoiceException('invoice_not_retryable', 'Only a transmission that failed before reaching the API can be retried.', 409);
        }

        $invoice->forceFill(['state' => InvoiceState::Queued->value, 'error_code' => null, 'error_message' => null])->save();
        $this->event($invoice, 'local', InvoiceState::Queued->value, null, 'retry');
        $this->dispatchTransmission($invoice);

        return $invoice->refresh();
    }

    /**
     * POST /IT-invoices_import: an invoice that was issued or received elsewhere, recorded without a transmission.
     *
     * @param  array<string, mixed>  $payload  invoice (the XML, base64 or plain), details{sdi_id, sdi_filename, sdi_status, sdi_message, sdi_update_date, invoice_date}
     */
    public function import(array $payload): OaiInvoice
    {
        $response = $this->settings->gateway()->importItalianInvoice($payload);

        return $this->upsert(InvoiceRecord::fromApi($response->record(), OpenApiCountry::Italy), 'api', $response->record());
    }

    /**
     * POST /IT-invoices_supplier_simulate (sandbox): a supplier invoice arrives for the fiscal id.
     */
    public function simulateSupplier(string $fiscalId, ?string $xml = null): OaiInvoice
    {
        $payload = array_filter(['fiscal_id' => $fiscalId, 'invoice' => $xml], static fn (?string $value): bool => $value !== null && $value !== '');
        $response = $this->settings->gateway()->simulateSupplierInvoice($payload);
        $record = InvoiceRecord::fromApi($response->record(), OpenApiCountry::Italy);

        return $this->upsert($record, 'api', $response->record(), ['simulated' => true]);
    }

    public function refresh(OaiInvoice $invoice): OaiInvoice
    {
        if ($invoice->remote_id === null) {
            throw new OpenApiInvoiceException('invoice_not_transmitted', 'The invoice has not reached the API yet.', 409);
        }

        $country = OpenApiCountry::from($invoice->country);
        $response = $this->settings->gateway()->getInvoice($country, $invoice->remote_id);

        $invoice = $this->apply($invoice, InvoiceRecord::fromApi($response->record(), $country), 'api', $response->record());

        if (! empty($invoice->attachments)) {
            DownloadAttachmentsJob::dispatch($invoice->id, (string) $this->tenants->getTenantId())->afterCommit();
        }

        return $invoice;
    }

    /**
     * Pulls the remote list (GET /{CC}-invoices) page by page and mirrors it locally.
     *
     * @param  array<string, mixed>  $filters  fiscal_id, document_number, state[], direction[], type, issue_date
     * @return array{created: int, updated: int, pages: int}
     */
    public function sync(OpenApiCountry $country, array $filters = []): array
    {
        $gateway = $this->settings->gateway();
        $limit = max(1, min(100, (int) config('openapi_invoice.sync_page_size', 100)));
        $maxPages = max(1, (int) config('openapi_invoice.sync_max_pages', 20));
        $created = 0;
        $updated = 0;
        $pages = 0;

        for ($page = 0; $page < $maxPages; $page++) {
            $rows = $gateway->listInvoices($country, $filters + ['skip' => $page * $limit, 'limit' => $limit])->records();
            $pages++;

            foreach ($rows as $row) {
                $record = InvoiceRecord::fromApi($row, $country);

                if ($record->remoteId === null) {
                    continue;
                }

                $exists = OaiInvoice::query()->where('country', $country->value)->where('remote_id', $record->remoteId)->exists();
                $this->upsert($record, 'sync', $row);
                $exists ? $updated++ : $created++;
            }

            if (count($rows) < $limit) {
                break;
            }
        }

        return ['created' => $created, 'updated' => $updated, 'pages' => $pages];
    }

    /**
     * POST /FR-invoices/{id}/response: the buyer's lifecycle status of a received French invoice.
     *
     * @param  array<string, mixed>  $payload  status, reason_code, reason, effective_date
     */
    public function respond(OaiInvoice $invoice, array $payload): OaiInvoice
    {
        if ($invoice->country !== OpenApiCountry::France->value || $invoice->remote_id === null) {
            throw new OpenApiInvoiceException('response_not_supported', 'Only a French invoice that reached the platform takes a lifecycle response.', 422);
        }

        $this->settings->gateway()->respondToFrenchInvoice($invoice->remote_id, $payload);
        $this->event($invoice, 'api', $invoice->state->value, (string) $payload['status'], (string) ($payload['reason'] ?? $payload['status']), PayloadRedactor::redact($payload));

        try {
            return $this->refresh($invoice);
        } catch (OpenApiGatewayException) {
            return $invoice->refresh();
        }
    }

    /**
     * The original XML or the PDF courtesy copy of an Italian invoice.
     *
     * @param  'xml'|'pdf'  $format
     * @return array{content: string, mime: string, filename: string}
     */
    public function document(OaiInvoice $invoice, string $format): array
    {
        $name = Str::slug((string) ($invoice->document_number ?: $invoice->remote_id ?: $invoice->id), '_');

        if ($format === 'xml' && $invoice->xml_payload !== null && $invoice->xml_payload !== '') {
            return ['content' => $invoice->xml_payload, 'mime' => 'application/xml', 'filename' => $name.'.xml'];
        }

        if ($invoice->country !== OpenApiCountry::Italy->value || $invoice->remote_id === null) {
            throw new OpenApiInvoiceException('document_unavailable', 'The document is not available for this invoice.', 404);
        }

        $response = $this->settings->gateway()->getItalianInvoiceDocument($invoice->remote_id, $format);

        if ($format === 'xml') {
            $invoice->forceFill(['xml_payload' => (string) $response->rawBody])->save();
        }

        return ['content' => (string) $response->rawBody, 'mime' => $format === 'xml' ? 'application/xml' : 'application/pdf', 'filename' => $name.'.'.$format];
    }

    /**
     * Merges an answer of the API into the invoice and writes a timeline entry when the state or the external status moved.
     *
     * @param  array<string, mixed>  $payload
     */
    public function apply(OaiInvoice $invoice, InvoiceRecord $record, string $source, array $payload = [], array $extra = []): OaiInvoice
    {
        $before = [$invoice->state->value ?? null, $invoice->external_status];
        $attributes = $record->toAttributes();

        // The local document knows more than a bare answer (the issuer of a queued invoice): never blank it.
        foreach (['country', 'direction'] as $keep) {
            if ($invoice->exists) {
                unset($attributes[$keep]);
            }
        }

        if ($invoice->simulated) {
            unset($attributes['simulated']);
        }

        $invoice->fill($extra + $attributes)->forceFill(['last_synced_at' => now()])->save();
        $invoice->refresh();

        $after = [$invoice->state->value, $invoice->external_status];

        if ($before !== $after) {
            $details = (array) ($record->details ?? []);
            $this->event($invoice, $source, $invoice->state->value, $invoice->external_status, isset($details['sdi_message']) ? (string) $details['sdi_message'] : null, PayloadRedactor::redact($payload), $this->moment($details['sdi_update_date'] ?? null));
        }

        return $invoice;
    }

    /**
     * Creates or updates the invoice that carries the remote id of the record.
     *
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $extra
     */
    public function upsert(InvoiceRecord $record, string $source, array $payload = [], array $extra = []): OaiInvoice
    {
        return DB::transaction(function () use ($record, $source, $payload, $extra): OaiInvoice {
            $invoice = $record->remoteId === null ? null : OaiInvoice::query()->where('country', $record->country->value)->where('remote_id', $record->remoteId)->first();
            $invoice ??= new OaiInvoice(['country' => $record->country->value, 'direction' => $record->direction ?? 'incoming', 'state' => ($record->state ?? InvoiceState::New)->value]);

            return $this->apply($invoice, $record, $source, $payload, $extra);
        });
    }

    public function find(string $id): OaiInvoice
    {
        return OaiInvoice::query()->find($id) ?? throw new OpenApiNotFoundException('invoice_not_found');
    }

    /**
     * @param  array<string, mixed>|null  $payload
     */
    public function event(OaiInvoice $invoice, string $source, ?string $state, ?string $externalStatus, ?string $message, ?array $payload = null, ?Carbon $at = null): void
    {
        $invoice->events()->create([
            'tenant_id' => $invoice->tenant_id,
            'source' => $source,
            'state' => $state,
            'external_status' => $externalStatus,
            'message' => $message,
            'payload' => $payload,
            'occurred_at' => $at ?? now(),
        ]);
    }

    private function createQueuedItalian(string $xml, ?string $localInvoiceId): OaiInvoice
    {
        $facts = $this->inspector->inspect($xml);

        $invoice = new OaiInvoice([
            'country' => OpenApiCountry::Italy->value,
            'direction' => 'outgoing',
            'state' => InvoiceState::Queued->value,
            'fiscal_id' => $facts['issuer_vat'],
            'document_type' => $facts['document_type'],
            'document_number' => $facts['document_number'],
            'issue_date' => $facts['issue_date'],
            'currency' => $facts['currency'] ?? 'EUR',
            'total_amount_including_tax' => $facts['total'],
            'sender' => array_filter(['name' => $facts['issuer_name'], 'vat_id' => $facts['issuer_vat']]),
            'recipient' => array_filter(['name' => $facts['recipient_name'], 'code' => $facts['recipient_code']]),
            'xml_payload' => $xml,
            'local_invoice_id' => $localInvoiceId,
        ]);
        $invoice->save();
        $this->event($invoice, 'local', InvoiceState::Queued->value, null, 'queued');

        return $invoice;
    }

    private function dispatchTransmission(OaiInvoice $invoice): void
    {
        TransmitInvoiceJob::dispatch($invoice->id, (string) $this->tenants->getTenantId())->afterCommit();
    }

    private function moment(mixed $value): ?Carbon
    {
        if (! is_string($value) || $value === '') {
            return null;
        }

        try {
            return Carbon::parse($value);
        } catch (Throwable) {
            return null;
        }
    }
}
