<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\AssetManagement\Models\AssetMeterReading;

/**
 * @mixin AssetMeterReading
 */
final class MeterReadingResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asset_id' => $this->asset_id,
            'meter_code' => $this->meter_code,
            'reading_value' => $this->dec($this->reading_value),
            'read_at' => $this->stamp($this->read_at),
            'source' => $this->source,
            'notes' => $this->notes,
        ];
    }
}
