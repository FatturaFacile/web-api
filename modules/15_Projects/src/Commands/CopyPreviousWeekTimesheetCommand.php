<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Clones the rows of the previous week into the target week: the structure alone, or with the hours as well.
 */
final readonly class CopyPreviousWeekTimesheetCommand
{
    public function __construct(
        public string $employeeId,
        public string $weekIso,
        public bool $includeHours,
        public string $actorId,
    ) {}
}
