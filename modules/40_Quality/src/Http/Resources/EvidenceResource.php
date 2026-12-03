<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Quality\Models\QmsEvidence;

/**
 * Metadata of an evidence file; the content is served by the file endpoint.
 *
 * @mixin QmsEvidence
 */
final class EvidenceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nonconformity_id' => $this->nonconformity_id,
            'capa_action_id' => $this->capa_action_id,
            'kind' => $this->kind,
            'original_name' => $this->original_name,
            'mime_type' => $this->mime_type,
            'size_bytes' => $this->size_bytes,
            'caption' => $this->caption,
            'is_image' => $this->isImage(),
            'uploaded_by' => $this->uploaded_by,
            'created_at' => $this->created_at?->toIso8601String(),
            'file_url' => "/api/v1/quality/evidence/{$this->id}/file",
        ];
    }
}
