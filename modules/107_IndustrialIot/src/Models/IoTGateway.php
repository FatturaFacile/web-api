<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\Manufacturing\Models\MfgWorkCenter;

/**
 * A CNC / PLC machine connection: protocol, endpoint, node mapping, thresholds, energy tariff and the running state used to derive deltas from the
 * cumulative counters of the controller. The credentials are stored encrypted and never serialised.
 *
 * @property string|null $work_center_id
 * @property string|null $asset_id
 * @property string $name
 * @property string $code
 * @property ProtocolType $protocol_type
 * @property string $endpoint_url_or_topic
 * @property array<string, mixed>|null $auth_config_encrypted
 * @property array<string, string|null>|null $node_mappings
 * @property int $micro_stop_threshold_seconds
 * @property string $nominal_cycle_time_seconds
 * @property string $kwh_unit_cost_rate
 * @property HeartbeatStatus $heartbeat_status
 * @property CarbonInterface|null $last_heartbeat_at
 * @property bool $is_active
 * @property MachineStatus|null $last_machine_status
 * @property CarbonInterface|null $last_sample_at
 * @property string|null $last_good_counter
 * @property string|null $last_scrap_counter
 * @property string|null $last_energy_kwh
 * @property string|null $current_work_order_id
 * @property string|null $current_part_program_code
 */
final class IoTGateway extends BaseEnterpriseModel
{
    protected $table = 'industrial_machine_iot_gateways';

    /** @var list<string> */
    protected $hidden = ['auth_config_encrypted'];

    protected function casts(): array
    {
        return [
            'protocol_type' => ProtocolType::class,
            'auth_config_encrypted' => 'encrypted:array',
            'node_mappings' => 'array',
            'micro_stop_threshold_seconds' => 'integer',
            'nominal_cycle_time_seconds' => 'decimal:4',
            'kwh_unit_cost_rate' => 'decimal:6',
            'heartbeat_status' => HeartbeatStatus::class,
            'last_heartbeat_at' => 'datetime',
            'is_active' => 'boolean',
            'last_machine_status' => MachineStatus::class,
            'last_sample_at' => 'datetime',
            'last_good_counter' => 'decimal:4',
            'last_scrap_counter' => 'decimal:4',
            'last_energy_kwh' => 'decimal:4',
        ];
    }

    /** @return BelongsTo<MfgWorkCenter, $this> */
    public function workCenter(): BelongsTo
    {
        return $this->belongsTo(MfgWorkCenter::class, 'work_center_id');
    }

    /** @return HasMany<MachineStopEvent, $this> */
    public function stopEvents(): HasMany
    {
        return $this->hasMany(MachineStopEvent::class, 'gateway_id');
    }

    /** @return HasMany<MachineDownlinkDispatch, $this> */
    public function dispatches(): HasMany
    {
        return $this->hasMany(MachineDownlinkDispatch::class, 'gateway_id');
    }

    /** @return HasMany<MachineTelemetrySample, $this> */
    public function samples(): HasMany
    {
        return $this->hasMany(MachineTelemetrySample::class, 'gateway_id');
    }

    public function hasAuthConfig(): bool
    {
        return is_array($this->auth_config_encrypted) && $this->auth_config_encrypted !== [];
    }
}
