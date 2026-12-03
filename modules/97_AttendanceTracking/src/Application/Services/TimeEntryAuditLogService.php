<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\AttendanceTracking\Domain\Enums\AuditLogAction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;

/**
 * Append-only writer and reader for the strictly immutable time entry audit log.
 */
final class TimeEntryAuditLogService
{
    /**
     * @param  array<string, mixed>|null  $oldValues
     * @param  array<string, mixed>|null  $newValues
     *
     * @throws AttendanceException
     */
    public function record(
        string $employeeId,
        AuditLogAction $action,
        ?string $timeEntryId = null,
        ?array $oldValues = null,
        ?array $newValues = null,
        ?string $reason = null,
        ?string $performedByUserId = null,
        ?string $ipAddress = null,
        ?string $userAgent = null,
        ?CarbonImmutable $performedAt = null,
    ): TimeEntryAuditLog {
        if (in_array($action, [AuditLogAction::Rectified, AuditLogAction::Rejected], true) && ($reason === null || trim($reason) === '')) {
            throw AttendanceException::because('audit_reason_required');
        }

        return TimeEntryAuditLog::query()->create([
            'time_entry_id' => $timeEntryId,
            'employee_id' => $employeeId,
            'action' => $action,
            'old_values' => $oldValues,
            'new_values' => $newValues,
            'reason' => $reason !== null ? trim($reason) : null,
            'performed_by_user_id' => $performedByUserId,
            'performed_at' => ($performedAt ?? CarbonImmutable::now('UTC'))->utc(),
            'ip_address' => $ipAddress,
            'user_agent' => $userAgent !== null ? substr($userAgent, 0, 512) : null,
        ]);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, TimeEntryAuditLog>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return TimeEntryAuditLog::query()
            ->with('employee')
            ->when(! empty($filters['employee_id']), static fn ($query) => $query->where('employee_id', (string) $filters['employee_id']))
            ->when(! empty($filters['time_entry_id']), static fn ($query) => $query->where('time_entry_id', (string) $filters['time_entry_id']))
            ->when(! empty($filters['action']), static fn ($query) => $query->where('action', (string) $filters['action']))
            ->when(! empty($filters['from']), static fn ($query) => $query->where('performed_at', '>=', CarbonImmutable::parse((string) $filters['from'], 'UTC')->startOfDay()))
            ->when(! empty($filters['to']), static fn ($query) => $query->where('performed_at', '<=', CarbonImmutable::parse((string) $filters['to'], 'UTC')->endOfDay()))
            ->orderByDesc('performed_at')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }
}
