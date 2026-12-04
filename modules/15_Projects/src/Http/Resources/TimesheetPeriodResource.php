<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Projects\Models\TimesheetPeriod;

/**
 * API representation of a weekly timesheet period (schema ProjectsTimesheetPeriod).
 *
 * @mixin TimesheetPeriod
 */
final class TimesheetPeriodResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var TimesheetPeriod $period */
        $period = $this->resource;

        return [
            'id' => $period->id,
            'employee_id' => $period->employee_id,
            'week_iso' => $period->week_iso,
            'start_date' => $period->start_date->toDateString(),
            'end_date' => $period->end_date->toDateString(),
            'status' => $period->status,
            'total_logged_hours' => (string) $period->total_logged_hours,
            'billable_hours' => (string) $period->billable_hours,
            'non_billable_hours' => (string) $period->non_billable_hours,
            'rejection_reason' => $period->rejection_reason,
            'line_manager_id' => $period->line_manager_id,
            'line_manager_approved_by' => $period->line_manager_approved_by,
            'line_manager_approved_at' => $period->line_manager_approved_at?->toIso8601String(),
            'attendance_hours' => $period->attendance_hours === null ? null : (string) $period->attendance_hours,
            'attendance_delta_hours' => $period->attendance_delta_hours === null ? null : (string) $period->attendance_delta_hours,
            'attendance_status' => $period->attendance_status,
            'discrepancy_note' => $period->discrepancy_note,
            'submitted_at' => $period->submitted_at?->toIso8601String(),
            'is_editable' => $period->isEditable(),
        ];
    }
}
