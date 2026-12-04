<?php

declare(strict_types=1);

namespace Modules\Intrastat\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Intrastat\Models\IntrastatTransmission;

/**
 * @mixin IntrastatTransmission
 */
final class TransmissionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'declaration_id' => $this->declaration_id,
            'channel' => $this->channel,
            'file_name' => $this->file_name,
            'content_sha256' => $this->content_sha256,
            'status' => $this->status,
            'protocol_number' => $this->protocol_number,
            'detail' => $this->detail,
            'attempted_at' => $this->attempted_at->toIso8601String(),
            'attempted_by' => $this->attempted_by,
        ];
    }
}
