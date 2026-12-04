<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;

/**
 * @mixin JobCostAllocationRun
 */
final class RunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'period_year' => $this->period_year,
            'period_month' => $this->period_month,
            'status' => $this->status->value,
            'total_pool_amount' => $this->total_pool_amount,
            'total_indirect_labor_amount' => $this->total_indirect_labor_amount,
            'total_allocated_amount' => $this->total_allocated_amount,
            'total_indirect_hours' => $this->total_indirect_hours,
            'jobs_count' => $this->jobs_count,
            'journal_reference' => $this->journal_reference,
            'reversal_reference' => $this->reversal_reference,
            'reversal_reason' => $this->reversal_reason,
            'notes' => $this->notes,
            'simulated_at' => $this->simulated_at?->toIso8601String(),
            'consolidated_at' => $this->consolidated_at?->toIso8601String(),
            'reversed_at' => $this->reversed_at?->toIso8601String(),
            'preview' => $this->when($request->boolean('with_preview') || $request->routeIs('job-cost-allocation.runs.show', 'job-cost-allocation.runs.simulate'), fn (): array => $this->preview ?? []),
        ];
    }
}
