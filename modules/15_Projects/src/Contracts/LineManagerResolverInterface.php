<?php

declare(strict_types=1);

namespace Modules\Projects\Contracts;

/**
 * Port towards the HR organisation chart (Mod 018): who approves the weekly timesheet of an employee. The default
 * binding answers null (the managers of the company decide); the Human Resources module binds the real adapter.
 */
interface LineManagerResolverInterface
{
    /**
     * The user id of the line manager of the employee, or null when the employee has none.
     */
    public function lineManagerUserId(string $employeeUserId): ?string;
}
