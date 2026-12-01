<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\JobCostAllocation\Models\IndirectHourReconciliation;

/**
 * @mixin IndirectHourReconciliation
 */
final class ReconciliationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->employee_id,
            'department_id' => $this->department_id,
            'payroll_hours' => $this->payroll_hours,
            'direct_hours' => $this->direct_hours,
            'indirect_hours' => $this->indirect_hours,
            'overbooked_hours' => $this->overbooked_hours,
            'hourly_cost_rate' => $this->hourly_cost_rate,
            'indirect_cost' => $this->indirect_cost,
        ];
    }
}
