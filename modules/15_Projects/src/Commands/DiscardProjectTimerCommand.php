<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Throws the running timer of the employee away without logging anything.
 */
final readonly class DiscardProjectTimerCommand
{
    public function __construct(public string $employeeId) {}
}
