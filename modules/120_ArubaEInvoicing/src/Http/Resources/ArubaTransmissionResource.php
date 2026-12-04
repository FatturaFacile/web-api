<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * @mixin ArubaTransmission
 */
final class ArubaTransmissionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'direction' => $this->direction,
            'aruba_id' => $this->aruba_id,
            'filename' => $this->filename,
            'sdi_id' => $this->sdi_id,
            'status' => $this->status,
            'status_code' => $this->status_code,
            'status_description' => $this->status_description,
            'is_final' => $this->statusEnum()->isFinal(),
            'doc_type' => $this->doc_type,
            'invoice_type' => $this->invoice_type,
            'sender' => ['description' => $this->sender_description, 'vat_code' => $this->sender_vat_code, 'fiscal_code' => $this->sender_fiscal_code],
            'receiver' => ['description' => $this->receiver_description, 'vat_code' => $this->receiver_vat_code, 'fiscal_code' => $this->receiver_fiscal_code],
            'invoice_number' => $this->invoice_number,
            'invoice_date' => $this->invoice_date?->toDateString(),
            'total_document' => $this->total_document,
            'signed' => $this->signed,
            'pdd_available' => $this->pdd_available,
            'has_xml' => $this->xml_path !== null,
            'has_zip' => $this->zip_path !== null,
            'has_pdd' => $this->pdd_path !== null,
            'source' => $this->source,
            'sync_error_code' => $this->sync_error_code,
            'sync_error_description' => $this->sync_error_description,
            'async_errors' => $this->async_errors ?? [],
            'import_error' => $this->payload['import_error'] ?? null,
            'invoice_id' => $this->invoice_id,
            'passive_invoice_id' => $this->passive_invoice_id,
            'imported_at' => $this->imported_at?->toIso8601String(),
            'aruba_created_at' => $this->aruba_created_at?->toIso8601String(),
            'aruba_updated_at' => $this->aruba_updated_at?->toIso8601String(),
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'notifications' => ArubaNotificationResource::collection($this->whenLoaded('notifications')),
            'esiti' => ArubaEsitoResource::collection($this->whenLoaded('esiti')),
        ];
    }
}
