<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Queries;

/**
 * The state of the shift of an employee right now, for the clock widget: whether they are working, on a break or out, the minutes worked so far,
 * the break the law still requires, the balances and the quota of the telework.
 */
final readonly class GetAttendanceStatusQuery
{
    public function __construct(public string $employeeId) {}
}
