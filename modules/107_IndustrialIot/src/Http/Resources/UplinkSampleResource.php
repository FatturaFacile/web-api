<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialIot\Models\MachineTelemetrySample;

/**
 * @mixin MachineTelemetrySample
 */
final class UplinkSampleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'recorded_at' => $this->recorded_at->toIso8601String(),
            'machine_status' => $this->machine_status->value,
            'good_parts_delta' => (string) $this->good_parts_delta,
            'scrap_parts_delta' => (string) $this->scrap_parts_delta,
            'instant_power_kw' => $this->instant_power_kw === null ? null : (string) $this->instant_power_kw,
            'energy_delta_kwh' => (string) $this->energy_delta_kwh,
            'alarm_code' => $this->alarm_code,
        ];
    }
}
