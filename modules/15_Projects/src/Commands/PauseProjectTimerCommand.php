<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Pauses the running timer of the employee; the time already counted is kept.
 */
final readonly class PauseProjectTimerCommand
{
    public function __construct(public string $employeeId) {}
}
