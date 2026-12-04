<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

final class DailyAttendanceDetailsResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var array<string, mixed> $payload */
        $payload = $this->resource;

        return [
            'work_date' => $payload['work_date'],
            'employee' => new EmployeeSummaryResource($payload['employee']),
            'profile' => new ProfileResource($payload['profile']),
            'timesheet' => $payload['timesheet'] === null ? null : new TimesheetResource($payload['timesheet']),
            'events' => ClockEventResource::collection($payload['events']),
            'corrections' => CorrectionResource::collection($payload['corrections']),
            'audit_logs' => TimeEntryAuditLogResource::collection($payload['audit_logs']),
        ];
    }
}
