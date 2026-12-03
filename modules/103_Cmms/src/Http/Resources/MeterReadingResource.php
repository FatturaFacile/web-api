<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Models\CmmsMeterReading;

/**
 * @mixin CmmsMeterReading
 */
final class MeterReadingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asset_id' => $this->asset_id,
            'reading_value' => $this->reading_value,
            'delta' => $this->delta,
            'source' => $this->source->value,
            'recorded_at' => $this->recorded_at->toIso8601String(),
            'recorded_by' => $this->recorded_by,
            'external_ref' => $this->external_ref,
            'notes' => $this->notes,
        ];
    }
}
