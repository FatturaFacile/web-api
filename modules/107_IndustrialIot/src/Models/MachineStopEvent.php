<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialIot\Domain\Enums\StopCategory;

/**
 * A period in which the machine did not produce. Open while `ended_at` is null; shorter than the gateway threshold it is a micro-stop, longer it
 * asks the operator for a reason.
 *
 * @property string $gateway_id
 * @property string|null $work_center_id
 * @property string|null $work_order_id
 * @property string|null $shift_id
 * @property CarbonInterface $started_at
 * @property CarbonInterface|null $ended_at
 * @property int $duration_seconds
 * @property bool $is_micro_stop
 * @property StopCategory $stop_category
 * @property string|null $operator_reason_code
 * @property string|null $operator_notes
 * @property bool $requires_operator_reason
 */
final class MachineStopEvent extends BaseEnterpriseModel
{
    protected $table = 'machine_stop_events';

    protected function casts(): array
    {
        return [
            'started_at' => 'datetime',
            'ended_at' => 'datetime',
            'duration_seconds' => 'integer',
            'is_micro_stop' => 'boolean',
            'stop_category' => StopCategory::class,
            'requires_operator_reason' => 'boolean',
        ];
    }

    /** @return BelongsTo<IoTGateway, $this> */
    public function gateway(): BelongsTo
    {
        return $this->belongsTo(IoTGateway::class, 'gateway_id');
    }

    public function isOpen(): bool
    {
        return $this->ended_at === null;
    }
}
