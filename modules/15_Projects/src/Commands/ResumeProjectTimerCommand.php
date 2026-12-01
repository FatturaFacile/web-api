<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Resumes the paused timer of the employee.
 */
final readonly class ResumeProjectTimerCommand
{
    public function __construct(public string $employeeId) {}
}
