<?php

declare(strict_types=1);

namespace Modules\ResourcePlanning\Infrastructure\Adapters;

use Modules\Projects\Models\ProjectTimesheet;
use Modules\ResourcePlanning\Domain\Contracts\ResourceDirectoryPort;
use Modules\ResourcePlanning\Domain\Contracts\TimesheetActualsPort;

/**
 * Sums the project timesheets of the user account linked to the employee. Regular and overtime hours count; a rejected sheet does not.
 */
final class ProjectTimesheetsAdapter implements TimesheetActualsPort
{
    public function __construct(private readonly ResourceDirectoryPort $directory) {}

    public function workedHours(string $employeeId, string $projectId, ?string $wbsNodeId, string $from, string $to): array
    {
        $userId = $this->directory->userIdOf($employeeId);

        if ($userId === null) {
            return ['total' => 0.0, 'billable' => 0.0, 'approved' => 0.0];
        }

        $query = ProjectTimesheet::query()
            ->where('user_id', $userId)->where('project_id', $projectId)
            ->whereDate('work_date', '>=', $from)->whereDate('work_date', '<=', $to)
            ->where('status', '!=', 'rejected')->where('approval_status', '!=', 'Rejected');

        if ($wbsNodeId !== null) {
            $query->where(static fn ($inner) => $inner->where('wbs_node_id', $wbsNodeId)->orWhere('project_task_id', $wbsNodeId));
        }

        $total = 0.0;
        $billable = 0.0;
        $approved = 0.0;

        foreach ($query->get(['hours_worked', 'overtime_hours', 'is_billable', 'status', 'approval_status']) as $sheet) {
            $hours = (float) $sheet->hours_worked + (float) $sheet->overtime_hours;
            $total += $hours;
            $billable += $sheet->is_billable ? $hours : 0.0;
            $approved += ($sheet->status === 'approved' || $sheet->approval_status === 'Approved') ? $hours : 0.0;
        }

        return ['total' => round($total, 2), 'billable' => round($billable, 2), 'approved' => round($approved, 2)];
    }
}
