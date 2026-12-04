<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionReason;
use Modules\AttendanceTracking\Domain\Enums\CorrectionStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\HumanResources\Models\Employee;

/**
 * A justification of a missing or wrong punch (giustificativo di mancata timbratura). An approval writes the manual punch.
 *
 * @property string $employee_id
 * @property CarbonInterface $work_date
 * @property ClockEventType $requested_event_type
 * @property CarbonInterface|null $requested_timestamp
 * @property int|null $requested_duration_minutes
 * @property WorkMode $requested_work_mode
 * @property CorrectionReason $reason_code
 * @property string|null $notes
 * @property CorrectionStatus $status
 * @property string|null $requested_by_user_id
 * @property string|null $reviewed_by_user_id
 * @property CarbonInterface|null $reviewed_at
 * @property string|null $rejection_reason
 * @property string|null $resulting_event_id
 */
final class AttendanceCorrectionRequest extends BaseEnterpriseModel
{
    protected $table = 'attendance_correction_requests';

    protected function casts(): array
    {
        return [
            'work_date' => 'date:Y-m-d',
            'requested_event_type' => ClockEventType::class,
            'requested_timestamp' => 'datetime',
            'requested_duration_minutes' => 'integer',
            'requested_work_mode' => WorkMode::class,
            'reason_code' => CorrectionReason::class,
            'status' => CorrectionStatus::class,
            'reviewed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
