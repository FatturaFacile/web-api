<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;

/**
 * Audit log of the recipes and part programs sent to a machine (the downlink half of the bidirectional interconnection). Immutable except for the
 * acknowledgement fields filled when the machine answers.
 *
 * @property string $gateway_id
 * @property string|null $work_order_id
 * @property string|null $work_order_phase_id
 * @property string|null $dispatched_by_user_id
 * @property string $part_program_code
 * @property array<string, mixed>|null $recipe_parameters
 * @property string $target_quantity
 * @property ProtocolType $protocol_used
 * @property array<string, mixed>|null $command_payload
 * @property DispatchStatus $dispatch_status
 * @property array<string, mixed>|null $machine_ack_payload
 * @property CarbonInterface $dispatched_at
 * @property CarbonInterface|null $acknowledged_at
 */
final class MachineDownlinkDispatch extends BaseEnterpriseModel
{
    protected $table = 'machine_downlink_dispatches';

    protected function casts(): array
    {
        return [
            'recipe_parameters' => 'array',
            'target_quantity' => 'decimal:4',
            'protocol_used' => ProtocolType::class,
            'command_payload' => 'array',
            'dispatch_status' => DispatchStatus::class,
            'machine_ack_payload' => 'array',
            'dispatched_at' => 'datetime',
            'acknowledged_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<IoTGateway, $this> */
    public function gateway(): BelongsTo
    {
        return $this->belongsTo(IoTGateway::class, 'gateway_id');
    }
}
