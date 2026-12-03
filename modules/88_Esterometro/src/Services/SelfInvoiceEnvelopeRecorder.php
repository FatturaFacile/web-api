<?php

declare(strict_types=1);

namespace Modules\Esterometro\Services;

use Illuminate\Support\Facades\Storage;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\SDI\Enums\FpaDirection;
use Modules\SDI\Enums\FpaStatus;
use Modules\SDI\Models\FpaDocument;

/**
 * Keeps an electronic envelope (`fpa_documents`) for every self-invoice handed to SDI, so the receipts of the poll and of
 * the webhook (found by the identifier SDI returned on sending) update the SDI timeline and, through the envelope event,
 * the self-invoice itself. The envelope is linked on `self_invoices.linked_fpa_document_id`.
 */
final class SelfInvoiceEnvelopeRecorder
{
    /**
     * A transmission accepted by the channel: one envelope per SDI identifier, so a retransmission after a rejection
     * opens a new envelope that points to the previous one.
     */
    public function recordSent(SelfInvoice $selfInvoice, string $fileName, string $xml, ?string $signedPath, string $sdiIdentifier): FpaDocument
    {
        $previousId = $selfInvoice->linked_fpa_document_id;
        $document = FpaDocument::withoutGlobalScopes()->firstOrNew([
            'tenant_id' => $selfInvoice->tenant_id,
            'file_name' => $fileName,
            'sdi_identifier' => $sdiIdentifier,
        ]);

        $document->forceFill([
            ...$this->attributes($selfInvoice, $fileName, $xml, $signedPath),
            'status' => FpaStatus::Transmitted,
            'transmitted_at' => now(),
            'validation_errors' => null,
            'parent_fpa_document_id' => $previousId !== null && $previousId !== $document->id ? $previousId : $document->parent_fpa_document_id,
        ])->save();

        $selfInvoice->forceFill(['linked_fpa_document_id' => $document->id])->save();

        return $document;
    }

    /**
     * A transmission the channel refused: the envelope keeps the reason and stays out of the receipt flow.
     */
    public function recordFailure(SelfInvoice $selfInvoice, string $fileName, ?string $xml, ?string $signedPath, string $error): FpaDocument
    {
        $document = FpaDocument::withoutGlobalScopes()->firstOrNew([
            'tenant_id' => $selfInvoice->tenant_id,
            'file_name' => $fileName,
            'sdi_identifier' => null,
        ]);

        $document->forceFill([
            ...$this->attributes($selfInvoice, $fileName, $xml, $signedPath),
            'status' => FpaStatus::ValidationFailed,
            'validation_errors' => [['code' => 'SEND_FAILED', 'description' => mb_substr($error, 0, 500)]],
        ])->save();

        $selfInvoice->forceFill(['linked_fpa_document_id' => $document->id])->save();

        return $document;
    }

    /**
     * @return array<string, mixed>
     */
    private function attributes(SelfInvoice $selfInvoice, string $fileName, ?string $xml, ?string $signedPath): array
    {
        $attributes = [
            'direction' => FpaDirection::Outbound,
            'format_transmission' => 'FPR12',
            'document_type' => $selfInvoice->document_type->value,
            'document_number' => mb_substr($selfInvoice->document_number, 0, 20),
            'document_date' => $selfInvoice->integration_date,
            'transmission_progressive' => $selfInvoice->sdi_progressive !== null ? mb_substr($selfInvoice->sdi_progressive, 0, 10) : null,
            'recipient_code' => $selfInvoice->recipient_code !== null ? mb_substr($selfInvoice->recipient_code, 0, 7) : null,
        ];

        if ($xml !== null && $xml !== '') {
            $path = sprintf('sdi/%s/self-invoices/%s/%s', $selfInvoice->tenant_id, $selfInvoice->id, $fileName);
            Storage::disk('local')->put($path, $xml);
            $attributes['xml_storage_path'] = $path;
            $attributes['sha256_hash'] = hash('sha256', $xml);
        }

        if ($signedPath !== null) {
            $attributes['signed_storage_path'] = $signedPath;
        }

        return $attributes;
    }
}
