<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\AuditLogAction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\HumanResources\Models\Employee;

/**
 * Strictly immutable audit trail for every punch creation, manual rectification, approval, and rejection.
 * Updating or deleting any audit log entry is unconditionally blocked at the model lifecycle layer.
 *
 * @property string|null $time_entry_id
 * @property string $employee_id
 * @property AuditLogAction $action
 * @property array<string, mixed>|null $old_values
 * @property array<string, mixed>|null $new_values
 * @property string|null $reason
 * @property string|null $performed_by_user_id
 * @property CarbonInterface $performed_at
 * @property string|null $ip_address
 * @property string|null $user_agent
 */
final class TimeEntryAuditLog extends BaseEnterpriseModel
{
    protected $table = 'time_entry_audit_logs';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw AttendanceException::because('audit_log_immutable', [], 409);
        });
        self::deleting(static function (): never {
            throw AttendanceException::because('audit_log_immutable', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'action' => AuditLogAction::class,
            'old_values' => 'array',
            'new_values' => 'array',
            'performed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    /** @return BelongsTo<AttendanceClockEvent, $this> */
    public function timeEntry(): BelongsTo
    {
        return $this->belongsTo(AttendanceClockEvent::class, 'time_entry_id');
    }
}
