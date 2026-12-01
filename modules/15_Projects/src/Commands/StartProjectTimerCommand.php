<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Starts the live timer of an employee on a project, WBS node or ticket. A timer that is already running is stopped
 * and logged first, so no time is lost.
 */
final readonly class StartProjectTimerCommand
{
    public function __construct(
        public string $employeeId,
        public string $projectId,
        public ?string $wbsNodeId,
        public ?string $ticketId,
        public string $activityTypeCode,
        public bool $isBillable,
        public ?string $description = null,
    ) {}
}
