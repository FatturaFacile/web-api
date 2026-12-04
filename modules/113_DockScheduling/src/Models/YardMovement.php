<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * The physical state of a truck in the yard: kiosk check-in with the signed safety acknowledgement and the PPE check, waiting bay, call to the dock, arrival at the dock, gate exit and the log of the notifications sent.
 *
 * @property string $id
 * @property string $dock_appointment_id
 * @property string|null $assigned_waiting_bay
 * @property string|null $assigned_dock_id
 * @property Carbon|null $safety_rules_accepted_at
 * @property array<string, mixed>|null $safety_signature_data
 * @property array<string, bool>|null $ppe_verified
 * @property string|null $kiosk_locale
 * @property Carbon|null $gate_check_in_at
 * @property Carbon|null $called_to_dock_at
 * @property Carbon|null $dock_arrived_at
 * @property Carbon|null $gate_exit_at
 * @property array<int, array<string, mixed>>|null $notification_log
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class YardMovement extends BaseEnterpriseModel
{
    protected $table = 'yard_movements';

    /** @var list<string> */
    protected $hidden = ['safety_signature_data'];

    protected function casts(): array
    {
        return [
            'safety_rules_accepted_at' => 'datetime',
            'safety_signature_data' => 'array',
            'ppe_verified' => 'array',
            'gate_check_in_at' => 'datetime',
            'called_to_dock_at' => 'datetime',
            'dock_arrived_at' => 'datetime',
            'gate_exit_at' => 'datetime',
            'notification_log' => 'array',
        ];
    }

    /**
     * @return BelongsTo<DockAppointment, $this>
     */
    public function appointment(): BelongsTo
    {
        return $this->belongsTo(DockAppointment::class, 'dock_appointment_id');
    }

    /**
     * @return BelongsTo<LoadingDock, $this>
     */
    public function dock(): BelongsTo
    {
        return $this->belongsTo(LoadingDock::class, 'assigned_dock_id');
    }
}
