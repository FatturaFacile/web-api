<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\SdsDocumentRevision;

/**
 * @mixin SdsDocumentRevision
 */
final class SdsRevisionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'product_id' => $this->product_id,
            'version_number' => $this->version_number,
            'revision_date' => $this->revision_date->toDateString(),
            'effective_date' => $this->effective_date?->toDateString(),
            'language' => $this->language,
            'file_name' => $this->file_name,
            'file_hash_sha256' => $this->file_hash_sha256,
            'reach_compliant' => $this->reach_compliant,
            'opchim_compliant' => $this->opchim_compliant,
            'is_extended_sds' => $this->is_extended_sds,
            'change_summary' => $this->change_summary,
            'status' => $this->status->value,
            'published_by_user_id' => $this->published_by_user_id,
            'published_at' => $this->published_at?->toIso8601String(),
        ];
    }
}
