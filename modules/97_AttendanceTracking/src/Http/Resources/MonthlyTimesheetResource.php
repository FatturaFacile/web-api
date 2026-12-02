<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The monthly grid: one entry per calendar day.
 *
 * @property array<string, mixed> $resource
 */
final class MonthlyTimesheetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $grid = $this->resource;

        return [
            'employee' => new EmployeeSummaryResource($grid['employee']),
            'profile' => new ProfileResource($grid['profile']),
            'year' => $grid['year'],
            'month' => $grid['month'],
            'days' => array_map(static fn (array $day): array => [
                'date' => $day['date'],
                'weekday' => $day['weekday'],
                'is_holiday' => $day['is_holiday'],
                'is_weekend' => $day['is_weekend'],
                'is_absent' => $day['is_absent'],
                'scheduled_minutes' => $day['scheduled_minutes'],
                'timesheet' => $day['timesheet'] === null ? null : new TimesheetResource($day['timesheet']),
                'events' => ClockEventResource::collection($day['events']),
                'pending_corrections' => CorrectionResource::collection($day['pending_corrections']),
            ], $grid['days']),
            'totals' => $grid['totals'],
            'time_bank' => new TimeBankLedgerResource($grid['time_bank']),
            'closure' => $grid['closure'] === null ? null : new ClosureResource($grid['closure']),
        ];
    }
}
