<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\SedaMessage;

/**
 * @mixin SedaMessage
 */
final class SedaMessageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'mandate_id' => $this->mandate_id,
            'direction' => $this->direction,
            'message_type' => $this->message_type,
            'status' => $this->status,
            'reference' => $this->reference,
            'response_code' => $this->response_code,
            'processed_at' => $this->processed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
