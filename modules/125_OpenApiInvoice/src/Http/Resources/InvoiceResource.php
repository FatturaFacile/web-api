<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiInvoice;

/**
 * @mixin OaiInvoice
 */
final class InvoiceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'country' => $this->country,
            'remote_id' => $this->remote_id,
            'direction' => $this->direction,
            'state' => $this->state->value,
            'external_status' => $this->external_status,
            'fiscal_id' => $this->fiscal_id,
            'document_type' => $this->document_type,
            'document_number' => $this->document_number,
            'issue_date' => $this->issue_date?->toDateString(),
            'currency' => $this->currency,
            'total_amount_excluding_tax' => $this->total_amount_excluding_tax,
            'total_tax_amount' => $this->total_tax_amount,
            'total_amount_including_tax' => $this->total_amount_including_tax,
            'transmission_id' => $this->transmission_id,
            'sender' => $this->sender,
            'recipient' => $this->recipient,
            'details' => $this->details,
            // Signed download URLs are internal: the client downloads through the module endpoint.
            'attachments' => array_map(static fn (array $attachment): array => [
                'fileName' => $attachment['fileName'] ?? null,
                'mimeType' => $attachment['mimeType'] ?? null,
                'fileSize' => $attachment['fileSize'] ?? null,
                'stored' => ! empty($attachment['stored_path']),
            ], (array) ($this->attachments ?? [])),
            'has_xml' => $this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null),
            'has_pdf' => $this->country === 'IT' && $this->remote_id !== null,
            'local_invoice_id' => $this->local_invoice_id,
            'simulated' => $this->simulated,
            'attempts' => $this->attempts,
            'error_code' => $this->error_code,
            'error_message' => $this->error_message,
            'transmitted_at' => $this->transmitted_at?->toIso8601String(),
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'events' => InvoiceEventResource::collection($this->whenLoaded('events')),
        ];
    }
}
