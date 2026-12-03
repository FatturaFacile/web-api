<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Saves the weekly grid of an employee: each row is a project, WBS node, ticket, activity and billable flag, each cell
 * the hours of one day. Cells that are missing or zero delete the entry of that day.
 */
final readonly class LogTimesheetBatchCommand
{
    /**
     * @param  list<array{project_id: string, wbs_node_id: string|null, ticket_id: string|null, activity_type_code: string, is_billable: bool, cells: array<string, array{hours: string|int|float, description?: string|null}>}>  $rows
     */
    public function __construct(
        public string $employeeId,
        public string $weekIso,
        public array $rows,
        public string $actorId,
    ) {}
}
