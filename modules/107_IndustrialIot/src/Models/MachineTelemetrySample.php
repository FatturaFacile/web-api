<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;

/**
 * One telemetry sample of a machine with the deltas against the previous sample (time series).
 *
 * @property string $gateway_id
 * @property string|null $work_center_id
 * @property string|null $work_order_id
 * @property string|null $shift_id
 * @property string|null $sample_key
 * @property CarbonInterface $recorded_at
 * @property MachineStatus $machine_status
 * @property string $good_parts_delta
 * @property string $scrap_parts_delta
 * @property string|null $instant_power_kw
 * @property string|null $cumulative_energy_kwh
 * @property string $energy_delta_kwh
 * @property string|null $alarm_code
 * @property array<string, mixed>|null $raw_payload
 */
final class MachineTelemetrySample extends BaseEnterpriseModel
{
    protected $table = 'machine_telemetry_timeseries';

    protected function casts(): array
    {
        return [
            'recorded_at' => 'datetime',
            'machine_status' => MachineStatus::class,
            'good_parts_delta' => 'decimal:4',
            'scrap_parts_delta' => 'decimal:4',
            'instant_power_kw' => 'decimal:4',
            'cumulative_energy_kwh' => 'decimal:4',
            'energy_delta_kwh' => 'decimal:4',
            'raw_payload' => 'array',
        ];
    }

    /** @return BelongsTo<IoTGateway, $this> */
    public function gateway(): BelongsTo
    {
        return $this->belongsTo(IoTGateway::class, 'gateway_id');
    }
}
