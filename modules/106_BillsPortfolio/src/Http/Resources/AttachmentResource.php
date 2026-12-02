<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\EffectAttachment;

/**
 * @mixin EffectAttachment
 */
final class AttachmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'effect_id' => $this->portfolio_effect_id,
            'side' => $this->side,
            'original_name' => $this->original_name,
            'mime_type' => $this->mime_type,
            'size_bytes' => $this->size_bytes,
            'sha256' => $this->sha256,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
