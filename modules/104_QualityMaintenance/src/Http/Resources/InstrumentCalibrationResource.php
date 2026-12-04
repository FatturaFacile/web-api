<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\Quality\Models\QmsInstrument;
use Modules\QualityMaintenance\Services\InstrumentStatusService;

/**
 * @mixin QmsInstrument
 */
final class InstrumentCalibrationResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $status = app(InstrumentStatusService::class);

        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'serial_number' => $this->serial_number,
            'location' => $this->location,
            'instrument_status' => $this->status,
            'calibration_status' => $status->statusOf($this->resource),
            'days_to_due' => $status->daysToDue($this->resource),
            'calibration_interval_days' => $this->calibration_interval_days,
            'last_calibrated_on' => $this->day($this->last_calibrated_on),
            'next_due_on' => $this->day($this->next_due_on),
        ];
    }
}
