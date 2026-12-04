<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use App\Actions\Sdi\ProcessSdiNotification;
use App\Models\SdiUuidLink;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaNotificationType;
use Modules\ArubaEInvoicing\Models\ArubaNotification;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Throwable;

/**
 * Single place that writes the ledger of the invoices exchanged through Aruba and the notifications about them. Sync jobs, callbacks, uploads and
 * the simulator all go through it, so a status never moves backwards, a file is never stored twice and the invoice engine hears of every SDI event.
 * It runs inside the tenant context of the caller.
 */
final class ArubaTransmissionLedger
{
    public function __construct(
        private readonly ProcessSdiNotification $engine,
    ) {}

    /**
     * Create or update a transmission from an item of the Aruba lists / detail (chapters 8 and 9).
     *
     * @param  'out'|'in'  $direction
     * @param  array<string, mixed>  $item
     */
    public function upsertFromAruba(string $direction, array $item, string $source = 'sync'): ArubaTransmission
    {
        $filename = (string) ($item['filename'] ?? '');

        $transmission = ArubaTransmission::query()->firstOrNew(['direction' => $direction, 'filename' => $filename]);
        $isNew = ! $transmission->exists;

        $document = (array) (($item['invoices'][0] ?? null) ?: []);
        $sender = (array) ($item['sender'] ?? []);
        $receiver = (array) ($item['receiver'] ?? []);
        $status = $this->statusOf($direction, $document, $isNew ? null : $transmission->statusEnum());

        $transmission->fill([
            'aruba_id' => isset($item['id']) ? (string) $item['id'] : $transmission->aruba_id,
            'sdi_id' => isset($item['idSdi']) ? (string) $item['idSdi'] : $transmission->sdi_id,
            'doc_type' => $item['docType'] ?? $transmission->doc_type,
            'invoice_type' => $item['invoiceType'] ?? $transmission->invoice_type,
            'sender_description' => $sender['description'] ?? $transmission->sender_description,
            'sender_vat_code' => $sender['vatCode'] ?? $transmission->sender_vat_code,
            'sender_fiscal_code' => $sender['fiscalCode'] ?? $transmission->sender_fiscal_code,
            'receiver_description' => $receiver['description'] ?? $transmission->receiver_description,
            'receiver_vat_code' => $receiver['vatCode'] ?? $transmission->receiver_vat_code,
            'receiver_fiscal_code' => $receiver['fiscalCode'] ?? $transmission->receiver_fiscal_code,
            'invoice_number' => $document['number'] ?? $transmission->invoice_number,
            'invoice_date' => $this->date($document['invoiceDate'] ?? null) ?? $transmission->invoice_date,
            'total_document' => $document['totalDocument'] ?? $transmission->total_document,
            'signed' => (bool) ($item['signed'] ?? $transmission->signed),
            'pdd_available' => (bool) ($item['pddAvailable'] ?? $transmission->pdd_available),
            'aruba_created_at' => $this->date($item['creationDate'] ?? null) ?? $transmission->aruba_created_at,
            'aruba_updated_at' => $this->date($item['lastUpdate'] ?? null) ?? $transmission->aruba_updated_at,
            'last_synced_at' => now(),
            'source' => $isNew ? $source : $transmission->source,
            'status' => $isNew ? ArubaInvoiceStatus::Processing->value : $transmission->status,
        ]);

        if (! empty($item['sdiErrors'])) {
            $transmission->async_errors = array_values((array) $item['sdiErrors']);
        }

        $transmission->payload = array_diff_key($item, array_flip(['file', 'pdfFile', 'unsignedFile']));
        $transmission->save();

        $this->linkInvoice($transmission);
        $this->applyStatus($transmission, $status, (string) ($document['statusDescription'] ?? ''));

        return $transmission;
    }

