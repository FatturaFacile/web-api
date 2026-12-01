<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\EmployeeTimeBankLedger;

/**
 * @mixin EmployeeTimeBankLedger
 */
final class TimeBankLedgerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'employee_id' => $this->employee_id,
            'gleitzeit_balance_minutes' => $this->gleitzeit_balance_minutes,
            'ueberzeit_arg_balance_minutes' => $this->ueberzeit_arg_balance_minutes,
            'ytd_year' => $this->ytd_year,
            'telework_days_ytd' => $this->telework_days_ytd,
            'total_working_days_ytd' => $this->total_working_days_ytd,
            'telework_percentage_ytd' => (float) $this->telework_percentage_ytd,
        ];
    }
}
