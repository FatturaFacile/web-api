<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Stops the running timer of the employee, rounds its duration and logs it as a timesheet entry of the week.
 */
final readonly class StopProjectTimerCommand
{
    public function __construct(public string $employeeId, public ?string $description = null) {}
}
