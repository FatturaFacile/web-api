<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Approves a submitted expense report: its lines enter the project cost, the billable ones the billing queue, and the
 * reimbursable amount is released for payment.
 */
final readonly class ApproveExpenseReportCommand
{
    public function __construct(public string $reportId, public string $approverId) {}
}
