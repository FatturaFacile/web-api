<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\CareerEvent;

/**
 * An entry of the career audit trail.
 *
 * @mixin CareerEvent
 */
final class CareerEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'event_type' => $this->event_type->value,
            'event_date' => $this->event_date->toDateString(),
            'from_status' => $this->from_status,
            'to_status' => $this->to_status,
            'validated_credits' => $this->validated_credits,
            'counterpart_institution' => $this->counterpart_institution,
            'payload' => $this->payload,
            'notes' => $this->notes,
        ];
    }
}
