<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;

/**
 * @mixin DailyAttendanceTimesheet
 */
final class TimesheetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->employee_id,
            'employee' => $this->whenLoaded('employee', fn (): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee)),
            'work_date' => $this->work_date->format('Y-m-d'),
            'jurisdiction' => $this->jurisdiction->value,
            'seco_regime' => $this->seco_regime?->value,
            'work_mode' => $this->work_mode?->value,
            'first_clock_in_at' => $this->first_clock_in_at?->toIso8601String(),
            'last_clock_out_at' => $this->last_clock_out_at?->toIso8601String(),
            'scheduled_minutes' => $this->scheduled_minutes,
            'actual_worked_minutes' => $this->actual_worked_minutes,
            'break_minutes' => $this->break_minutes,
            'mandatory_unpaid_break_deducted_minutes' => $this->mandatory_unpaid_break_deducted_minutes,
            'delta_flextime_minutes' => $this->delta_flextime_minutes,
            'swiss_ueberstunden_minutes' => $this->swiss_ueberstunden_minutes,
            'swiss_ueberzeit_minutes' => $this->swiss_ueberzeit_minutes,
            'italian_overtime_minutes' => $this->italian_overtime_minutes,
            'approved_overtime_minutes' => $this->approved_overtime_minutes,
            'overtime_compensation_mode' => $this->overtime_compensation_mode?->value,
            'night_shift_minutes' => $this->night_shift_minutes,
            'sunday_holiday_minutes' => $this->sunday_holiday_minutes,
            'meal_voucher_eligible' => $this->meal_voucher_eligible,
            'compliance_status' => $this->compliance_status->value,
            'compliance_anomalies' => $this->compliance_anomalies ?? [],
            'status' => $this->status->value,
            'validated_at' => $this->validated_at?->toIso8601String(),
            'validated_by_user_id' => $this->validated_by_user_id,
            'validation_note' => $this->validation_note,
            'closed_at' => $this->closed_at?->toIso8601String(),
        ];
    }
}
