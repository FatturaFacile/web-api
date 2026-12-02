<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\AttendanceCorrectionRequest;

/**
 * @mixin AttendanceCorrectionRequest
 */
final class CorrectionResource extends JsonResource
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
            'requested_event_type' => $this->requested_event_type->value,
            'requested_timestamp' => $this->requested_timestamp?->toIso8601String(),
            'requested_duration_minutes' => $this->requested_duration_minutes,
            'requested_work_mode' => $this->requested_work_mode->value,
            'reason_code' => $this->reason_code->value,
            'notes' => $this->notes,
            'status' => $this->status->value,
            'requested_by_user_id' => $this->requested_by_user_id,
            'reviewed_by_user_id' => $this->reviewed_by_user_id,
            'reviewed_at' => $this->reviewed_at?->toIso8601String(),
            'rejection_reason' => $this->rejection_reason,
            'resulting_event_id' => $this->resulting_event_id,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
