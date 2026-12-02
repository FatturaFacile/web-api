<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Domain\Contracts\ApprovedAbsencePort;

/**
 * Reads the approved leave requests of the HR module (Mod 068 / 076) and expands them into days.
 */
final class HrApprovedAbsenceAdapter implements ApprovedAbsencePort
{
    public function absentDates(string $employeeId, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DB::table('hr_leave_requests')
            ->where('employee_id', $employeeId)
            ->where('status', 'approved')
            ->whereNull('deleted_at')
            ->whereDate('start_date', '<=', $to->format('Y-m-d'))
            ->whereDate('end_date', '>=', $from->format('Y-m-d'))
            ->get(['start_date', 'end_date']);

        $dates = [];

        foreach ($rows as $row) {
            $day = CarbonImmutable::parse((string) $row->start_date)->startOfDay();
            $last = CarbonImmutable::parse((string) $row->end_date)->startOfDay();

            for (; $day <= $last; $day = $day->addDay()) {
                if ($day >= $from->startOfDay() && $day <= $to->startOfDay()) {
                    $dates[$day->format('Y-m-d')] = true;
                }
            }
        }

        return $dates;
    }
}
