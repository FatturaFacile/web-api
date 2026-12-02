<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Models\AllocationRun;

/**
 * @mixin AllocationRun
 */
final class RunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'run_code' => $this->run_code,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'fiscal_year' => $this->fiscal_year,
            'period_kind' => $this->period_kind,
            'run_type' => $this->run_type->value,
            'status' => $this->status->value,
            'agreement_ids' => $this->agreement_ids,
            'provider_tenant_id' => (string) $this->provider_tenant_id,
            'total_raw_costs' => (string) $this->total_raw_costs,
            'excluded_shareholder_costs' => (string) $this->excluded_shareholder_costs,
            'passthrough_costs' => (string) $this->passthrough_costs,
            'eligible_cost_base' => (string) $this->eligible_cost_base,
            'applied_markup_amount' => (string) $this->applied_markup_amount,
            'total_recharge_amount' => (string) $this->total_recharge_amount,
            'currency' => $this->currency,
            'exchange_rate' => (string) $this->exchange_rate,
            'notes' => $this->notes,
            'reversal_reason' => $this->reversal_reason,
            'approved_by' => $this->approved_by,
            'approved_at' => $this->approved_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
