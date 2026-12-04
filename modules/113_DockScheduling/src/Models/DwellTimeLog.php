<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Demurrage compliance record of an appointment: scheduled window, arrival, delays, dwell breakdown, grace period, excess minutes and the liability classification, recalculated from the immutable milestones.
 *
 * @property string $id
 * @property string $dock_appointment_id
 * @property string|null $certificate_number
 * @property Carbon|null $scheduled_window_start
 * @property Carbon|null $scheduled_window_end
 * @property Carbon|null $actual_arrival_at
 * @property int $carrier_delay_minutes
 * @property bool $is_carrier_out_of_window
 * @property int $total_yard_dwell_minutes
 * @property int $waiting_before_dock_minutes
 * @property int $active_operation_minutes
 * @property int $grace_period_minutes
 * @property int $excess_dwell_minutes
 * @property string $liability_classification
 * @property string|null $force_majeure_reason
 * @property bool $is_closed
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class DwellTimeLog extends BaseEnterpriseModel
{
    protected $table = 'dwell_time_logs';

    protected function casts(): array
    {
        return [
            'scheduled_window_start' => 'datetime',
            'scheduled_window_end' => 'datetime',
            'actual_arrival_at' => 'datetime',
            'carrier_delay_minutes' => 'integer',
            'is_carrier_out_of_window' => 'boolean',
            'total_yard_dwell_minutes' => 'integer',
            'waiting_before_dock_minutes' => 'integer',
            'active_operation_minutes' => 'integer',
            'grace_period_minutes' => 'integer',
            'excess_dwell_minutes' => 'integer',
            'is_closed' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<DockAppointment, $this>
     */
    public function appointment(): BelongsTo
    {
        return $this->belongsTo(DockAppointment::class, 'dock_appointment_id');
    }
}
