<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;

/**
 * A weekly timesheet was sent for approval (Mod 080): the project managers and the line manager of the employee decide.
 */
final readonly class TimesheetPeriodSubmittedEvent implements DomainEventInterface
{
    public function __construct(
        public string $periodId,
        public string $employeeId,
        public string $weekIso,
        public string $totalLoggedHours,
        public string $billableHours,
        public ?string $lineManagerId,
        public string $attendanceStatus,
        public string $tenantId,
        public string $companyId,
    ) {}

    public function getEventName(): string
    {
        return 'project.timesheet_period_submitted';
    }

    public function getAggregateType(): string
    {
        return 'project_timesheet_period';
    }

    public function getAggregateId(): string
    {
        return $this->periodId;
    }

    public function getTenantId(): string
    {
        return $this->tenantId;
    }

    public function getCompanyId(): string
    {
        return $this->companyId;
    }

    public function toPayload(): array
    {
        return [
            'period_id' => $this->periodId,
            'employee_id' => $this->employeeId,
            'week_iso' => $this->weekIso,
            'total_logged_hours' => $this->totalLoggedHours,
            'billable_hours' => $this->billableHours,
            'line_manager_id' => $this->lineManagerId,
            'attendance_status' => $this->attendanceStatus,
        ];
    }
}
