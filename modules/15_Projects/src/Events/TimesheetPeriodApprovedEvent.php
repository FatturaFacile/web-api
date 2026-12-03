<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;

/**
 * A weekly timesheet is final (Mod 080): both the project managers and the line manager approved it. Its labour cost
 * is booked on the projects and its billable hours are ready to bill.
 */
final readonly class TimesheetPeriodApprovedEvent implements DomainEventInterface
{
    public function __construct(
        public string $periodId,
        public string $employeeId,
        public string $weekIso,
        public string $totalLoggedHours,
        public string $billableHours,
        public string $approverId,
        public string $tenantId,
        public string $companyId,
    ) {}

    public function getEventName(): string
    {
        return 'project.timesheet_period_approved';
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
            'approver_id' => $this->approverId,
        ];
    }
}
