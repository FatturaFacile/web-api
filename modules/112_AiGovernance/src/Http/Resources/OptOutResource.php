<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiGovernance\Models\AiOptOut;

/**
 * @mixin AiOptOut
 */
final class OptOutResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'subject_type' => $this->subject_type->value,
            'subject_id' => $this->subject_id,
            'reason' => $this->reason,
            'opted_out_by' => $this->opted_out_by,
            'opted_out_at' => $this->opted_out_at->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'is_active' => $this->revoked_at === null,
        ];
    }
}
