<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Sends the week of an employee for approval. When the hours differ from the clocked attendance the employee has to
 * acknowledge the discrepancy, optionally with a note for HR.
 */
final readonly class SubmitWeeklyTimesheetCommand
{
    public function __construct(
        public string $employeeId,
        public string $weekIso,
        public bool $acknowledgeDiscrepancy,
        public ?string $discrepancyNote,
        public string $actorId,
    ) {}
}
