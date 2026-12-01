<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

/**
 * The time bank of an employee: the balances, the latest postings and the telework quota of the year.
 */
final readonly class GetEmployeeTimeBankStatusQuery
{
    public function __construct(
        public string $employeeId,
        public int $transactionLimit = 100,
    ) {}
}
