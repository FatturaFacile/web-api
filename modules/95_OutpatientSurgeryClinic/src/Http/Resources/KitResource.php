<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;

/**
 * @mixin SterileInstrumentKit
 */
final class KitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'instrument_count' => (int) $this->instrument_count,
            'status' => $this->status->value,
            'last_sterilized_at' => $this->last_sterilized_at?->toIso8601String(),
            'sterile_until' => $this->sterile_until?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
