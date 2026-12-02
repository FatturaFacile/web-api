<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;

/**
 * @mixin CostAllocationCascadeRun
 */
final class AllocationRunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'period_year' => (int) $this->period_year,
            'period_month' => (int) $this->period_month,
            'accounting_standard' => $this->accounting_standard->value,
            'allocation_method' => $this->allocation_method->value,
            'status' => $this->status->value,
            'step_down_allocations' => $this->step_down_allocations_json,
            'kalkulatorische_adjustments' => $this->kalkulatorische_adjustments_json,
            'analytical_journal_entries_count' => count($this->analytical_journal_entries_json ?? []),
            'executed_by' => $this->executed_by,
            'closed_at' => $this->closed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'results' => $this->whenLoaded('results', fn () => $this->results->map(fn ($result): array => (new PeriodResultResource($result))->toArray($request) + [
                'cost_center' => $result->costCenter === null ? null : ['code' => $result->costCenter->code, 'name' => $result->costCenter->name, 'category' => $result->costCenter->category->value],
            ])->values()->all()),
        ];
    }
}
