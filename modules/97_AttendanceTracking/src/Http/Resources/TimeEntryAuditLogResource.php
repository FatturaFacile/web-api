<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\TimeEntryAuditLog;

/**
 * @mixin TimeEntryAuditLog
 */
final class TimeEntryAuditLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'time_entry_id' => $this->time_entry_id,
            'employee_id' => $this->employee_id,
            'employee' => $this->whenLoaded('employee', fn (): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee)),
            'action' => $this->action->value,
            'old_values' => $this->old_values,
            'new_values' => $this->new_values,
            'reason' => $this->reason,
            'performed_by_user_id' => $this->performed_by_user_id,
            'performed_at' => $this->performed_at->toIso8601String(),
            'ip_address' => $this->ip_address,
            'user_agent' => $this->user_agent,
        ];
    }
}
