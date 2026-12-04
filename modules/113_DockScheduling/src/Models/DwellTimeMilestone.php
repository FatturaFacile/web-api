<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\DockScheduling\Exceptions\DockSchedulingException;

/**
 * An immutable milestone of a truck in the yard (ARRIVED_AT_GATE, CALLED_TO_DOCK, OPERATIONS_STARTED, OPERATIONS_COMPLETED, EXITED_GATE). The entries of an
 * appointment form a hash chain (each hash covers the previous one), so a changed or removed entry is detected by DwellLedger::verify(). The model refuses
 * every update and delete.
 *
 * @property string $id
 * @property string $dock_appointment_id
 * @property int $sequence
 * @property string $milestone
 * @property Carbon $occurred_at
 * @property string|null $previous_hash
 * @property string $hash
 * @property array<string, mixed>|null $context
 * @property string|null $recorded_by
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class DwellTimeMilestone extends BaseEnterpriseModel
{
    protected $table = 'dwell_time_milestones';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw DockSchedulingException::refuse('milestone_immutable', 'Dwell time milestones are append-only.', [], 409);
        });

        self::deleting(static function (): never {
            throw DockSchedulingException::refuse('milestone_immutable', 'Dwell time milestones are append-only.', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'sequence' => 'integer',
            'occurred_at' => 'datetime',
            'context' => 'array',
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
