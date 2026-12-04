<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The clock widget payload: the shift state, the live minutes, the balances, the telework quota and the sites.
 *
 * @property array<string, mixed> $resource
 */
final class AttendanceStatusResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $status = $this->resource;

        return [
            'employee' => new EmployeeSummaryResource($status['employee']),
            'profile' => new ProfileResource($status['profile']),
            'settings' => new AttendanceSettingResource($status['settings']),
            'state' => $status['state'],
            'work_mode' => $status['work_mode']?->value,
            'work_date' => $status['work_date'],
            'shift_started_at' => $status['shift_started_at'],
            'current_interval_started_at' => $status['current_interval_started_at'],
            'closed_worked_minutes' => $status['closed_worked_minutes'],
            'live_worked_minutes' => $status['live_worked_minutes'],
            'break_minutes' => $status['break_minutes'],
            'required_break_minutes' => $status['required_break_minutes'],
            'remaining_break_minutes' => $status['remaining_break_minutes'],
            'allowed_actions' => $status['allowed_actions'],
            'seco_regime' => $status['seco_regime'],
            'simplified_entry' => $status['simplified_entry'],
            'events' => ClockEventResource::collection($status['events']),
            'timesheet' => $status['timesheet'] === null ? null : new TimesheetResource($status['timesheet']),
            'time_bank' => new TimeBankLedgerResource($status['time_bank']),
            'meal_vouchers_month' => $status['meal_vouchers_month'],
            'telework' => $status['telework'],
            'geofencing_required_onsite' => $status['geofencing_required_onsite'],
            'sites' => GeofenceSiteResource::collection($status['sites']),
            'server_time' => $status['server_time'],
            'timezone' => $status['timezone'],
        ];
    }
}
