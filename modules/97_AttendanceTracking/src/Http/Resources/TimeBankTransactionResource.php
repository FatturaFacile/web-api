<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\EmployeeTimeBankTransaction;

/**
 * @mixin EmployeeTimeBankTransaction
 */
final class TimeBankTransactionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'daily_attendance_timesheet_id' => $this->daily_attendance_timesheet_id,
            'monthly_closure_id' => $this->monthly_closure_id,
            'bucket' => $this->bucket->value,
            'type' => $this->type->value,
            'minutes' => $this->minutes,
            'balance_after_minutes' => $this->balance_after_minutes,
            'effective_date' => $this->effective_date->format('Y-m-d'),
            'reason_code' => $this->reason_code,
            'reference_type' => $this->reference_type,
            'reference_id' => $this->reference_id,
            'notes' => $this->notes,
        ];
    }
}
