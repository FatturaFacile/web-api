<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\AttendanceMonthlyClosure;

/**
 * @mixin AttendanceMonthlyClosure
 */
final class ClosureResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->employee_id,
            'year' => $this->year,
            'month' => $this->month,
            'jurisdiction' => $this->jurisdiction->value,
            'totals' => $this->totals,
            'payroll_payload' => $this->payroll_payload,
            'closed_by_user_id' => $this->closed_by_user_id,
            'closed_at' => $this->closed_at->toIso8601String(),
        ];
    }
}
