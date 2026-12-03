<?php

declare(strict_types=1);

namespace Modules\HumanResources\Contracts;

use Carbon\CarbonImmutable;

/**
 * The leave requests still waiting for a decision, whichever module holds them. The payroll reconciliation and the HCM
 * dashboard read them through this seam instead of the tables of the leave modules.
 */
interface PendingLeaveSourceInterface
{
    /**
     * Every pending request of the active company, oldest first. `employee_id` is the Human Resources employee id.
     *
     * @return list<array{
     *     request_id: string,
     *     source: string,
     *     employee_id: string,
     *     employee_name: string|null,
     *     leave_type: string|null,
     *     start_date: string,
     *     end_date: string,
     *     requested_days: string|null,
     *     submitted_at: string|null,
     *     days_waiting: int
     * }>
     */
    public function pending(CarbonImmutable $today): array;
}