    /**
     * An invoice sent through the invoice engine (SendInvoiceToSdi) is linked to its transmission by the SDI uuid link of the gateway.
     */
    public function linkInvoice(ArubaTransmission $transmission): void
    {
        if ($transmission->direction !== ArubaTransmission::Out || $transmission->invoice_id !== null) {
            return;
        }

        $invoiceId = SdiUuidLink::query()->where('provider', 'aruba')->where('sdi_uuid', $transmission->filename)->value('invoice_id');

        if ($invoiceId !== null) {
            $transmission->forceFill(['invoice_id' => (string) $invoiceId])->save();
        }
    }

    /**
     * Record a file that was just uploaded to Aruba.
     *
     * @param  array{sync_error_code?: string|null, sync_error_description?: string|null, invoice_id?: string|null, signed?: bool, xml_path?: string|null, source?: string, created_by?: string|null}  $attributes
     */
    public function recordUpload(string $filename, array $attributes = []): ArubaTransmission
    {
        $transmission = ArubaTransmission::query()->firstOrNew(['direction' => ArubaTransmission::Out, 'filename' => $filename]);

        $transmission->fill([
            'status' => $transmission->exists ? $transmission->status : ArubaInvoiceStatus::Processing->value,
            'status_code' => $transmission->exists ? $transmission->status_code : ArubaInvoiceStatus::Processing->code(),
            'source' => $attributes['source'] ?? 'upload',
            'signed' => $attributes['signed'] ?? false,
            'invoice_id' => $attributes['invoice_id'] ?? $transmission->invoice_id,
            'xml_path' => $attributes['xml_path'] ?? $transmission->xml_path,
            'sync_error_code' => $attributes['sync_error_code'] ?? null,
            'sync_error_description' => $attributes['sync_error_description'] ?? null,
            'created_by' => $attributes['created_by'] ?? $transmission->created_by,
            'last_synced_at' => now(),
        ])->save();

        return $transmission;
    }

    /**
     * Move the transmission to a new state when it is a step forward, and tell the invoice engine.
     */
    public function applyStatus(ArubaTransmission $transmission, ArubaInvoiceStatus $status, ?string $description = null): void
    {
        $current = $transmission->statusEnum();

        if ($current === $status || ($current->isFinal() && ! $this->mayReplaceFinal($current, $status))) {
            return;
        }

        $transmission->forceFill([
            'status' => $status->value,
            'status_code' => $status->code(),
            'status_description' => $description !== null && $description !== '' ? mb_substr($description, 0, 500) : $transmission->status_description,
        ])->save();

        $event = $status->engineEvent();

        if ($transmission->direction === ArubaTransmission::Out && $event !== null) {
            $this->tellEngine($transmission->filename, $event, $description);
        }
    }

