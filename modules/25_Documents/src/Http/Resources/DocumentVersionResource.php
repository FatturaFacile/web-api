<?php

declare(strict_types=1);

namespace Modules\Documents\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Documents\Models\DmsDocumentVersion;

/**
 * API representation of the document version.
 *
 * @mixin DmsDocumentVersion
 */
final class DocumentVersionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'document_id' => (string) $this->document_id,
            'version_number' => (int) $this->version_number,
            'original_name' => $this->original_name,
            'mime_type' => $this->mime_type,
            'size' => (int) $this->size,
            'sha256' => $this->sha256,
            'is_attachment_reference' => $this->attachment_id !== null,
            'comment' => $this->comment,
            'uploaded_by' => $this->uploaded_by,
            'source' => $this->source ?? 'web',
            'is_locked' => (bool) $this->is_locked,
            'signature_envelope_id' => $this->signature_envelope_id,
            'restored_from_version' => $this->restored_from_version,
            'in_vault' => $this->blob_id !== null,
            'capture_metadata' => $this->capture_metadata === null ? null : (object) $this->capture_metadata,
            'ocr_status' => $this->whenLoaded('ocrJob', fn (): ?string => $this->ocrJob === null ? null : (string) ($this->ocrJob->status->value ?? $this->ocrJob->status)),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
