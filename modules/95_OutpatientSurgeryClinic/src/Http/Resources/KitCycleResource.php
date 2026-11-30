<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\KitSterilizationCycle;

/**
 * @mixin KitSterilizationCycle
 */
final class KitCycleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'sterile_instrument_kit_id' => $this->sterile_instrument_kit_id,
            'autoclave_ref' => $this->autoclave_ref,
            'cycle_type' => $this->cycle_type,
            'temperature_celsius' => $this->temperature_celsius === null ? null : (float) $this->temperature_celsius,
            'duration_minutes' => $this->duration_minutes === null ? null : (int) $this->duration_minutes,
            'started_at' => $this->started_at->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'passed' => (bool) $this->passed,
            'biological_indicator_lot' => $this->biological_indicator_lot,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