    /**
     * Store a notification (idempotent by file name) and apply what it says to the invoice.
     *
     * @param  'out'|'in'  $direction
     * @param  array{filename: string, type?: string|null, invoice_filename?: string|null, aruba_id?: string|null, sdi_id?: string|null, result?: string|null, notified_at?: string|null, xml?: string|null, payload?: array<string, mixed>}  $data
     */
    public function recordNotification(string $direction, array $data): ArubaNotification
    {
        $xml = $data['xml'] ?? null;

        // The SDI notifications name the invoice they are about and carry its SDI identifier.
        if ($xml !== null && empty($data['invoice_filename']) && preg_match('~<(?:\w+:)?NomeFile>\s*([^<\s]+)\s*</~', $xml, $match) === 1) {
            $data['invoice_filename'] = $match[1];
        }

        if ($xml !== null && empty($data['sdi_id']) && preg_match('~<(?:\w+:)?IdentificativoSdI>\s*(\d+)\s*</~', $xml, $match) === 1) {
            $data['sdi_id'] = $match[1];
        }

        [$type, $outcome] = ArubaNotificationType::parse($data['type'] ?? $this->typeFromFilename($data['filename']));

        if ($type === ArubaNotificationType::NE && $outcome === null && $xml !== null) {
            $outcome = preg_match('~<(?:\w+:)?Esito>\s*(EC0[12])\s*</~', $xml, $match) === 1 ? $match[1] : null;
        }

        return DB::transaction(function () use ($direction, $data, $xml, $type, $outcome): ArubaNotification {
            $transmission = $this->transmissionOf($direction, $data);

            $notification = ArubaNotification::query()->firstOrNew(['direction' => $direction, 'filename' => $data['filename']]);
            $notification->fill([
                'aruba_transmission_id' => $transmission->id ?? $notification->aruba_transmission_id,
                'notify_type' => $type->value ?? 'UNKNOWN',
                'invoice_filename' => $data['invoice_filename'] ?? $transmission?->filename,
                'sdi_id' => $data['sdi_id'] ?? $transmission?->sdi_id,
                'result' => $data['result'] ?? $notification->result,
                'outcome_code' => $outcome ?? $notification->outcome_code,
                'notified_at' => $this->date($data['notified_at'] ?? null) ?? $notification->notified_at ?? now(),
                'xml_content' => $xml ?? $notification->xml_content,
                'payload' => $data['payload'] ?? $notification->payload,
            ])->save();

            if ($transmission !== null && $type !== null) {
                if ($transmission->sdi_id === null && ! empty($data['sdi_id'])) {
                    $transmission->forceFill(['sdi_id' => (string) $data['sdi_id']])->save();
                }

                $this->applyStatus($transmission, $type->status($outcome), $data['result'] ?? null);
            }

            return $notification;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function transmissionOf(string $direction, array $data): ?ArubaTransmission
    {
        $query = ArubaTransmission::query()->where('direction', $direction);

        if (! empty($data['invoice_filename'])) {
            $found = (clone $query)->where('filename', $data['invoice_filename'])->first();

            if ($found !== null) {
                return $found;
            }
        }

        if (! empty($data['aruba_id'])) {
            $found = (clone $query)->where('aruba_id', $data['aruba_id'])->first();

            if ($found !== null) {
                return $found;
            }
        }

        return ! empty($data['sdi_id']) ? (clone $query)->where('sdi_id', $data['sdi_id'])->first() : null;
    }

    /**
     * A refused or delivered invoice may still get the buyer outcome; a rejection by the SDI or a final outcome never changes.
     */
    private function mayReplaceFinal(ArubaInvoiceStatus $current, ArubaInvoiceStatus $new): bool
    {
        return $current === ArubaInvoiceStatus::DeadlineExpired && in_array($new, [ArubaInvoiceStatus::Accepted, ArubaInvoiceStatus::Refused], true);
    }

    /**
     * The list of Aruba carries the status of the document; one of the invoice states keeps the ledger from going back.
     *
     * @param  array<string, mixed>  $document
     */
    private function statusOf(string $direction, array $document, ?ArubaInvoiceStatus $current): ArubaInvoiceStatus
    {
        if ($direction === ArubaTransmission::In) {
            return ArubaInvoiceStatus::Received;
        }

        $raw = $document['status'] ?? null;
        $status = ArubaInvoiceStatus::fromAruba(
            is_numeric($raw) ? (string) ($document['statusDescription'] ?? '') : (string) ($raw ?? $document['statusDescription'] ?? ''),
            is_numeric($raw) ? (int) $raw : null,
        );

        // Without any status in the answer the invoice keeps the state it has.
        return $raw === null && empty($document['statusDescription']) ? ($current ?? ArubaInvoiceStatus::Processing) : $status;
    }

    private function tellEngine(string $uuid, string $event, ?string $message): void
    {
        try {
            $this->engine->execute(['provider' => 'aruba', 'uuid' => $uuid, 'event_type' => $event, 'message' => $message]);
        } catch (Throwable $e) {
            // The ledger of Aruba is the source of the sync: a problem of the invoice engine is reported but must not stop it.
            report($e);
        }
    }

    private function typeFromFilename(string $filename): ?string
    {
        // IT01234567890_00001_NS_001.xml: the type follows the progressive.
        return preg_match('~_([A-Z]{2})_\d{3}\.xml~i', $filename, $match) === 1 ? strtoupper($match[1]) : null;
    }

    private function date(mixed $value): ?CarbonImmutable
    {
        if ($value === null || $value === '') {
            return null;
        }

        try {
            return CarbonImmutable::parse((string) $value);
        } catch (Throwable) {
            return null;
        }
    }
}
