<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ContractVersion;

/**
 * @mixin ContractVersion
 */
final class ClmVersionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'version_number' => $this->version_number,
            'change_summary' => $this->change_summary,
            'diff_payload' => $this->diff_payload,
            'snapshot_payload' => $this->snapshot_payload,
            'document_file_id' => $this->document_file_id,
            'content_hash' => $this->content_hash,
            'created_by' => $this->created_by,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
