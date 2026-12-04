<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Rejects hours at one of the two levels with a mandatory reason; the whole week goes back to the employee.
 */
final readonly class RejectProjectTimesheetCommand
{
    public function __construct(
        public string $level,
        public string $id,
        public string $reason,
        public string $actorId,
    ) {}
}
