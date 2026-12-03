<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;

/**
 * A project expense report was approved (Mod 080): the reimbursable amount can be paid to the employee through payroll
 * or accounts payable.
 */
final readonly class ExpenseReportApprovedEvent implements DomainEventInterface
{
    public function __construct(
        public string $reportId,
        public string $employeeId,
        public string $currency,
        public string $totalAmount,
        public string $billableAmount,
        public string $reimbursableAmount,
        public string $approverId,
        public string $tenantId,
        public string $companyId,
    ) {}

    public function getEventName(): string
    {
        return 'project.expense_report_approved';
    }

    public function getAggregateType(): string
    {
        return 'project_expense_report';
    }

    public function getAggregateId(): string
    {
        return $this->reportId;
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
            'report_id' => $this->reportId,
            'employee_id' => $this->employeeId,
            'currency' => $this->currency,
            'total_amount' => $this->totalAmount,
            'billable_amount' => $this->billableAmount,
            'reimbursable_amount' => $this->reimbursableAmount,
            'approver_id' => $this->approverId,
        ];
    }
}
