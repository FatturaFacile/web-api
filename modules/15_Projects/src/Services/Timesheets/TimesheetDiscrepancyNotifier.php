<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use App\Models\User;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Notifications\TimesheetDiscrepancyNotification;

/**
 * Tells the employee and the HR office of the company that the hours logged on projects in a week differ from the
 * clocked attendance.
 */
final class TimesheetDiscrepancyNotifier
{
    /** Roles of the company that receive the alert next to the employee. */
    private const array HrRoles = ['hr'];

    /**
     * @return int number of users notified
     */
    public function notify(TimesheetPeriod $period): int
    {
        $users = User::query()->whereIn('id', $this->recipientIds($period))->get();

        if ($users->isEmpty()) {
            return 0;
        }

        Notification::send($users, new TimesheetDiscrepancyNotification('PROJECT_TIMESHEETS.DISCREPANCY_ALERT', [
            'period_id' => $period->id,
            'employee_id' => $period->employee_id,
            'week_iso' => $period->week_iso,
            'attendance_hours' => $period->attendance_hours,
            'logged_hours' => $period->total_logged_hours,
            'delta_hours' => $period->attendance_delta_hours,
            'status' => $period->attendance_status,
            'note' => $period->discrepancy_note,
        ]));

        return $users->count();
    }

    /**
     * @return list<string>
     */
    private function recipientIds(TimesheetPeriod $period): array
    {
        $relation = (new User)->tenants();
        $hr = DB::table($relation->getTable())
            ->where($relation->getRelatedPivotKeyName(), $period->tenant_id)
            ->whereIn('role', self::HrRoles)
            ->pluck($relation->getForeignPivotKeyName())
            ->all();

        return array_values(array_unique(array_map('strval', [...$hr, $period->employee_id])));
    }
}
