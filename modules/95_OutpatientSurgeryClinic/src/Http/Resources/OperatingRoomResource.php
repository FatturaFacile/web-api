<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;

/**
 * @mixin OperatingRoom
 */
final class OperatingRoomResource extends JsonResource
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
            'room_type' => $this->room_type->value,
            'capabilities' => $this->capabilities,
            'turnover_minutes' => (int) $this->turnover_minutes,
            'sanitization_minutes' => (int) $this->sanitization_minutes,
            'is_active' => (bool) $this->is_active,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
